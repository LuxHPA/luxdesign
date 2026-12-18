// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Tokens;

/// <summary>
/// One layer of a shadow or of a glow
/// </summary>
/// <param name="X">The horizontal offset</param>
/// <param name="Y">The vertical offset</param>
/// <param name="Blur">The blur radius</param>
/// <param name="Color">The colour, as 0xAARRGGBB</param>
public sealed record LuxShadow(double X, double Y, double Blur, uint Color);
