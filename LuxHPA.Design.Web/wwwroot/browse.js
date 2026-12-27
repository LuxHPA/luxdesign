// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

// The parts of the music pages that answer in the browser, before the server knows: the sliders under the pointer, the
// shelves, the fades of a list, the letter index, the rows selected and dragged, the position of the
// track, and the measures that lists and the track line take from the page.

import { elementsAt, openPopup } from './controls.js';

/** Calls back with each element of a selector that appears, or whose attributes named change. */
function follow(selector, attributes, found) {
  new MutationObserver((records) => {
    const nodes = records.flatMap((record) => (record.type === 'attributes' ? [record.target] : [...record.addedNodes]));
    elementsAt(selector, nodes).forEach((element) => element.isConnected && found(element));
  }).observe(document.body, { childList: true, subtree: true, ...(attributes.length ? { attributeFilter: attributes } : {}) });
  document.querySelectorAll(selector).forEach(found);
}

/** The element of a selector an event happened in. */
function around(event, selector) {
  return event.target instanceof Element ? event.target.closest(selector) : null;
}

// Sliders: a native range input under the drawing. The value of the server, in data-value, moves it, except while the
// user holds it and for a moment after, when the values on their way are older than the one just chosen.

const SLIDER = '[data-slider]';

/** The milliseconds after which a slider let go follows the server again. */
const SETTLE = 400;

/** The timers of the sliders let go. */
const settling = new WeakMap();

/** Draws a slider at a value. */
function drawSlider(slider, input, value) {
  const minimum = Number(input.min);
  const room = Number(input.max) - minimum;
  slider.style.setProperty('--share', room > 0 ? Math.max(0, Math.min(1, (value - minimum) / room)) : 0);
}

/** The value now of the sliders that move on by themselves. */
const moving = new WeakMap();

/** Moves a slider nobody holds to the value of the server, or to where it moved on since. */
function followServer(slider) {
  const input = slider.querySelector('input');
  if (slider.dataset.held === undefined) {
    const value = moving.get(slider)?.() ?? Number(slider.dataset.value);
    input.value = value;
    drawSlider(slider, input, value);
  }
}
follow(SLIDER, ['data-value', 'min', 'max'], followServer);

/** Takes a slider from the server. */
function hold(slider) {
  clearTimeout(settling.get(slider));
  slider.dataset.held = '';
}

/** Gives a slider back to the server, in a moment. */
function release(slider) {
  clearTimeout(settling.get(slider));
  settling.set(slider, setTimeout(() => {
    delete slider.dataset.held;
    followServer(slider);
  }, SETTLE));
}

document.addEventListener('pointerdown', (event) => {
  const slider = around(event, SLIDER);
  if (slider && event.button === 0 && !event.target.disabled) {
    hold(slider);
    const done = () => {
      removeEventListener('pointerup', done);
      removeEventListener('pointercancel', done);
      release(slider);
    };
    addEventListener('pointerup', done);
    addEventListener('pointercancel', done);
  }
});
document.addEventListener('input', (event) => {
  const slider = around(event, SLIDER);
  if (slider) {
    hold(slider);
    drawSlider(slider, event.target, Number(event.target.value));
  }
}, true);
document.addEventListener('change', (event) => {
  const slider = around(event, SLIDER);
  if (slider) {
    release(slider);
  }
}, true);

/** The arrows of a slider whose step is too short for a key move it by data-key-step. */
document.addEventListener('keydown', (event) => {
  const slider = around(event, `${SLIDER}[data-key-step]`);
  const way = { ArrowRight: 1, ArrowUp: 1, ArrowLeft: -1, ArrowDown: -1 }[event.key];
  if (slider && way) {
    event.preventDefault();
    event.target.value = Number(event.target.value) + way * Number(slider.dataset.keyStep);
    event.target.dispatchEvent(new Event('input', { bubbles: true }));
    event.target.dispatchEvent(new Event('change', { bubbles: true }));
  }
});

// The track: between two states of the server its position moves on here, with the time beside its title

const TRACK_LINE = '[data-track-line]';

