// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

// Draws the icons of the products and writes every file made from them: the SVGs here, one per product, and the
// pictures in the repositories that show them.
//
// Runs on macOS, where iconutil is, with rsvg-convert (librsvg) and magick (ImageMagick).
//
// Usage: node brand/build.mjs <folder with clones>...
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';

const INK = '#eef0f2';
const f = n => +n.toFixed(2);

// ---- Shapes ----
const rr = (x, y, w, h, r) => `M${f(x + r)} ${f(y)}h${f(w - 2 * r)}a${f(r)} ${f(r)} 0 0 1 ${f(r)} ${f(r)}v${f(h - 2 * r)}a${f(r)} ${f(r)} 0 0 1 ${f(-r)} ${f(r)}h${f(2 * r - w)}a${f(r)} ${f(r)} 0 0 1 ${f(-r)} ${f(-r)}v${f(2 * r - h)}a${f(r)} ${f(r)} 0 0 1 ${f(r)} ${f(-r)}Z`;
const disc = (cx, cy, r) => `M${f(cx - r)} ${f(cy)}a${f(r)} ${f(r)} 0 1 0 ${f(2 * r)} 0a${f(r)} ${f(r)} 0 1 0 ${f(-2 * r)} 0Z`;
const shape = d => `<path fill-rule="evenodd" d="${d}"/>`;
const triangle = (x, y, w, h, r) => `<path stroke="currentColor" stroke-width="${f(2 * r)}" stroke-linejoin="round" d="M${f(x + r)} ${f(y - h / 2 + r * 1.3)}L${f(x + w - r * 1.6)} ${f(y)}L${f(x + r)} ${f(y + h / 2 - r * 1.3)}Z"/>`;

// ---- The L ----
// The ribbons narrow into one line at X: their outer edges reach Y - T and Y + T, their inner edges the axis.
// The line, T half its thickness, leaves the sign, or goes on without one, as thick as it arrives.
const X = 684, Y = 822.5, T = 6.8, TIP = X + 6;
const UPPER = `M283 41V505C283 610 350 696 455 696H475C560 696 600 742 628 768C650 789 662 ${Y - T} ${TIP} ${Y - T}V${Y}C655 ${Y} 640 815 622 799C600 778 580 764 545 764H410C280 764 162 630 162 500V113C195 81 237 54 283 41Z`;
const LOWER = `M283 1146C283 1030 345 960 460 960H480C560 960 600 912 628 880C650 855 662 ${Y + T} ${TIP} ${Y + T}V${Y}C655 ${Y} 640 831 620 847C600 865 580 882 540 882H420C300 882 190 980 165 1094C200 1117 240 1137 283 1146Z`;
const VEIL = 'M283 41C155 80 75 170 75 265V735C75 785 115 812 165 812H600L545 700H283Z', LOW_VEIL = 'M165 1094C105 1050 77 1000 77 945C77 870 140 815 240 815H560V900L300 1000Z';
/** The bars of the two waveforms: the centre and the height of each. */
const BARS = [[[103, 725, 35], [131, 725, 72], [160, 725, 130], [191, 726, 83], [220, 725, 50], [248, 728, 34]],
  [[103, 926, 30], [131, 926, 62], [160, 926, 116], [189, 910, 120], [219, 913, 65], [247, 913, 36], [273, 909, 23]]];
