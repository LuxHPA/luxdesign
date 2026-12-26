// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Tokens;

/// <summary>
/// The type scale of the design system
/// </summary>
public static class LuxType
{
    #region Static fields

    /// <summary>
    /// The page title on a portrait phone and on a tablet
    /// </summary>
    public static readonly LuxTypeStyle Display = new LuxTypeStyle("type.display", LuxFontFamily.Sans, 40, 44, 720, Tapered: true, TrackingEm: -0.01);

    /// <summary>
    /// The page title on a landscape phone, the track title of the player, the title of a detail
    /// </summary>
    public static readonly LuxTypeStyle DisplayMd = new LuxTypeStyle("type.display-md", LuxFontFamily.Sans, 30, 36, 720, Tapered: true, TrackingEm: -0.01);

    /// <summary>
    /// The title of a sheet, a dialog, an empty or error state
    /// </summary>
    public static readonly LuxTypeStyle DisplaySm = new LuxTypeStyle("type.display-sm", LuxFontFamily.Sans, 22, 28, 720, Tapered: true, TrackingEm: -0.01);

    /// <summary>
    /// The main action of the action sheet, the search field
    /// </summary>
    public static readonly LuxTypeStyle Title = new LuxTypeStyle("type.title", LuxFontFamily.Sans, 17, 22, 600);

    /// <summary>
    /// Text, row titles, field values
    /// </summary>
    public static readonly LuxTypeStyle Body = new LuxTypeStyle("type.body", LuxFontFamily.Sans, 15, 22, 400);

    /// <summary>
    /// The title of a media row and buttons; 650 on the row that plays
    /// </summary>
    public static readonly LuxTypeStyle BodyStrong = new LuxTypeStyle("type.body-strong", LuxFontFamily.Sans, 15, 22, 550, ActiveWeight: 650);

    /// <summary>
    /// The title under a cover, a destination beside the stem
    /// </summary>
    public static readonly LuxTypeStyle Item = new LuxTypeStyle("type.item", LuxFontFamily.Sans, 14, 19, 550, ActiveWeight: 650);

    /// <summary>
    /// Row subtitles and summaries, in <c>text.2</c>
    /// </summary>
    public static readonly LuxTypeStyle Secondary = new LuxTypeStyle("type.secondary", LuxFontFamily.Sans, 13, 18, 400);

    /// <summary>
    /// Field labels, field errors, tags, data
    /// </summary>
    public static readonly LuxTypeStyle Caption = new LuxTypeStyle("type.caption", LuxFontFamily.Sans, 12, 16, 400);

    /// <summary>
    /// Group and shelf headings, in capitals and <c>text.2</c>
    /// </summary>
    public static readonly LuxTypeStyle Label = new LuxTypeStyle("type.label", LuxFontFamily.Sans, 10.5, 14, 500, TrackingEm: 0.24, Uppercase: true);

    /// <summary>
    /// Audio formats such as <c>24/96</c> or <c>DSD64</c>, times, addresses, in <c>text.2</c>
    /// </summary>
    public static readonly LuxTypeStyle Mono = new LuxTypeStyle("type.mono", LuxFontFamily.Mono, 11, 16, 400);

    /// <summary>
    /// Numeric values in the fields of LuxDSP, the SoX command
    /// </summary>
    public static readonly LuxTypeStyle MonoLg = new LuxTypeStyle("type.mono-lg", LuxFontFamily.Mono, 14, 20, 400);

    /// <summary>
    /// The letters of the alphabetical index; 700 on the current letter
    /// </summary>
    public static readonly LuxTypeStyle Index = new LuxTypeStyle("type.index", LuxFontFamily.Sans, 9.5, 10, 500, ActiveWeight: 700);

    /// <summary>
    /// Every type token, in the order of the design system
    /// </summary>
    public static readonly IReadOnlyList<LuxTypeStyle> All =
        [Display, DisplayMd, DisplaySm, Title, Body, BodyStrong, Item, Secondary, Caption, Label, Mono, MonoLg, Index];

    #endregion
}