/** The milliseconds between two drawings of the position. */
const TRACK_TICK = 250;

/** The timers of the lines that move. */
const ticking = new WeakMap();

/** A time as m:ss, or h:mm:ss from one hour. */
function clock(seconds) {
  const whole = Math.max(0, Math.floor(seconds));
  const pair = (value) => String(value).padStart(2, '0');
  const hours = Math.floor(whole / 3600);
  const minutes = Math.floor(whole / 60) % 60;
  return `${hours ? `${hours}:${pair(minutes)}` : minutes}:${pair(whole % 60)}`;
}

/** Takes the position of a track from the server, and moves it on while the track plays. */
function followTrack(line) {
  const slider = line.querySelector(SLIDER);
  const input = slider.querySelector('input');
  const time = line.closest('.track-bar').querySelector('[data-track-time]');
  const from = Number(slider.dataset.value);
  const since = performance.now();
  const length = Number(input.max);
  const moves = line.dataset.moves !== undefined;
  const now = () => {
    const position = from + (moves ? (performance.now() - since) / 1000 : 0);
    return length > 0 ? Math.min(position, length) : position;
  };
  const draw = () => {
    if (!line.isConnected) {
      clearInterval(ticking.get(line));
      return;
    }
    const text = length > 0 ? `${clock(now())} / ${clock(length)}` : clock(now());
    followServer(slider);
    input.setAttribute('aria-valuetext', text);
    if (time && time.textContent !== text) {
      time.textContent = text;
    }
  };

  clearInterval(ticking.get(line));
  moving.set(slider, now);
  draw();
  if (moves) {
    ticking.set(line, setInterval(draw, TRACK_TICK));
  }
}
follow(TRACK_LINE, ['data-anchor'], followTrack);

// Covers: an image that does not load gives its place to the icon under it, until another one loads

const COVER_IMAGE = '.cover-images > img';

document.addEventListener('error', (event) => {
  if (event.target instanceof Element && event.target.matches(COVER_IMAGE)) {
    event.target.dataset.failed = '';
  }
}, true);
document.addEventListener('load', (event) => {
  if (event.target instanceof Element && event.target.matches(COVER_IMAGE)) {
    delete event.target.dataset.failed;
  }
}, true);
document.querySelectorAll(COVER_IMAGE).forEach((image) => {
  if (image.complete && image.naturalWidth === 0 && image.currentSrc) {
    image.dataset.failed = '';
  }
});

// Shelves: as many cards as fit, each as wide as the others, moved by as many at each press of an arrow

const SHELF = '[data-shelf]';

/** Says which arrows of a shelf still lead somewhere. */
function drawArrows(shelf) {
  const row = shelf.querySelector('[data-shelf-row]');
  const end = row.scrollWidth - row.clientWidth;
  shelf.querySelectorAll('[data-shelf-way]').forEach((arrow) => {
    const spent = Number(arrow.dataset.shelfWay) < 0 ? row.scrollLeft <= 1 : row.scrollLeft >= end - 1;
    arrow.setAttribute('aria-disabled', spent);
  });
}

const fittedShelves = new ResizeObserver((entries) => entries.forEach(({ target, contentRect }) => {
  const gap = parseFloat(getComputedStyle(target).columnGap);
  target.style.setProperty('--shelf-columns', Math.max(1, Math.floor((contentRect.width + gap) / (Number(target.dataset.shelfRow) + gap))));
  drawArrows(target.closest(SHELF));
}));
follow(SHELF, [], (shelf) => {
  fittedShelves.observe(shelf.querySelector('[data-shelf-row]'));
  drawArrows(shelf);
});
document.addEventListener('click', (event) => {
  const arrow = around(event, '[data-shelf-way]');
  const row = arrow?.closest(SHELF).querySelector('[data-shelf-row]');
  if (row && arrow.getAttribute('aria-disabled') !== 'true') {
    const style = getComputedStyle(row);
    const page = row.clientWidth - parseFloat(style.paddingLeft) - parseFloat(style.paddingRight) + parseFloat(style.columnGap);
    row.scrollBy({ left: Number(arrow.dataset.shelfWay) * page, behavior: matchMedia('(prefers-reduced-motion: reduce)').matches ? 'instant' : 'smooth' });
  }
});