const BAR_INK = '#f4f5f6', EDGE = 7;
const bars = l => l.map(([x, y, a]) => `<rect x="${x - 7.75}" y="${y - a / 2}" width="15.5" height="${a}" rx="7.75"/>`).join('');
/** A ribbon with its lit edge, drawn inside the shape. */
const ribbon = (id, d) => `<clipPath id="c${id}"><path d="${d}"/></clipPath><path fill="url(#${id})" d="${d}"/><path clip-path="url(#c${id})" fill="none" stroke="#fff" stroke-opacity=".75" stroke-width="${EDGE}" d="${d}"/>`;
const RIBBONS = `<path fill="url(#v)" d="${VEIL}"/>
<path fill="url(#w)" d="${LOW_VEIL}"/>
<g fill="${BAR_INK}">${BARS.map(bars).join('\n')}</g>
${ribbon('r', UPPER)}
${ribbon('q', LOWER)}`;
const stops = l => l.map(([o, c, a]) => `<stop offset="${o}" stop-color="${c}"${a === undefined ? '' : ` stop-opacity="${a}"`}/>`).join('');
const grad = (id, x1, y1, x2, y2, l) => `<linearGradient id="${id}" gradientUnits="userSpaceOnUse" x1="${f(x1)}" y1="${y1}" x2="${f(x2)}" y2="${y2}">${stops(l)}</linearGradient>`;
const PLATE = ['#181b1f', '#090a0c'];
const GRADIENTS = {
  r: [220, 60, 620, 790, [[0, '#ffffff'], [.4, '#e9eaec'], [.72, '#dcdee1'], [.86, '#b9bcc2'], [1, '#f2f3f5']]],
  q: [210, 1130, 620, 850, [[0, '#a3a6ab'], [.42, '#dadcdf'], [.78, '#b9bcc2'], [1, '#f2f3f5']]],
  v: [0, 41, 0, 812, [[.2, '#fff'], [.37, '#fff', .75], [.5, '#fff', .5], [.63, '#fff', .27], [.73, '#fff', .14], [.86, '#fff', .07], [1, '#fff', .03]]],
  w: [130, 1060, 440, 800, [[0, '#fff', .24], [.5, '#fff', .11], [1, '#fff', 0]]],
  b: [0, 0, 0, 1024, PLATE.map((c, i) => [i, c])],
};
const DEFS = Object.entries(GRADIENTS).map(([id, g]) => grad(id, ...g)).join('\n');

/** The two units of Lux OS as rounded rectangles, [x, y, w, h, r, whether it is a hole], and where the line leaves them.
    The line is as thick as the gap between the units and closes it at both ends. */
function units(s) {
  const b = s * .92, h = s * .38, g = 2 * T, w = s * .1, r = s * .08, p = s * .05;
  return [[...[Y - h - g / 2, Y + g / 2].flatMap(t => [[X, t, b, h, r], [X + w, t + w, b - 2 * w, h - 2 * w, s * .03, true],
    [X + b * .26 - p, t + h / 2 - p, 2 * p, 2 * p, p]]), [X - 2, Y - T, r + 2, 2 * T, 0]], X + b - r];
}
// ---- The signs, of nominal size `s`. Each returns its drawing and where the line leaves it ----
const SIGNS = {
  chip() {
    const b = 168, a = 158, w = 20.5, cx = X + b / 2;
    return [shape(rr(X, Y - a / 2, b, a, 41) + rr(X + w, Y - a / 2 + w, b - 2 * w, a - 2 * w, 18)
      + [-41.5, 0, 41.5].map(o => [Y - a / 2 - 14 - 41, Y + a / 2 + 14].map(y => rr(cx + o - 9.25, y, 18.5, 41, 9.25)).join('')).join('')), X + b];
  },
  play: s => [triangle(X, Y, s * .84, s * .92, s * .07), X + s * .74],
  box(s) {
    const [parts, x] = units(s);
    return [shape(parts.map(([x, y, w, h, r]) => rr(x, y, w, h, r)).join('')), x];
  },
  line: () => ['', X],
  remote(s) {
    const b = s * .46, h = s * 1.16, t = Y - h / 2, cx = X + b / 2, y = t + b * .56, p = s * .045;
    return [shape(rr(X, t, b, h, b * .36) + disc(cx, y, b * .32) + disc(cx, y, b * .14)
      + [0, 1].map(j => [-1, 1].map(k => disc(cx + k * b * .2, t + h * (.58 + j * .17), p)).join('')).join('')), X + b];
  },
  phone(s) {
    const b = s * .625, h = s * 1.16, w = s * .1, t = Y - h / 2;
    return [shape(rr(X, t, b, h, s * .13) + rr(X + w, t + w, b - 2 * w, h - 2 * w, s * .04) + rr(X + b * .36, t + h - w * 1.95, b * .28, w * .5, w * .25)), X + b];
  },
};

