// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Geometry;

/// <summary>
/// The wings of a player: two mirrored veils carried by ribbons that run from the left edge and thin, through a funnel,
/// into the chip at <see cref="Mouth"/>; the light leaves the chip towards the right. Each half of the outline is drawn
/// above the axis, at <see cref="Height"/> / 2, and mirrored under it. The constants are the outline of one half, in
/// distances from the top edge, from the axis or from the mouth; the instances are the sizes of the wings
/// </summary>
/// <param name="Width">The width of the wings, from the left edge of the ribbons to the end of <see cref="Tail"/></param>
/// <param name="Height">The height of the wings, from the top of the upper ribbon to the bottom of the lower one</param>
/// <param name="Chip">The side of the body of the chip</param>
/// <param name="Tail">The room after the chip, up to <see cref="Width"/></param>
public sealed record WingsGeometry(double Width, double Height, double Chip, double Tail)
{
    #region Constants

    /// <summary>
    /// The distance of the ribbons from the top and the bottom of the wings
    /// </summary>
    public const double Edge = 6;

    /// <summary>
    /// The length of the funnel, where the ribbons bend from their straight run into the chip
    /// </summary>
    public const double Funnel = 86;

    /// <summary>
    /// How far the ribbons of the left side reach towards the axis: they end this far above it, or at
    /// <see cref="SideLowest"/> from the edge in low wings
    /// </summary>
    public const double SideAboveAxis = 30;

    /// <summary>
    /// The shortest left side of a ribbon, from the edge
    /// </summary>
    public const double SideLowest = 26;

    /// <summary>
    /// The thickness of a ribbon along the left side
    /// </summary>
    public const double SideThickness = 6;

    /// <summary>
    /// The thickness of a ribbon along its straight run
    /// </summary>
    public const double RunThickness = 5;

    /// <summary>
    /// The pull of the outer corner of a ribbon, down from the edge, at the left
    /// </summary>
    public const double OuterCornerDrop = 14;

    /// <summary>
    /// The pull of the outer corner of a ribbon, along the edge
    /// </summary>
    public const double OuterCornerPull = 12;

    /// <summary>
    /// Where the outer corner of a ribbon ends and its straight run starts
    /// </summary>
    public const double OuterCornerEnd = 34;

    /// <summary>
    /// The pull of the outer edge of a ribbon into the funnel, from where the funnel starts
    /// </summary>
    public const double OuterFunnelPull = 44;

    /// <summary>
    /// The pull of the outer edge of a ribbon at the chip, back from it
    /// </summary>
    public const double OuterMouthPull = 40;

    /// <summary>
    /// The pull of the inner edge of a ribbon at the chip, back from it
    /// </summary>
    public const double InnerMouthPull = 44;

    /// <summary>
    /// The pull of the inner edge of a ribbon into the funnel, from where the funnel starts
    /// </summary>
    public const double InnerFunnelPull = 36;

    /// <summary>
    /// Where the inner edge of a ribbon leaves its straight run, before the funnel
    /// </summary>
    public const double InnerFunnelStart = 4;

    /// <summary>
    /// Where the inner corner of a ribbon ends and its straight run starts
    /// </summary>
    public const double InnerCornerEnd = 38;

    /// <summary>
    /// The pull of the inner corner of a ribbon, along the run
    /// </summary>
    public const double InnerCornerPull = 20;

    /// <summary>
    /// Where the outer edge of a ribbon meets the chip, above the axis
    /// </summary>
    public const double MouthOuter = 5;

    /// <summary>
    /// Where the inner edge of a ribbon meets the chip, above the axis
    /// </summary>
    public const double MouthInner = 3.4;

    /// <summary>
    /// Where a veil ends above the axis
    /// </summary>
    public const double VeilGap = 2;

    /// <summary>
    /// The opacity of the veil at the left, fading to <see cref="VeilEnd"/> at the chip
    /// </summary>
    public const double VeilStart = 0.10;

