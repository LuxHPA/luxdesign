// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Tokens;

/// <summary>
/// The colours of the design system: neutral surfaces, the pine teal as the only accent, and the status colours
/// </summary>
public static class LuxColors
{
    #region Static fields

    /// <summary>
    /// The background of a page
    /// </summary>
    public static readonly LuxColor SurfaceBg = new LuxColor("surface.bg", 0xFFECEEF0, 0xFF090A0C);

    /// <summary>
    /// Sheets, dialogs, menus and cards
    /// </summary>
    public static readonly LuxColor Surface1 = new LuxColor("surface.1", 0xFFF8F9FA, 0xFF121417);

    /// <summary>
    /// Cover placeholders and keys; never the background of accent text
    /// </summary>
    public static readonly LuxColor Surface2 = new LuxColor("surface.2", 0xFFDFE2E6, 0xFF1A1D21);

    /// <summary>
    /// Hairlines and the ring of raised surfaces: #0c1014 at 11% in the light theme, white at 9% in the dark one
    /// </summary>
    public static readonly LuxColor Rule = new LuxColor("rule", 0x1C0C1014, 0x17FFFFFF);

    /// <summary>
    /// Main text and icons
    /// </summary>
    public static readonly LuxColor Text1 = new LuxColor("text.1", 0xFF101316, 0xFFEEF0F2);

    /// <summary>
    /// Secondary text and icons
    /// </summary>
    public static readonly LuxColor Text2 = new LuxColor("text.2", 0xFF59616A, 0xFF99A0A8);

    /// <summary>
    /// Tertiary text: captions, a row that is off
    /// </summary>
    public static readonly LuxColor Text3 = new LuxColor("text.3", 0xFF626A73, 0xFF7F8790);

    /// <summary>
    /// Outlines of controls, tracks and nodes that are off; never text
    /// </summary>
    public static readonly LuxColor Line = new LuxColor("line", 0xFF767E87, 0xFF6B727A);

    /// <summary>
    /// The top of the vertical gradient of the stem, and the start of the snackbar
    /// </summary>
    public static readonly LuxColor Ribbon1 = new LuxColor("ribbon.1", 0xFF0D0F12, 0xFFF6F7F9);

    /// <summary>
    /// The middle of the vertical gradient of the stem, and the end of the snackbar
    /// </summary>
    public static readonly LuxColor Ribbon2 = new LuxColor("ribbon.2", 0xFF262B31, 0xFFC9CED4);

    /// <summary>
    /// The bottom of the vertical gradient of the stem
    /// </summary>
    public static readonly LuxColor Ribbon3 = new LuxColor("ribbon.3", 0xFF58606A, 0xFF858C95);

    /// <summary>
    /// Icons and text on the ribbon
    /// </summary>
    public static readonly LuxColor OnRibbon = new LuxColor("on-ribbon", 0xFFF1F3F5, 0xFF101316);

    /// <summary>
    /// The pine teal: light, active, focus, primary button
    /// </summary>
    public static readonly LuxColor Accent = new LuxColor("accent", 0xFF0F7572, 0xFF61A4A1);

    /// <summary>
    /// Text and icons on <see cref="Accent"/>
    /// </summary>
    public static readonly LuxColor OnAccent = new LuxColor("on-accent", 0xFFFFFFFF, 0xFF04211F);

    /// <summary>
    /// Errors, destructive actions, the dead chip
    /// </summary>
    public static readonly LuxColor Error = new LuxColor("error", 0xFFB3402F, 0xFFE0796B);

    /// <summary>
    /// Text on <see cref="Error"/>
    /// </summary>
    public static readonly LuxColor OnError = new LuxColor("on-error", 0xFFFFFFFF, 0xFF2A0B07);

    /// <summary>
    /// Reconnection and warnings
    /// </summary>
    public static readonly LuxColor Warning = new LuxColor("warning", 0xFF8A5A00, 0xFFD9A441);

    /// <summary>
    /// A player that plays, as a status dot
    /// </summary>
    public static readonly LuxColor Good = new LuxColor("good", 0xFF1F7A45, 0xFF5FBF86);

    /// <summary>
    /// The veil behind sheets and dialogs: rgba(16,19,22,.42) in the light theme, rgba(4,5,6,.72) in the dark one
    /// </summary>
    public static readonly LuxColor Scrim = new LuxColor("scrim", 0x6B101316, 0xB8040506);

    /// <summary>
    /// Every colour, in the order of the design system
    /// </summary>
    public static readonly IReadOnlyList<LuxColor> All =
    [
        SurfaceBg, Surface1, Surface2, Rule, Text1, Text2, Text3, Line, Ribbon1, Ribbon2, Ribbon3, OnRibbon,
        Accent, OnAccent, Error, OnError, Warning, Good, Scrim,
    ];

    #endregion
}
