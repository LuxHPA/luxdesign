// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Geometry;

/// <summary>
/// The curved shoulder at the top of the stem of the L frame: from the inner edge of the stem at <see cref="Top"/> the
/// outline bends outwards and down to the outer edge, which it reaches <see cref="Height"/> lower. The curve is the
/// cubic Bézier from (inset + width, top) through (inset + width − <see cref="InnerPull"/>, top + <see cref="TopDrop"/>)
/// and (inset, top + <see cref="OuterDrop"/>) to (inset, top + <see cref="Height"/>), with the inset and the width of
/// the <see cref="Tokens.LuxFrame"/> of the same window class
/// </summary>
/// <param name="Top">The distance of the top of the stem from the top of the window, under the status bar if any</param>
/// <param name="Height">The height of the shoulder, from the top of the stem to where its outer edge turns straight</param>
/// <param name="InnerPull">How far the first control point lies outwards of the inner edge</param>
/// <param name="TopDrop">How far the first control point lies under the top</param>
/// <param name="OuterDrop">How far the second control point, on the outer edge, lies under the top</param>
public sealed record StemShoulder(double Top, double Height, double InnerPull, double TopDrop, double OuterDrop)
{
    #region Static fields

    /// <summary>
    /// The portrait phone, and LuxDSP narrower than <see cref="WindowClasses.TabletMinWidth"/>
    /// </summary>
    public static readonly StemShoulder Phone = new StemShoulder(12, 66, 24, 4, 30);

    /// <summary>
    /// The landscape phone, and LuxDSP lower than <see cref="WindowClasses.PhoneLandscapeMaxHeight"/>
    /// </summary>
    public static readonly StemShoulder PhoneLandscape = new StemShoulder(8, 60, 22, 4, 27);

    /// <summary>
    /// The tablet, portrait and landscape
    /// </summary>
    public static readonly StemShoulder Tablet = new StemShoulder(12, 72, 28, 4, 32);

    /// <summary>
    /// LuxDSP on the desktop
    /// </summary>
    public static readonly StemShoulder Desktop = new StemShoulder(18, 84, 32, 4, 38);

    #endregion

    #region Public methods

    /// <summary>
    /// The shoulder of a window class
    /// </summary>
    /// <param name="windowClass">The class of the window</param>
    /// <returns>The shoulder</returns>
    public static StemShoulder For(WindowClass windowClass) => windowClass switch
    {
        WindowClass.PhonePortrait => Phone,
        WindowClass.PhoneLandscape => PhoneLandscape,
        WindowClass.TabletPortrait or WindowClass.TabletLandscape => Tablet,
        WindowClass.Desktop => Desktop,
        _ => throw new ArgumentOutOfRangeException(nameof(windowClass), windowClass, null),
    };

    #endregion
}
