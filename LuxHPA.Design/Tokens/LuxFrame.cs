// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Geometry;

namespace LuxHPA.Design.Tokens;

/// <summary>
/// The measures of the L frame for each window class, in dp or CSS px
/// </summary>
/// <param name="StemWidth">The width of the stem</param>
/// <param name="StemInset">The distance of the stem from the left edge</param>
/// <param name="ContentLeft">Where the content starts, from the left edge</param>
/// <param name="ContentRight">The margin of the content from the right edge</param>
/// <param name="FootHeight">The area reserved at the bottom for the foot</param>
/// <param name="FootChip">The side of the chip of the foot</param>
/// <param name="NavPitch">The distance between two destinations on the stem</param>
/// <param name="NavIcon">The icon of a destination</param>
/// <param name="NavChip">The side of the chip of the active destination</param>
/// <param name="NavLabels">The destinations carry their label, under their icon or beside it</param>
/// <param name="HeaderMin">The smallest height of the row of the page title</param>
public sealed record LuxFrame(
    double StemWidth,
    double StemInset,
    double ContentLeft,
    double ContentRight,
    double FootHeight,
    double FootChip,
    double NavPitch,
    double NavIcon,
    double NavChip,
    bool NavLabels,
    double HeaderMin)
{
    #region Static fields

    /// <summary>
    /// The portrait phone, and LuxDSP narrower than <see cref="WindowClasses.TabletMinWidth"/>
    /// </summary>
    public static readonly LuxFrame Phone = new LuxFrame(40, 0, 48, 20, 112, 50, 58, 21, 34, false, 64);

    /// <summary>
    /// The landscape phone, and LuxDSP lower than <see cref="WindowClasses.PhoneLandscapeMaxHeight"/>
    /// </summary>
    public static readonly LuxFrame PhoneLandscape = new LuxFrame(36, 0, 43, 20, 112, 44, 40, 19, 30, false, 64);

    /// <summary>
    /// The tablet, portrait and landscape
    /// </summary>
    public static readonly LuxFrame Tablet = new LuxFrame(53, 0, 65, 28, 120, 54, 62, 22, 36, false, 64);

    /// <summary>
    /// LuxDSP on the desktop
    /// </summary>
    public static readonly LuxFrame Desktop = new LuxFrame(66, 18, 116, 30, 112, 46, 78, 22, 38, true, 72);

    /// <summary>
    /// The desktop with a foot: the destinations are rows, their labels beside the stem, as many as a music library has
    /// </summary>
    public static readonly LuxFrame Wide = Desktop with { ContentLeft = 290, NavPitch = 30, NavIcon = 18, NavChip = 24 };

    /// <summary>
    /// <see cref="Wide"/> in a window narrower than <see cref="WindowClasses.NavLabelsMinWidth"/>: the icons alone
    /// </summary>
    public static readonly LuxFrame WideNarrow = Wide with { ContentLeft = 108, NavLabels = false };

    #endregion

    #region Public methods

    /// <summary>
    /// The frame of a window class
    /// </summary>
    /// <param name="windowClass">The class of the window</param>
    /// <returns>The measures of the frame</returns>
    public static LuxFrame For(WindowClass windowClass) => windowClass switch
    {
        WindowClass.PhonePortrait => Phone,
        WindowClass.PhoneLandscape => PhoneLandscape,
        WindowClass.TabletPortrait or WindowClass.TabletLandscape => Tablet,
        WindowClass.Desktop => Desktop,
        _ => throw new ArgumentOutOfRangeException(nameof(windowClass), windowClass, null),
    };

    #endregion
}
