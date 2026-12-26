// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

// The initializer of this library: Blazor runs it once when the pages start.

import { applyTheme } from './theme.js';
import './controls.js';
import './browse.js';

// The theme in force is applied before the pages start, and the controls take their keys and their pointer.
applyTheme();