// ---- The drawing ----
// From 75 to 1115 across and from 41 to 1157 down, it is centred on the plate and takes 70% of its height
const K = .648, OX = 512 - 595 * K, OY = 512 - 599 * K, SIZE = 192, END = 1115;
/** The line from x, and the gradient of its light. */
const line = x => `M${f(x)} ${Y - T}H${END}V${Y + T}H${f(x)}Z`;
const fade = x => [x, 0, END, 0, [[0, INK], [.4, INK], [1, INK, 0]]];
/** The mark of a product, in the 1024 units of the plate. */
function mark(sign, size = SIZE) {
  const [d, x] = SIGNS[sign](size);
  return [`<g transform="translate(${f(OX)} ${f(OY)}) scale(${K.toFixed(5)})">
${RIBBONS}
<path fill="url(#l)" d="${line(x)}"/>
<g fill="${INK}" color="${INK}">${d}</g>
</g>`, grad('l', ...fade(x))];
}

// ---- The small drawing, on a grid of 16 ----
const SMALL_L = `<path d="M4 1C2.3 1.5 1 3 1 4.6V8.5C1 9.5 1.6 10 2.5 10H5C6 10 6.2 10.5 7 10.5V10C5.4 10 4 8.8 4 6Z"/><path opacity=".62" d="M4 15C2.3 14.6 1 13.6 1 12.4C1 11.5 1.6 11 2.5 11H5C6 11 6.2 10.5 7 10.5V11C5.5 11 4.1 12.2 4 15Z"/><path d="M6 10h1v1H6z"/>`;
/** The line up to the signs that start at 8. */
const LINK = '<path d="M7 10h1v1H7z"/>';
const SMALL_SIGNS = {
  chip: () => LINK + shape('M8 8h5v5H8zM9 9v3h3V9zM8 6h1v1H8zM10 6h1v1h-1zM12 6h1v1h-1zM8 14h1v1H8zM10 14h1v1h-1zM12 14h1v1h-1z'),
  box: () => shape(`${rr(7, 7, 8, 3, .6)}M8 8v1h1v-1z${rr(7, 11, 8, 3, .6)}M8 12v1h1v-1z`),
  line: () => '<path fill="url(#l)" d="M7 10h8.5v1H7z"/>',
  remote: () => LINK + shape('M9 6h2v1h1v7h-1v1H9v-1H8V7h1zM9 7v2h2V7zM9 11v1h2v-1z'),
  phone: () => shape(rr(7, 6, 6, 9, 1) + rr(8, 7, 4, 6.5, .2)),
};
/** The mark for the sizes up to SMALL pixels and for one colour, in the 1024 units of the plate. */
const smallMark = (sign, ink = INK) => [`<g transform="scale(64)" fill="${ink}" color="${ink}">${SMALL_L}${SMALL_SIGNS[sign]()}</g>`,
  grad('l', 7, 0, 15.5, 0, [[0, ink], [.65, ink], [1, ink, 0]])];
const SMALL = 32;

