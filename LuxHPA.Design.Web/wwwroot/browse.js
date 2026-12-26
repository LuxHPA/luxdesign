// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

// The parts of the music pages that answer in the browser, before the server knows: the sliders under the pointer, the
// shelves, the fades of a list, the letter index, and the measures that lists and the track line take from the page.

/** Calls back with each element of a selector that appears, or whose attributes named change. */
function follow(selector, attributes, found) {
  new MutationObserver((records) => {
    const elements = new Set();
    records.forEach((record) => (record.type === 'attributes' ? [record.target] : [...record.addedNodes]).forEach((node) => {
      const element = node instanceof Element ? node : node.parentElement;
      const around = element?.closest(selector);
      if (around) {
        elements.add(around);
      }
      element?.querySelectorAll(selector).forEach((inner) => elements.add(inner));
    }));
    elements.forEach((element) => element.isConnected && found(element));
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

/** Moves a slider nobody holds to the value of the server. */
function followServer(slider) {
  const input = slider.querySelector('input');
  if (slider.dataset.held === undefined) {
    input.value = slider.dataset.value;
    drawSlider(slider, input, Number(slider.dataset.value));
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

/** The element a list scrolls in, and where the list starts in it. */
function scrollerOf(list) {
  const scroller = list.closest('[data-scroller]');
  return { scroller, top: list.getBoundingClientRect().top - scroller.getBoundingClientRect().top + scroller.scrollTop };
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