// Lists that fade at the ends they go on past

const FADES = '[data-fades]';

/** Says whether a list goes on above and below what it shows. */
function drawFades(list) {
  list.toggleAttribute('data-above', list.scrollTop > 1);
  list.toggleAttribute('data-below', list.scrollTop + list.clientHeight < list.scrollHeight - 1);
}

const fadedLists = new ResizeObserver((entries) => entries.forEach((entry) => drawFades(entry.target)));
follow(FADES, [], (list) => {
  fadedLists.observe(list);
  drawFades(list);
});

document.addEventListener('scroll', (event) => {
  if (event.target instanceof Element && event.target.matches(FADES)) {
    drawFades(event.target);
  } else if (event.target instanceof Element && event.target.matches('[data-shelf-row]')) {
    drawArrows(event.target.closest(SHELF));
  }
}, true);

// The letter index: a press or a drag on the column chooses the letter level with the pointer, shown in the bubble; the
// arrows move among the letters

const LETTERS = '[data-letters]';

/** Chooses a letter and shows it in the bubble. */
function chooseLetter(index, letter) {
  const bubble = index.querySelector('[data-letter-bubble]');
  const bounds = letter.getBoundingClientRect();
  bubble.style.top = `${bounds.top + bounds.height / 2 - index.getBoundingClientRect().top}px`;
  bubble.querySelector('[data-letter-shown]').textContent = letter.textContent;
  letter.click();
}

document.addEventListener('pointerdown', (event) => {
  const index = around(event, LETTERS);
  if (!index || event.button !== 0) {
    return;
  }
  const letters = [...index.querySelectorAll('button')];
  let chosen = null;
  const choose = ({ clientY }) => {
    const letter = letters.find((other) => clientY < other.getBoundingClientRect().bottom) ?? letters[letters.length - 1];
    if (letter !== chosen) {
      chosen = letter;
      chooseLetter(index, letter);
    }
  };
  const done = () => {
    delete index.dataset.held;
    index.removeEventListener('pointermove', choose);
    index.removeEventListener('lostpointercapture', done);
  };
  // The capture keeps the letters following the pointer out of the column, and the click at the end off the letter
  index.setPointerCapture(event.pointerId);
  index.dataset.held = '';
  index.addEventListener('pointermove', choose);
  index.addEventListener('lostpointercapture', done);
  choose(event);
});
document.addEventListener('keydown', (event) => {
  const index = around(event, LETTERS);
  if (!index) {
    return;
  }
  const letters = [...index.querySelectorAll('button')];
  const at = letters.indexOf(event.target);
  const next = { ArrowDown: at + 1, ArrowUp: at - 1, Home: 0, End: letters.length - 1 }[event.key];
  if (letters[next]) {
    event.preventDefault();
    letters[next].focus();
    letters[next].click();
  }
});

// Measures

/** Tells a component the width of its element, now and at each change, until the element goes. */
export function watchWidth(element, component) {
  let width = 0;
  const observer = new ResizeObserver(([entry]) => {
    if (!element.isConnected) {
      observer.disconnect();
    } else if (entry.contentRect.width && entry.contentRect.width !== width) {
      width = entry.contentRect.width;
      component.invokeMethodAsync('OnWidthAsync', width);
    }
  });
  observer.observe(element);
}

/** The element a list scrolls in, and how far it scrolls to bring the list to its top. */
function scrollerOf(list) {
  const scroller = list.closest('[data-scroller]');
  const room = parseFloat(getComputedStyle(scroller).paddingTop);
  return { scroller, top: list.getBoundingClientRect().top - scroller.getBoundingClientRect().top - room + scroller.scrollTop };
}

