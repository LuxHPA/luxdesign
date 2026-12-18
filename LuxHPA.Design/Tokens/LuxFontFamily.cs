// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Tokens;

/// <summary>
/// The two font families of the design system, both variable on the <c>wght</c> axis from 100 to 900, with
/// tabular figures always on and no italics
/// </summary>
public enum LuxFontFamily
{
    /// <summary>
    /// Geist, for everything
    /// </summary>
    Sans,

    /// <summary>
    /// Geist Mono, only for audio formats, times, addresses and the SoX command
    /// </summary>
    Mono,
}