    /// <summary>
    /// The opacity of the veil at the chip
    /// </summary>
    public const double VeilEnd = 0.03;

    /// <summary>
    /// Where the middle colour of the ribbons sits, from the left edge to the mouth
    /// </summary>
    public const double RibbonMiddle = 0.55;

    /// <summary>
    /// The opacity of the ribbons of wings without a track
    /// </summary>
    public const double IdleRibbon = 0.32;

    /// <summary>
    /// The opacity of the ribbons of wings out of reach
    /// </summary>
    public const double DeadRibbon = 0.55;

    /// <summary>
    /// Where the track starts inside the veils, from the left edge
    /// </summary>
    public const double TrackStart = 18;

    /// <summary>
    /// Where the track ends inside the veils, back from the mouth
    /// </summary>
    public const double TrackEnd = 10;

    /// <summary>
    /// The distance of each half of the waveform from the axis
    /// </summary>
    public const double BarGap = 3;

    /// <summary>
    /// The room the waveform leaves to the ribbons, from the edge
    /// </summary>
    public const double BarRoom = 18;

    /// <summary>
    /// How fast the waveform falls into the funnel
    /// </summary>
    public const double FunnelFall = 1.6;

    /// <summary>
    /// How far before the chip the waveform has fallen to nothing
    /// </summary>
    public const double FunnelTip = 6;

    /// <summary>
    /// The distance of the ends of the cursor from the top and the bottom of the wings
    /// </summary>
    public const double CursorInset = 18;

    /// <summary>
    /// The room between the chip and the light that leaves it
    /// </summary>
    public const double LightGap = 2;

    /// <summary>
    /// Where the light stops being solid and starts fading, along its length
    /// </summary>
    public const double LightSolid = 0.72;

    /// <summary>
    /// The opacity of the light where it starts fading
    /// </summary>
    public const double LightSolidOpacity = 0.9;

    #endregion

    #region Static fields

    /// <summary>
    /// The wings of a player card that plays
    /// </summary>
    public static readonly WingsGeometry Card = new WingsGeometry(470, 112, 52, 40);

    /// <summary>
    /// The wings of a player card that does not play
    /// </summary>
    public static readonly WingsGeometry CardIdle = new WingsGeometry(470, 84, 44, 40);

    /// <summary>
    /// The wings of a narrow player card, as on a phone
    /// </summary>
    public static readonly WingsGeometry CardNarrow = new WingsGeometry(242, 84, 40, 26);

    #endregion

    #region Properties

    /// <summary>
    /// The axis, half the height
    /// </summary>
    public double Axis => this.Height / 2;

    /// <summary>
    /// Where the ribbons meet the chip, its left side
    /// </summary>
    public double Mouth => this.Width - this.Tail - this.Chip;

    /// <summary>
    /// Where the funnel starts
    /// </summary>
    public double FunnelStart => this.Mouth - Funnel;

    /// <summary>
    /// Where the left side of a ribbon ends, towards the axis
    /// </summary>
    public double SideEnd => Math.Max(this.Axis - SideAboveAxis, Edge + SideLowest);

    /// <summary>
    /// The tallest half of a bar of the waveform, before the funnel
    /// </summary>
    public double TallestHalf => this.Axis - Edge - BarRoom;

    #endregion

    #region Public methods

    /// <summary>
    /// The tallest half of a bar of the waveform at <paramref name="x"/>: <see cref="TallestHalf"/> before the funnel,
    /// then falling with the ribbons to nothing at <see cref="FunnelTip"/> before the mouth
    /// </summary>
    /// <param name="x">The place, from the left edge</param>
    /// <returns>The tallest half there</returns>
    public double TallestHalfAt(double x)
    {
        double funnel = this.FunnelStart;
        return x < funnel ? this.TallestHalf : Math.Max(0, this.TallestHalf * (1 - Math.Pow((x - funnel) / (Funnel - FunnelTip), FunnelFall)));
    }

    #endregion
}
