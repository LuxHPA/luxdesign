// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

// The keyboard, focus and placement of the controls of the design library. The controls render their state with
// Blazor; this module moves the focus, opens and places their popups and turns a key into a click on the element that
// Blazor already handles, so the choice itself always runs through the same handler as a click.

const OPEN = ':popover-open';

/** The element of a popup that holds the option or item now marked. */
function marked(popup) {
  return popup.querySelector('[data-marked]');
}

/** Marks an option or item of a popup and keeps it in view. */
function mark(popup, item, owner) {
  marked(popup)?.removeAttribute('data-marked');
  if (!item) {
    owner?.removeAttribute('aria-activedescendant');
    return;
  }
  item.setAttribute('data-marked', '');
  if (owner) {
    owner.setAttribute('aria-activedescendant', item.id);
  } else {
    popup.querySelectorAll('[role^="menuitem"]').forEach((other) => other.setAttribute('tabindex', other === item ? '0' : '-1'));
    item.focus();
  }
  item.scrollIntoView({ block: 'nearest' });
}

/** The options of a listbox, or the items of a menu, that can be chosen. */
function choices(popup) {
  return [...popup.querySelectorAll('[role="option"], [role^="menuitem"]')].filter((item) => item.getAttribute('aria-disabled') !== 'true');
}

/** The next choice from the marked one, or the first whose text starts with a letter. */
function step(popup, current, key) {
  const items = choices(popup);
  if (!items.length) {
    return null;
  }
  const index = items.indexOf(current);
  const cyclic = popup.getAttribute('role') === 'menu';
  switch (key) {
    case 'ArrowDown': return index < 0 ? items[0] : items[cyclic ? (index + 1) % items.length : Math.min(index + 1, items.length - 1)];
    case 'ArrowUp': return index < 0 ? items[items.length - 1] : items[cyclic ? (index - 1 + items.length) % items.length : Math.max(index - 1, 0)];
    case 'Home': return items[0];
    case 'End': return items[items.length - 1];
    default: {
      const letter = key.toLocaleLowerCase();
      const ordered = [...items.slice(index + 1), ...items.slice(0, index + 1)];
      return ordered.find((item) => item.textContent.trim().toLocaleLowerCase().startsWith(letter)) ?? current;
    }
  }
}

/** Where the pointer was when the right button opened a menu, and what had the focus. */
const pointed = new WeakMap();

/**
 * Places a popup under its anchor, or above it when there is no room below, within the viewport; a popup aligned
 * beside its anchor opens at its right, from its top, rising as far as the viewport asks; one opened by the right button
 * opens at the pointer.
 */
function place(popup, anchor) {
  const margin = 8;
  const point = pointed.get(popup);
  if (point) {
    popup.style.maxHeight = `${innerHeight - 2 * margin}px`;
    popup.style.top = `${Math.max(margin, Math.min(point.y, innerHeight - margin - popup.offsetHeight))}px`;
    popup.style.left = `${Math.max(margin, Math.min(point.x, innerWidth - margin - popup.offsetWidth))}px`;
    return;
  }
  const bounds = anchor.getBoundingClientRect();
  if (popup.dataset.align === 'beside') {
    popup.style.maxHeight = '';
    const room = innerHeight - 2 * margin;
    if (popup.offsetHeight > room) {
      popup.style.maxHeight = `${room}px`;
    }
    popup.style.top = `${Math.max(margin, Math.min(bounds.top, innerHeight - margin - popup.offsetHeight))}px`;
    popup.style.left = `${Math.min(bounds.right + margin, innerWidth - popup.offsetWidth - margin)}px`;
    return;
  }
  const widen = Number(popup.dataset.widen ?? 0);
  if (popup.dataset.widen !== undefined) {
    popup.style.minWidth = `${bounds.width + 2 * widen}px`;
  }
  popup.style.maxHeight = '';
  const height = popup.offsetHeight;
  const below = innerHeight - bounds.bottom - margin;
  const above = bounds.top - margin;
  const up = height > below && above > below;
  const room = up ? above : below;
  if (height > room) {
    popup.style.maxHeight = `${room}px`;
  }
  const top = up ? bounds.top - Math.min(height, room) : bounds.bottom;
  const width = popup.offsetWidth;
  const alignEnd = popup.dataset.align === 'end';
  let left = alignEnd ? bounds.right - width : bounds.left - widen;
  left = Math.max(margin, Math.min(left, innerWidth - width - margin));
  popup.style.top = `${top}px`;
  popup.style.left = `${left}px`;
}

