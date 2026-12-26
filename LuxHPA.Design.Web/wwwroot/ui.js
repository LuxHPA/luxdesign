// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

// The functions of the page that have no .NET API, for the components and the pages.

let unloadGuarded = false;
window.addEventListener('beforeunload', (event) => {
  if (unloadGuarded) {
    event.preventDefault();
  }
});

/** Makes leaving the page ask for a confirmation, or stop asking. */
export function guardUnload(guard) {
  unloadGuarded = guard;
}

/** Whether the viewport matches a media query now. */
export function matchesMedia(query) {
  return matchMedia(query).matches;
}

export { themeMode, chooseTheme } from './theme.js';
export { openPopup, showDialog } from './controls.js';
export { scrollToRow, watchFirstRow, watchList, watchWidth } from './browse.js';
