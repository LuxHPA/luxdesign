// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Tokens;

namespace LuxHPA.Design.Geometry;

/// <summary>
/// The shape of a chip of a given side: a squircle body with three pins above and three below, centred on the body
/// </summary>
/// <param name="Side">The side of the body</param>
/// <param name="CornerRadius">The radius of the corners of the body</param>
/// <param name="PinWidth">The width of a pin</param>
/// <param name="PinLength">The length of a pin, away from the body</param>
/// <param name="PinOffset">The distance between the body and its pins</param>
/// <param name="PinPitch">The distance between the centres of two pins next to each other</param>
public sealed record ChipGeometry(double Side, double CornerRadius, double PinWidth, double PinLength, double PinOffset, double PinPitch)
{
    #region Constants

    /// <summary>
    /// The width of a pin, as a fraction of the side
    /// </summary>
    private const double PinWidthRatio = 0.06;

    /// <summary>
    /// The narrowest pin
    /// </summary>
    private const double PinWidthMin = 1.6;

    /// <summary>
    /// The length of a pin, as a fraction of the side
    /// </summary>
    private const double PinLengthRatio = 0.12;

    /// <summary>
    /// The shortest pin
    /// </summary>
    private const double PinLengthMin = 3;

    /// <summary>
    /// The distance of the pins from the body, as a fraction of the side
    /// </summary>
    private const double PinOffsetRatio = 0.08;

    /// <summary>
    /// The smallest distance of the pins from the body
    /// </summary>
    private const double PinOffsetMin = 2;

    /// <summary>
    /// The distance between two pins, as a fraction of the side
    /// </summary>
    private const double PinPitchRatio = 0.2;

    /// <summary>
    /// The side of the icon on the body, as a fraction of the side
    /// </summary>
    public const double IconRatio = 0.42;

    #endregion

    #region Public methods

    /// <summary>
    /// The shape of a chip
    /// </summary>
    /// <param name="side">The side of the body</param>
    /// <returns>The shape of the chip</returns>
    public static ChipGeometry For(double side) => new ChipGeometry(
        side,
        side * LuxShape.RadiusChipRatio,
        Math.Max(PinWidthMin, side * PinWidthRatio),
        Math.Max(PinLengthMin, side * PinLengthRatio),
        Math.Max(PinOffsetMin, side * PinOffsetRatio),
        side * PinPitchRatio);

    #endregion

    #region Properties

    /// <summary>
    /// The radius of the ends of a pin
    /// </summary>
    public double PinCornerRadius => this.PinWidth / 2;

    /// <summary>
    /// The side of the icon on the body
    /// </summary>
    public double IconSide => this.Side * IconRatio;

    #endregion
}