/** The anchor of a popup: the element whose id it names. */
function anchorOf(popup) {
  return document.getElementById(popup.dataset.anchor);
}

/** The popup an element opens, if any. */
function popupOf(trigger) {
  return trigger.id ? document.querySelector(`[data-anchor="${CSS.escape(trigger.id)}"][popover]`) : null;
}

/** Opens a popup at its anchor, marking the chosen option, or the first or last choice. */
function open(popup, from) {
  const anchor = anchorOf(popup);
  if (!anchor || popup.matches(OPEN)) {
    return;
  }
  document.querySelectorAll(`[popover="manual"][data-anchor]${OPEN}`).forEach((other) => close(other, false));
  popup.showPopover();
  anchor.setAttribute('aria-expanded', 'true');
  place(popup, anchor);
  const listbox = popup.getAttribute('role') === 'listbox';
  const items = choices(popup);
  const start = from === 'last' ? items[items.length - 1]
    : listbox ? popup.querySelector('[aria-selected="true"]') ?? items[0] : items[0];
  mark(popup, start, listbox ? anchor : null);
  // A popup of controls rather than choices, as the volume, gives the focus to its last control, the one it opens for
  if (popup.getAttribute('role') === 'dialog') {
    [...popup.querySelectorAll('button:not(:disabled), input:not(:disabled)')].at(-1)?.focus();
  }
}

/** Opens the popup of the element with an id. */
export function openPopup(anchor) {
  open(popupOf(document.getElementById(anchor)));
}

/** Closes a popup, giving the focus back to its anchor when asked. */
function close(popup, refocus) {
  if (!popup.matches(OPEN)) {
    return;
  }
  const back = pointed.get(popup)?.focused ?? anchorOf(popup);
  popup.hidePopover();
  if (refocus) {
    // A row of a list leaves the focus to the list, whose keys go on from it, and which stays where it is scrolled
    const list = back?.closest('[data-list][tabindex]');
    (list ?? back)?.focus({ preventScroll: Boolean(list) });
  }
}

/** Keeps the anchors in step with their popups, whatever closed them. */
document.addEventListener('toggle', (event) => {
  const popup = event.target;
  if (!(popup instanceof HTMLElement) || !popup.dataset.anchor) {
    return;
  }
  const anchor = anchorOf(popup);
  if (event.newState === 'closed') {
    anchor?.setAttribute('aria-expanded', 'false');
    anchor?.removeAttribute('aria-activedescendant');
    marked(popup)?.removeAttribute('data-marked');
    pointed.delete(popup);
    resized.unobserve(popup);
  } else if (popup.dataset.align === 'beside') {
    resized.observe(popup);
  }
}, true);

/**
 * The right button on an item with a menu opens the menu of its ⋮ at the pointer, also where the row is itself a link, which is
 * a cell of it; on a link inside a cell the browser opens its own.
 */
document.addEventListener('contextmenu', (event) => {
  const target = event.target instanceof Element ? event.target : null;
  const item = target?.closest('[popover]') ? null : target?.closest('[data-context]');
  const trigger = item?.querySelector('[aria-haspopup="menu"]');
  if (!trigger || (item.getAttribute('role') === 'row' && target.closest('a[href]:not([role="gridcell"])'))) {
    return;
  }
  event.preventDefault();
  const popup = popupOf(trigger);
  if (!popup.matches(OPEN)) {
    pointed.set(popup, { x: event.clientX, y: event.clientY, focused: document.activeElement });
    open(popup);
  }
});

