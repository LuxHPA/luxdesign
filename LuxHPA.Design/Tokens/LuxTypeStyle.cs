// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Tokens;

/// <summary>
/// A type token of the design system
/// </summary>
/// <param name="Name">The name of the design system, such as <c>type.body</c></param>
/// <param name="Family">The font family</param>
/// <param name="Size">The font size, in dp or CSS px</param>
/// <param name="LineHeight">The line height, in dp or CSS px</param>
/// <param name="Weight">The weight; a tapered title takes its weights from the taper instead</param>
/// <param name="ActiveWeight">The weight of the active element, such as the row that plays or the current letter</param>
/// <param name="Tapered">Every letter has its own weight, from the first to the last (the tapered title)</param>
/// <param name="TrackingEm">The letter spacing, in em</param>
/// <param name="Uppercase">The text is shown in capitals</param>
public sealed record LuxTypeStyle(
    string Name,
    LuxFontFamily Family,
    double Size,
    double LineHeight,
    int Weight,
    int? ActiveWeight = null,
    bool Tapered = false,
    double TrackingEm = 0,
    bool Uppercase = false);