/** Tells a list its first row in view, at each change, until the list goes; the list keeps the height of a row in data-row-height. */
export function watchFirstRow(list, component) {
  const { scroller } = scrollerOf(list);
  let first = 0;
  const look = () => {
    if (!list.isConnected) {
      scroller.removeEventListener('scroll', look);
      return;
    }
    const row = Math.max(0, Math.floor((scroller.scrollTop - scrollerOf(list).top) / Number(list.dataset.rowHeight) + 0.01));
    if (row !== first) {
      first = row;
      component.invokeMethodAsync('OnFirstRowAsync', row);
    }
  };
  scroller.addEventListener('scroll', look, { passive: true });
}

/** Scrolls a list to one of its rows. */
export function scrollToRow(list, row) {
  const { scroller, top } = scrollerOf(list);
  scroller.scrollTop = top + row * Number(list.dataset.rowHeight);
}

// Lists: the rows are selected, played and dragged here, and the list keeps the selection. The list itself has the focus

const LIST = '[data-list]';

/** The component of each list. */
const lists = new WeakMap();

/** Gives a list its component, which its rows are selected and dragged for. */
export function watchList(list, component) {
  lists.set(list, component);
}

/** The item of a list an event happened on, unless it happened on a command of the item or in its menu. */
function itemOf(event) {
  const item = around(event, 'button, [popover]') ? null : around(event, '[data-item]');
  const list = item?.closest(LIST);
  return list && lists.has(list) ? { item, list, index: Number(item.dataset.item), component: lists.get(list) } : null;
}

/** The rows of a list, and the part of the page they are seen in: under the heading, above the fade of the end. */
function viewOf(list) {
  const scroller = list.closest('[data-scroller]');
  const style = getComputedStyle(scroller);
  const bounds = scroller.getBoundingClientRect();
  return {
    scroller,
    height: Number(list.dataset.rowHeight),
    rows: (list.querySelector('[data-rows]') ?? list).getBoundingClientRect(),
    top: bounds.top + parseFloat(style.paddingTop) + (list.querySelector('thead')?.offsetHeight ?? 0),
    bottom: bounds.bottom - parseFloat(style.paddingBottom),
  };
}

/** Scrolls a list as little as shows a row, drawn or not. */
function reveal(list, index) {
  const view = viewOf(list);
  const drawn = list.querySelector(`[data-item="${index}"]`)?.getBoundingClientRect();
  const top = drawn?.top ?? view.rows.top + index * view.height;
  view.scroller.scrollTop += Math.min(0, top - view.top) + Math.max(0, top + view.height - view.bottom);
}

/** On a Mac the key that deletes is Backspace, and the one that adds to a selection is Command. */
const MAC = navigator.platform.startsWith('Mac');

document.addEventListener('click', (event) => {
  const found = itemOf(event);
  if (found?.list.dataset.picks !== undefined && !around(event, 'a[href]')) {
    found.component.invokeMethodAsync('OnPickAsync', found.index, event.shiftKey, MAC ? event.metaKey : event.ctrlKey);
  }
});
document.addEventListener('dblclick', (event) => {
  const found = itemOf(event);
  if (found?.list.dataset.picks !== undefined && !around(event, 'a[href]')) {
    found.component.invokeMethodAsync('OnRunAsync', found.index);
  }
});
/** A menu controls.js opened on a row out of the selection is for that row alone. */
document.addEventListener('contextmenu', (event) => {
  const found = itemOf(event);
  if (found?.item.getAttribute('aria-selected') === 'false' && event.defaultPrevented) {
    found.component.invokeMethodAsync('OnPickAsync', found.index, false, false);
  }
});

/** The move of the rows selected that is under way, and those that wait for it. */
let shifting = null;

/** Moves the rows selected by one place. Each press waits for the one before it; a key held down goes as fast as they end. */
async function shift(list, distance, repeated) {
  if (repeated && shifting) {
    return;
  }
  const before = shifting;
  const move = (async () => {
    await before;
    const row = await lists.get(list).invokeMethodAsync('OnShiftAsync', distance);
    if (row !== null) {
      reveal(list, row);
    }
  })();
  shifting = move;
  try {
    await move;
  } finally {
    if (shifting === move) {
      shifting = null;
    }
  }
}

