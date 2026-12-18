// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Tokens;

/// <summary>
/// A shadow or a glow of the design system, made of layers, in the light and in the dark theme
/// </summary>
/// <param name="Light">The layers in the light theme</param>
/// <param name="Dark">The layers in the dark theme</param>
public sealed record LuxShadows(IReadOnlyList<LuxShadow> Light, IReadOnlyList<LuxShadow> Dark)
{
    #region Properties

    /// <summary>
    /// The room the widest layer of either theme takes around the shape: its blur
    /// </summary>
    public double Reach => this.Light.Concat(this.Dark).Max(layer => layer.Blur);

    #endregion
}