/** A trigger opens its popup; a choice closes the popup it is in, after Blazor has its click. */
document.addEventListener('click', (event) => {
  const target = event.target instanceof Element ? event.target : null;
  const choice = target?.closest('[role="option"], [role^="menuitem"]');
  const inPopup = choice?.closest('[popover][data-anchor]');
  if (choice && inPopup) {
    if (choice.getAttribute('aria-disabled') !== 'true' && inPopup.dataset.keepOpen === undefined) {
      // After Tab chose the option, the focus has already moved on and stays there
      setTimeout(() => close(inPopup, inPopup.contains(document.activeElement) || document.activeElement === anchorOf(inPopup) || document.activeElement === document.body));
    }
    return;
  }
  const trigger = target?.closest('[aria-haspopup]');
  const popup = trigger && !trigger.disabled ? popupOf(trigger) : null;
  if (popup) {
    if (popup.matches(OPEN)) {
      close(popup, false);
    } else {
      open(popup);
    }
  }
});

/** A press outside an open popup and its anchor closes the popup, as a press on the anchor itself does through its click. */
document.addEventListener('pointerdown', (event) => {
  document.querySelectorAll(`[popover="manual"][data-anchor]${OPEN}`).forEach((popup) => {
    const anchor = anchorOf(popup);
    if (!popup.contains(event.target) && !anchor?.contains(event.target)) {
      close(popup, false);
    }
  });
}, true);

/** A popup of controls closes when the focus moves on, out of it and of its anchor. */
document.addEventListener('focusin', (event) => {
  document.querySelectorAll(`[role="dialog"][popover][data-anchor]${OPEN}`).forEach((popup) => {
    if (!popup.contains(event.target) && !anchorOf(popup)?.contains(event.target)) {
      close(popup, false);
    }
  });
});

/** The keys of a trigger, a listbox, a menu, tabs, a number field and an element with keys of its own. */
document.addEventListener('keydown', (event) => {
  const target = event.target instanceof Element ? event.target : null;
  if (!target || event.defaultPrevented) {
    return;
  }
  const key = event.key;

  // The menu key on an item, or on a list for its current row, opens the menu of its ⋮
  if (key === 'ContextMenu' || (key === 'F10' && event.shiftKey)) {
    const item = document.getElementById(target.getAttribute('aria-activedescendant')) ?? target.closest('[data-context]');
    const trigger = item?.querySelector('[aria-haspopup="menu"]');
    if (trigger) {
      event.preventDefault();
      open(popupOf(trigger));
    }
    return;
  }

  // A select: the focus stays on its button, which names the marked option
  if (target.getAttribute('aria-haspopup') === 'listbox') {
    const popup = popupOf(target);
    if (!popup) {
      return;
    }
    if (!popup.matches(OPEN)) {
      if (key === 'Enter' || key === ' ' || key === 'ArrowDown' || key === 'ArrowUp') {
        event.preventDefault();
        open(popup);
      }
      return;
    }
    const current = marked(popup);
    if (key === 'Escape') {
      event.preventDefault();
      close(popup, true);
    } else if (key === 'Enter' || key === ' ') {
      event.preventDefault();
      current?.click();
    } else if (key === 'Tab') {
      current?.click();
    } else if (['ArrowDown', 'ArrowUp', 'Home', 'End'].includes(key) || (key.length === 1 && key !== ' ' && !event.ctrlKey && !event.metaKey && !event.altKey)) {
      event.preventDefault();
      mark(popup, step(popup, current, key), target);
    }
    return;
  }

  // A menu button: the focus moves into the menu
  if (target.getAttribute('aria-haspopup') === 'menu') {
    const popup = popupOf(target);
    if (popup && !popup.matches(OPEN) && (key === 'Enter' || key === ' ' || key === 'ArrowDown' || key === 'ArrowUp')) {
      event.preventDefault();
      open(popup, key === 'ArrowUp' ? 'last' : 'first');
    }
    return;
  }

  // An item of an open menu
  const menu = target.closest('[role="menu"][popover]');
  if (menu) {
    if (key === 'Escape') {
      event.preventDefault();
      close(menu, true);
    } else if (key === 'Tab') {
      close(menu, false);
    } else if (key === 'Enter' || key === ' ') {
      event.preventDefault();
      target.closest('[role^="menuitem"]')?.click();
    } else if (['ArrowDown', 'ArrowUp', 'Home', 'End'].includes(key) || (key.length === 1 && !event.ctrlKey && !event.metaKey && !event.altKey)) {
      event.preventDefault();
      mark(menu, step(menu, target.closest('[role^="menuitem"]'), key), null);
    }
    return;
  }

  // A popup of controls
  const controls = target.closest('[role="dialog"][popover][data-anchor]');
  if (controls && key === 'Escape') {
    event.preventDefault();
    close(controls, true);
    return;
  }

  // A tab: the arrows, Home and End move to a tab and select it
  if (target.getAttribute('role') === 'tab') {
    const tabs = [...target.closest('[role="tablist"]').querySelectorAll('[role="tab"]:not([disabled])')];
    const index = tabs.indexOf(target);
    const next = key === 'ArrowRight' ? tabs[(index + 1) % tabs.length]
      : key === 'ArrowLeft' ? tabs[(index - 1 + tabs.length) % tabs.length]
        : key === 'Home' ? tabs[0] : key === 'End' ? tabs[tabs.length - 1] : null;
    if (next) {
      event.preventDefault();
      next.focus();
      next.click();
    }
    return;
  }

  // A number field: the keys that step its value change nothing else on the page
  if (target.getAttribute('role') === 'spinbutton' && ['ArrowUp', 'ArrowDown', 'PageUp', 'PageDown', 'Home', 'End'].includes(key)) {
    if ((key === 'Home' || key === 'End') && !target.hasAttribute(key === 'Home' ? 'aria-valuemin' : 'aria-valuemax')) {
      return;
    }
    event.preventDefault();
    return;
  }

  // An element that takes keys of its own, listed in data-own-keys, as the cursor of a graph: they change nothing else on the page
  if (target.dataset.ownKeys?.split(' ').includes(key)) {
    event.preventDefault();
  }
}, true);