document.addEventListener('keydown', async (event) => {
  const list = event.target;
  if (!(list instanceof Element) || !list.matches(`${LIST}[data-picks]`) || event.defaultPrevented) {
    return;
  }
  const command = event.ctrlKey || event.metaKey;
  if (event.altKey) {
    const distance = { ArrowUp: -1, ArrowDown: 1 }[event.key];
    if (distance && !command && !event.shiftKey && list.dataset.moves !== undefined) {
      event.preventDefault();
      await shift(list, distance, event.repeat);
    }
    return;
  }
  const all = command && event.key.toLowerCase() === 'a';
  const key = MAC && event.key === 'Backspace' ? 'Delete' : event.key;
  const taken = ['ArrowUp', 'ArrowDown', 'PageUp', 'PageDown', 'Home', 'End', 'Enter'].includes(key)
    || (key === 'Escape' && list.dataset.picking !== undefined) || (key === 'Delete' && list.dataset.removes !== undefined);
  if (!all && (command || !taken)) {
    return;
  }
  event.preventDefault();
  const view = viewOf(list);
  const row = await lists.get(list).invokeMethodAsync('OnKeyAsync', all ? 'a' : key, event.shiftKey, Math.max(1, Math.floor((view.bottom - view.top) / view.height) - 1));
  if (row !== null) {
    reveal(list, row);
  }
});

// Dragging: the items of a list follow the pointer on something that takes them, or between two rows of their own list

/** The pixels the pointer moves before a press becomes a drag. */
const DRAG_START = 5;

/** The milliseconds the pointer rests on a destination before its list opens, and out of both before the list closes. */
const DRAG_RESTS = 600;

/** The list open beside a destination. */
const OPEN_DROPS = '.nav-drop:popover-open';

/** The distance from the end of a list within which it scrolls, and the most it scrolls at each frame. */
const DRAG_EDGE = 40;
const DRAG_SPEED = 14;

/** Scrolls a list the pointer holds something near an end of, the faster the nearer. */
function scrollAtEdge(scroller, top, bottom, y) {
  const near = Math.min(0, y - top - DRAG_EDGE) + Math.max(0, y - bottom + DRAG_EDGE);
  scroller.scrollTop += DRAG_SPEED * Math.max(-1, Math.min(1, near / DRAG_EDGE));
}

/** Opens the list beside a destination, under what follows the pointer, and tells the component that fills it. */
function openDrops(entry, follower) {
  openPopup(entry.id);
  follower.hidePopover();
  follower.showPopover();
  document.querySelector(OPEN_DROPS).dispatchEvent(new Event('dropsopened', { bubbles: true }));
}

/** Closes the list beside a destination, if one is open. */
function closeDrops() {
  document.querySelector(OPEN_DROPS)?.hidePopover();
}

/**
 * Carries an item, and those selected with it, until the pointer lets them go. It gives what is under the pointer then:
 * a destination, or the gap between two rows.
 */
