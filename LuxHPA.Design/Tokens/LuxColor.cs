// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Tokens;

/// <summary>
/// A colour of the design system, with its value in the light and in the dark theme
/// </summary>
/// <param name="Name">The name of the design system, such as <c>surface.bg</c></param>
/// <param name="Light">The value in the light theme, as 0xAARRGGBB</param>
/// <param name="Dark">The value in the dark theme, as 0xAARRGGBB</param>
public sealed record LuxColor(string Name, uint Light, uint Dark);