/** An open popup follows its anchor when the page scrolls, the window or a dialog changes size, and one opened at the pointer closes; its own scroll moves nothing. */
function replaceOpen(event) {
  document.querySelectorAll(`[popover][data-anchor]${OPEN}`).forEach((popup) => {
    const anchor = anchorOf(popup);
    if (event?.target instanceof Node && popup.contains(event.target)) {
      return;
    }
    if (pointed.has(popup)) {
      close(popup, true);
    } else if (anchor) {
      place(popup, anchor);
    }
  });
}
addEventListener('resize', replaceOpen);
addEventListener('scroll', replaceOpen, true);

// Dialogs: the focus goes back to what opened them
const openers = new WeakMap();

/** The dialogs opened, oldest first: the last one still open is on top. */
const shown = [];

/** Watches the open dialogs and the popups beside their anchor, whose size changes as their content arrives. */
const resized = new ResizeObserver(() => replaceOpen());

/**
 * Escape cancels the dialog on top, and only that one: the browser would close at once, without asking them, the dialogs
 * opened while the user pressed only Escape, as a confirmation opened by the Escape on the dialog under it.
 */
document.addEventListener('keydown', (event) => {
  if (event.key !== 'Escape' || event.defaultPrevented) {
    return;
  }
  const top = shown.findLast((dialog) => dialog.open);
  if (top) {
    event.preventDefault();
    top.dispatchEvent(new Event('cancel', { cancelable: true }));
  }
});

/** Opens a dialog as modal, with the focus on its first field, on the option in force of a choice, or on its first action that destroys nothing. */
export function showDialog(dialog) {
  if (!dialog || dialog.open) {
    return;
  }
  openers.set(dialog, document.activeElement);
  shown.splice(0, shown.length, ...shown.filter((other) => other.open && other.isConnected), dialog);
  dialog.showModal();
  // The toasts of the dialog go on the top layer after it, above it and placed on the window
  dialog.querySelectorAll('.lux-snackbar-region[popover]').forEach((region) => region.showPopover());
  resized.observe(dialog);
  const first = dialog.querySelector('input:not([type="hidden"]):not([type="file"]):not([disabled]), textarea:not([disabled]), [data-chooses-files]:not([disabled])')
    ?? dialog.querySelector('[data-autofocus]')
    ?? dialog.querySelector('.lux-dialog-actions button:not([data-danger]):not([disabled])');
  (first?.type === 'radio' ? dialog.querySelector(`input[name="${CSS.escape(first.name)}"]:checked`) ?? first : first)?.focus();
}

