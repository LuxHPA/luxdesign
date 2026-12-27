// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Tokens;

namespace LuxHPA.Design.Geometry;

/// <summary>
/// The shape of a tile of a given side, a squircle
/// </summary>
/// <param name="Side">The side</param>
/// <param name="CornerRadius">The radius of the corners</param>
public sealed record TileGeometry(double Side, double CornerRadius)
{
    #region Constants

    /// <summary>
    /// The side of the icon, as a fraction of the side
    /// </summary>
    public const double IconRatio = 0.42;

    #endregion

    #region Public methods

    /// <summary>
    /// The shape of a tile
    /// </summary>
    /// <param name="side">The side</param>
    /// <returns>The shape of the tile</returns>
    public static TileGeometry For(double side) => new TileGeometry(side, side * LuxShape.RadiusTileRatio);

    #endregion

    #region Properties

    /// <summary>
    /// The side of the icon
    /// </summary>
    public double IconSide => this.Side * IconRatio;

    #endregion
}