async function carry({ list, index, component }, inside, pointer) {
  const out = list.dataset.carries !== undefined && !inside;
  const root = document.documentElement;
  const moves = list.dataset.moves !== undefined;
  let target = null;
  let gap = null;
  let resting = null;
  let rests = 0;
  let frame = 0;

  root.dataset.dragging = out ? 'out' : 'inside';
  try {
    await component.invokeMethodAsync('OnLiftAsync', index);
    const follower = list.querySelector('[data-follower]');
    const line = list.querySelector('[data-drop-line]');

    const follow = () => {
      const { x, y } = pointer;
      const under = document.elementFromPoint(x, y);
      const over = out ? under?.closest('[data-drop]') ?? null : null;
      const rest = out ? under?.closest('[data-opens], .nav-drop') ?? null : null;

      follower.style.transform = `translate(${Math.min(x + 22, innerWidth - follower.offsetWidth - 8)}px, ${Math.min(y + 12, innerHeight - follower.offsetHeight - 8)}px)`;
      if (over !== target) {
        target?.removeAttribute('data-over');
        over?.setAttribute('data-over', '');
        target = over;
      }
      if (rest !== resting) {
        clearTimeout(rests);
        resting = rest;
        if (rest?.matches('[data-opens]:not([aria-expanded="true"])')) {
          rests = setTimeout(openDrops, DRAG_RESTS, rest, follower);
        } else if (!rest) {
          rests = setTimeout(closeDrops, DRAG_RESTS);
        }
      }
      const nested = out ? under?.closest('[data-fades]') : null;
      if (nested) {
        const bounds = nested.getBoundingClientRect();
        scrollAtEdge(nested, bounds.top, bounds.bottom, y);
      }
      const view = moves ? viewOf(list) : null;
      gap = null;
      if (view && !target && x >= view.rows.left && x <= view.rows.right) {
        scrollAtEdge(view.scroller, view.top, view.bottom, y);
        gap = Math.max(0, Math.min(Number(list.dataset.picks), Math.round((Math.max(view.top, Math.min(view.bottom, y)) - view.rows.top) / view.height)));
        line.style.top = `${view.rows.top - list.getBoundingClientRect().top + gap * view.height}px`;
      }
      line.hidden = gap === null;
      frame = requestAnimationFrame(follow);
    };

    if (!pointer.done) {
      follower.showPopover();
      follow();
      await new Promise((done) => {
        pointer.end = done;
      });
    }
    return { target, gap };
  } finally {
    cancelAnimationFrame(frame);
    clearTimeout(rests);
    closeDrops();
    target?.removeAttribute('data-over');
    delete root.dataset.dragging;
  }
}

/** Drags an item, and those selected with it, to where the pointer lets them go. */
async function drag(found, inside, pointer) {
  const { component } = found;
  try {
    const { target, gap } = await carry(found, inside, pointer);
    if (!pointer.cancelled && target) {
      await component.invokeMethodAsync('OnDropAsync', target.dataset.drop);
    } else if (!pointer.cancelled && gap !== null) {
      await component.invokeMethodAsync('OnMoveAsync', gap);
    }
  } finally {
    await component.invokeMethodAsync('OnLand');
  }
}

document.addEventListener('pointerdown', (event) => {
  const found = itemOf(event);
  if (!found || event.button !== 0 || event.ctrlKey || event.pointerType === 'touch'
    || (found.list.dataset.carries === undefined && found.list.dataset.moves === undefined)) {
    return;
  }
  const start = { x: event.clientX, y: event.clientY };
  const pointer = { ...start, done: false, cancelled: false, end: null };
  const inside = around(event, '[data-grip]') !== null;
  let dragging = false;

  const moved = ({ clientX, clientY }) => {
    pointer.x = clientX;
    pointer.y = clientY;
    if (!dragging && Math.hypot(clientX - start.x, clientY - start.y) >= DRAG_START) {
      dragging = true;
      drag(found, inside, pointer);
    }
  };
  const stop = (cancelled) => {
    Object.entries(handlers).forEach(([name, handler]) => removeEventListener(name, handler));
    removeEventListener('keydown', escaped, true);
    pointer.done = true;
    pointer.cancelled = cancelled;
    pointer.end?.();
  };
  const released = () => {
    stop(false);
    if (dragging) {
      // The click that ends a drag opens and selects nothing
      const still = (click) => {
        click.preventDefault();
        click.stopImmediatePropagation();
      };
      addEventListener('click', still, { capture: true, once: true });
      setTimeout(() => removeEventListener('click', still, true));
    }
  };
  const escaped = (key) => {
    if (dragging && key.key === 'Escape') {
      key.preventDefault();
      key.stopImmediatePropagation();
      stop(true);
    }
  };
  // WebKit selects the text the pointer passes over, even from an item whose text is not selectable
  const unselected = (selection) => selection.preventDefault();
  const handlers = { pointermove: moved, pointerup: released, pointercancel: () => stop(true), selectstart: unselected };
  Object.entries(handlers).forEach(([name, handler]) => addEventListener(name, handler));
  addEventListener('keydown', escaped, true);
});

/** The links and the images of an item move with it, rather than as the browser drags them. */
document.addEventListener('dragstart', (event) => {
  if (around(event, `:is([data-carries], [data-moves]) [data-item]`)) {
    event.preventDefault();
  }
});