/** Closes a dialog and gives the focus back to what opened it. */
function closeDialog(dialog) {
  if (!dialog?.open) {
    return;
  }
  dialog.querySelectorAll('.lux-snackbar-region[popover]:popover-open').forEach((region) => region.hidePopover());
  dialog.close();
  resized.unobserve(dialog);
  const opener = openers.get(dialog);
  if (opener instanceof HTMLElement && opener.isConnected) {
    opener.focus();
  }
}

/** A dialog drawn closed closes, also when it was drawn while the connection was lost: the page receives it once back. */
new MutationObserver((records) => records
  .filter(({ target }) => target.dataset.closed !== undefined)
  .forEach(({ target }) => closeDialog(target)))
  .observe(document, { subtree: true, attributeFilter: ['data-closed'] });

/** The dialog whose scrim the press now down started on, outside any popup open at that moment. */
let pressedScrim = null;

/**
 * Whether a point falls on the scrim of an open dialog that closes on it: on the dialog itself, outside its box. While an
 * action of the dialog runs, the dialog stays open.
 */
function onScrim(dialog, event) {
  if (!(dialog instanceof HTMLDialogElement) || !dialog.open || dialog.dataset.closeOnScrim === undefined
    || dialog.querySelector('.lux-dialog-actions [aria-busy="true"]')) {
    return false;
  }
  const box = dialog.getBoundingClientRect();
  return event.clientX < box.left || event.clientX > box.right || event.clientY < box.top || event.clientY > box.bottom;
}

/**
 * A press starts a tap on the scrim only on the scrim itself, and while no popup is open, which the same press closes
 * alone; it runs before the popups close on it.
 */
addEventListener('pointerdown', (event) => {
  pressedScrim = onScrim(event.target, event) && !document.querySelector(`[popover][data-anchor]${OPEN}`) ? event.target : null;
}, true);

/** A tap that starts and ends on the scrim cancels its dialog; a drag or a selection from inside the dialog does not. */
document.addEventListener('click', (event) => {
  const dialog = pressedScrim;
  pressedScrim = null;
  if (dialog && event.target === dialog && onScrim(dialog, event)) {
    dialog.dispatchEvent(new Event('cancel', { cancelable: true }));
  }
});

/** A button that chooses files opens its file input within the click, as the browser requires. */
document.addEventListener('click', (event) => {
  const button = event.target instanceof Element ? event.target.closest('[data-chooses-files]') : null;
  if (button && !button.disabled) {
    document.getElementById(button.dataset.choosesFiles)?.click();
  }
});

// Tapered titles: each takes the largest size, from the one of the window class, that keeps it on one line. A field
// that edits a title (data-taper-scope) takes the size of the title it draws.

const TAPER = '[data-taper-steps]';

/**
 * The pixels a title may measure less than its text and still hold it: a title as wide as its text measures one less
 * when the text ends within a pixel.
 */
const TAPER_SLACK = 1;

/** The width each title was fitted at, so that a change of its height alone fits nothing again. */
const fittedWidths = new WeakMap();

/** Fits a title on one line, stepping down from the size of the window class; a title that still does not fit scrolls. */
function fitTitle(title, force) {
  const width = title.clientWidth;
  if (!width || (!force && fittedWidths.get(title) === width)) {
    return;
  }
  fittedWidths.set(title, width);
  // A scrolling title is measured standing still
  title.removeAttribute('data-overflowing');
  const scope = title.closest('[data-taper-scope]') ?? title;
  const steps = title.dataset.taperSteps.split(' ');
  const first = Number(getComputedStyle(title).getPropertyValue('--lux-taper-first')) || 0;
  for (let index = first; index < steps.length; index++) {
    scope.style.setProperty('--taper-font', `var(--lux-${steps[index]})`);
    scope.style.setProperty('--taper-tracking', `var(--lux-${steps[index]}-tracking)`);
    if (title.scrollWidth <= title.clientWidth + TAPER_SLACK) {
      break;
    }
  }
  fitMarquee(title);
}