/** A picture of a mark: `radius` the corners of its plate, none without one, `box` the part of the units it shows. */
function svg([drawing, line], { radius, box = [0, 0, 1024, 1024] } = {}) {
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="${box.map(f).join(' ')}" width="${f(box[2])}" height="${f(box[3])}">
<defs>${DEFS}
${line}</defs>
${radius === undefined ? '' : `<rect width="1024" height="1024"${radius ? ` rx="${radius}"` : ''} fill="url(#b)"/>\n`}${drawing}
</svg>
`;
}

// ---- The mark of Lux OS for its console, in C ----
/** A rounded rectangle in absolute commands, drawn the other way round when it is a hole. */
function cubicRect([x, y, w, h, r, hole]) {
  if (hole) return cubicRect([x + w, y, -w, h, r]);
  const c = Math.sign(w) * r, k = .4477, right = x + w, bottom = y + h;
  return `M${f(x + c)} ${f(y)}H${f(right - c)}C${f(right - c * k)} ${f(y)} ${f(right)} ${f(y + r * k)} ${f(right)} ${f(y + r)}V${f(bottom - r)}C${f(right)} ${f(bottom - r * k)} ${f(right - c * k)} ${f(bottom)} ${f(right - c)} ${f(bottom)}H${f(x + c)}C${f(x + c * k)} ${f(bottom)} ${f(x)} ${f(bottom - r * k)} ${f(x)} ${f(bottom - r)}V${f(y + r)}C${f(x)} ${f(y + r * k)} ${f(x + c * k)} ${f(y)} ${f(x + c)} ${f(y)}Z`;
}
/** The layers of the mark as a C table: path, gradient, lit edge. */
function consoleMark() {
  const [parts, x] = units(SIZE), solid = c => [0, 0, 0, 1, [[0, c]]];
  const layers = [[VEIL, GRADIENTS.v], [LOW_VEIL, GRADIENTS.w], [BARS.flat().map(([x, y, a]) => cubicRect([x - 7.75, y - a / 2, 15.5, a, 7.75])).join(''), solid(BAR_INK)],
    [UPPER, GRADIENTS.r, true], [LOWER, GRADIENTS.q, true], [line(x), fade(x)], [parts.map(cubicRect).join(''), solid(INK)]];
  const hex = c => `0x${c.length === 4 ? [...c.slice(1)].map(d => d + d).join('') : c.slice(1)}`;
  return `/* The mark of Lux OS, written by brand/build.mjs of luxdesign: its layers from the bottom to the top, in its own
 * coordinates. */
#ifndef LUX_MARK_H
#define LUX_MARK_H

#include <stdint.h>

/* The box of the mark */
#define MARK_X 75.0
#define MARK_Y 41.0
#define MARK_W ${f(END - 75)}.0
#define MARK_H 1105.0
/* The white edge of the ribbons: the width of its stroke, of which the half inside the ribbon shows */
#define MARK_EDGE ${EDGE}.0
#define MARK_EDGE_OPACITY 0.75

typedef struct {
    const char *path;
    int lit; /* has the edge */
    double x1, y1, x2, y2;
    int stops;
    struct {
        double offset;
        uint32_t colour;
        double opacity;
    } stop[7];
} mark_layer_t;

static const mark_layer_t mark_layers[] = {
${layers.map(([path, [x1, y1, x2, y2, list], lit]) => `    {"${path}",
     ${lit ? 1 : 0}, ${[x1, y1, x2, y2].map(f).join(', ')}, ${list.length},
     {${list.map(([o, c, a = 1]) => `{${o}, ${hex(c)}, ${a}}`).join(', ')}}},`).join('\n')}
};

#endif
`;
}

// ---- The products: the sign and its size ----
const PRODUCTS = { luxdsp: ['chip'], luxcontroller: ['remote'], luxdroid: ['phone'], luxplayer: ['play', 180], luxos: ['box'], lux: ['line'] };
const ROUNDED = 1024 * .225;
/** The canvas of a macOS icon, whose plate takes 824 of 1024. */
const MACOS = square(1024 / 824);
/** The canvas of an Android launcher layer: 108 dp, of which the mask shows the 72 in the middle. */
const ANDROID = square(108 / 72);
/** The square centred on the plate, `scale` times as wide. */
function square(scale) {
  const side = 1024 * scale, start = (1024 - side) / 2;
  return [start, start, side, side];
}
/** The icon of a product for a size in pixels. */
const icon = (product, size, options) => svg(size > SMALL ? mark(...PRODUCTS[product]) : smallMark(PRODUCTS[product][0]), options);

// ---- The files ----
const clones = process.argv.slice(2);
if (!clones.length) throw new Error('usage: node brand/build.mjs <folder with clones>...');
/** The folder of a repository among the clones. */
function repository(name) {
  const folder = clones.map(c => join(c, name)).find(existsSync);
  if (!folder) throw new Error(`missing repository: ${name}`);
  return folder;
}
const work = mkdtempSync(join(tmpdir(), 'lux-brand-'));
const ready = path => { mkdirSync(dirname(path), { recursive: true }); return path; };
const png = (path, width, picture, options = []) => execFileSync('rsvg-convert', ['-w', width, ...options, '-o', ready(path)], { input: picture });
/** A Windows icon with a picture per size. */
function ico(path, product, sizes) {
  const files = sizes.map(size => join(work, `${size}.png`));
  sizes.forEach((size, i) => png(files[i], size, icon(product, size, { radius: ROUNDED })));
  execFileSync('magick', [...files, '-strip', ready(path)]);
}
/** A macOS icon, with the sizes iconutil asks for. */
function icns(path, product) {
  const set = join(work, `${product}.iconset`);
  for (const points of [16, 32, 128, 256, 512])
    for (const scale of [1, 2])
      png(join(set, `icon_${points}x${points}${scale === 2 ? '@2x' : ''}.png`), points * scale, icon(product, points * scale, { radius: ROUNDED, box: MACOS }));
  execFileSync('iconutil', ['-c', 'icns', '-o', ready(path), set]);
}
/** Draws the mark of the suite again inside a picture: `clear` the rectangle it has for itself, `left`, `top` and `height` the place of its L. */
function redraw(path, { clear: [x, y, width, height], left, top, height: tall }) {
  const scale = tall / (1146 - 41) / K, patch = join(work, 'patch.png');
  const box = [OX + 75 * K + (x - left) / scale, OY + 41 * K + (y - top) / scale, width / scale, height / scale];
  png(patch, width, svg(mark('line'), { box }), ['-h', height, '-b', PLATE[1]]);
  execFileSync('magick', [path, patch, '-geometry', `+${x}+${y}`, '-composite', '-strip', path]);
}

for (const [product, sign] of Object.entries(PRODUCTS)) writeFileSync(join(import.meta.dirname, `${product}.svg`), svg(mark(...sign), { radius: 0 }));

const luxdesign = repository('luxdesign');
for (const product of ['luxdsp', 'luxcontroller', 'luxos']) {
  const web = join(luxdesign, 'LuxHPA.Design.Web/wwwroot/icons', product);
  ico(join(web, 'favicon.ico'), product, [16, 32, 48]);
  for (const [name, size, radius] of [['favicon-16', 16, ROUNDED], ['favicon-32', 32, ROUNDED], ['icon-192', 192, ROUNDED], ['apple-touch-icon', 180, 0]])
    png(join(web, `${name}.png`), size, icon(product, size, { radius }));
}
const desktop = join(luxdesign, 'LuxHPA.Desktop/Assets');
for (const product of ['luxdsp', 'luxcontroller']) {
  icns(join(desktop, product, 'app-macos.icns'), product);
  ico(join(desktop, product, 'app-windows.ico'), product, [256, 128, 64, 48, 32, 24, 16]);
}
png(join(desktop, 'luxdsp/tray-macos.png'), 96, svg(smallMark('chip', '#000')));

for (const size of [56, 112, 168]) png(join(repository('luxdsp'), `LuxDsp.Ui/wwwroot/logo-${size}.png`), size, icon('luxdsp', size, { radius: ROUNDED }));

const resources = join(repository('luxdroid'), 'LuxDroid/Platforms/Android/Resources');
for (const [density, scale] of [['mdpi', 1], ['hdpi', 1.5], ['xhdpi', 2], ['xxhdpi', 3], ['xxxhdpi', 4]]) {
  png(join(resources, `mipmap-${density}/ic_launcher_foreground.png`), 108 * scale, svg(mark('phone'), { box: ANDROID }));
  png(join(resources, `drawable-${density}/ic_notification.png`), 24 * scale, svg(smallMark('phone', '#fff')));
}
// The plate behind the foreground: its gradient spans the 72 dp the mask shows
writeFileSync(ready(join(resources, 'drawable/ic_launcher_background.xml')), `<?xml version="1.0" encoding="utf-8"?>
<vector xmlns:android="http://schemas.android.com/apk/res/android"
    xmlns:aapt="http://schemas.android.com/aapt"
    android:width="108dp"
    android:height="108dp"
    android:viewportWidth="108"
    android:viewportHeight="108">
    <path android:pathData="M0 0h108v108H0z">
        <aapt:attr name="android:fillColor">
            <gradient
                android:type="linear"
                android:startX="0"
                android:startY="18"
                android:endX="0"
                android:endY="90"
                android:startColor="${PLATE[0]}"
                android:endColor="${PLATE[1]}" />
        </aapt:attr>
    </path>
</vector>
`);

writeFileSync(join(repository('luxos'), 'console/src/mark.h'), consoleMark());

const site = join(repository('luxhpa.github.io'), 'docs/assets');
png(join(site, 'logo.png'), 96, icon('lux', 96, { radius: ROUNDED }));
png(join(site, 'favicon.png'), 32, icon('lux', 32, { radius: ROUNDED }));
const profile = join(repository('luxhpa-github-profile'), 'profile/images');
redraw(join(profile, 'banner.png'), { clear: [600, 40, 500, 520], left: 613, top: 55, height: 480 });
redraw(join(profile, 'signal-path.png'), { clear: [80, 80, 270, 280], left: 88, top: 88.5, height: 261 });
rmSync(work, { recursive: true });
