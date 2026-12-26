// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Geometry;

/// <summary>
/// The bend at the bottom of the stem of a frame with a foot: the ribbon turns right and thins into the thread of the
/// foot. Its outer edge leaves the vertical before the axis of the foot, its inner edge a little higher, and both arrive
/// flat at <see cref="Reach"/>, on the two sides of the axis
/// </summary>
public static class StemBend
{
    #region Constants

    /// <summary>
    /// Where the ribbon has become the thread, from the outer edge of the stem
    /// </summary>
    public const double Reach = 150;

    /// <summary>
    /// How far above the axis the outer edge leaves the vertical
    /// </summary>
    public const double OuterStart = 86;

    /// <summary>
    /// How far above the axis the first handle of the outer edge is, on the edge itself
    /// </summary>
    public const double OuterPullDown = 20;

    /// <summary>
    /// The second handle of the outer edge, from the outer edge
    /// </summary>
    public const double OuterPullRight = 62;

    /// <summary>
    /// How far above the axis the inner edge leaves the vertical
    /// </summary>
    public const double InnerStart = 92;

    /// <summary>
    /// How far above the axis the first handle of the inner edge is, on the edge itself
    /// </summary>
    public const double InnerPullUp = 22;

    /// <summary>
    /// The second handle of the inner edge, from the outer edge
    /// </summary>
    public const double InnerPullRight = 100;

    /// <summary>
    /// How far under the axis the ribbon ends, where it has become the thread
    /// </summary>
    public const double Below = 1.6;

    /// <summary>
    /// How far above the axis the ribbon starts, where it has become the thread
    /// </summary>
    public const double Above = 1.4;

    /// <summary>
    /// The height of the bend, from where its inner edge leaves the vertical to its lowest point
    /// </summary>
    public const double Height = InnerStart + Below;

    #endregion
}