const resizedTitles = new ResizeObserver((entries) => entries.forEach((entry) => fitTitle(entry.target, false)));

/** The titles in or around the nodes a change touched. */
function titlesOf(nodes) {
  const titles = new Set();
  nodes.forEach((node) => {
    const element = node instanceof Element ? node : node.parentElement;
    const around = element?.closest(TAPER);
    if (around) {
      titles.add(around);
    }
    element?.querySelectorAll(TAPER).forEach((title) => titles.add(title));
  });
  return titles;
}

/** Titles that appear are watched; titles whose text changes are fitted again; titles that go are no longer watched. */
new MutationObserver((records) => {
  titlesOf(records.flatMap((record) => [...record.removedNodes])).forEach((title) => {
    if (!title.isConnected) {
      resizedTitles.unobserve(title);
    }
  });
  titlesOf(records.flatMap((record) => [record.target, ...record.addedNodes])).forEach((title) => {
    if (title.isConnected) {
      resizedTitles.observe(title);
      fitTitle(title, true);
    }
  });
}).observe(document.body, { childList: true, subtree: true, characterData: true });

/** The fonts change the width of every title once they arrive. */
document.fonts.ready.then(() => document.querySelectorAll(TAPER).forEach((title) => fitTitle(title, true)));

// Scrolling labels: a label on one line that does not fit its box scrolls back and forth to show all of it; one that
// fits stays still. The distance and the time of the scroll follow the overflow, at the same speed for every label.

const MARQUEE = '[data-marquee]';

/** The pixels a scrolling label moves per second. */
const MARQUEE_SPEED = 24;

/** Measures a label and makes it scroll by what overflows its box, or stand still when nothing does. */
function fitMarquee(label) {
  const text = label.firstElementChild;
  if (!text) {
    return;
  }
  const overflow = text.scrollWidth - label.clientWidth;
  // A label as wide as its text measures a pixel less than the text when the text ends within a pixel
  if (overflow > 1) {
    label.style.setProperty('--marquee-shift', `${-overflow}px`);
    label.style.setProperty('--marquee-time', `${Math.max(4, (2 * overflow) / MARQUEE_SPEED + 3)}s`);
    label.setAttribute('data-overflowing', '');
  } else {
    label.removeAttribute('data-overflowing');
  }
}

const resizedMarquees = new ResizeObserver((entries) => entries.forEach((entry) => fitMarquee(entry.target)));

/** The labels in or around the nodes a change touched. */
function marqueesOf(nodes) {
  const labels = new Set();
  nodes.forEach((node) => {
    const element = node instanceof Element ? node : node.parentElement;
    const around = element?.closest(MARQUEE);
    if (around) {
      labels.add(around);
    }
    element?.querySelectorAll(MARQUEE).forEach((label) => labels.add(label));
  });
  return labels;
}

/** Labels that appear are watched; labels whose text changes are measured again; labels that go are no longer watched. */
new MutationObserver((records) => {
  marqueesOf(records.flatMap((record) => [...record.removedNodes])).forEach((label) => {
    if (!label.isConnected) {
      resizedMarquees.unobserve(label);
    }
  });
  marqueesOf(records.flatMap((record) => [record.target, ...record.addedNodes])).forEach((label) => {
    if (label.isConnected) {
      resizedMarquees.observe(label);
      fitMarquee(label);
    }
  });
}).observe(document.body, { childList: true, subtree: true, characterData: true });

/** The fonts change the width of every label once they arrive. */
document.fonts.ready.then(() => document.querySelectorAll(MARQUEE).forEach((label) => fitMarquee(label)));
