namespace LuxHPA.Design.Tokens;

/// <summary>
/// The levels of the surfaces and their shadows, and the glow of the light. In the dark theme the shadow does not
/// read: the levels are told apart by the step of surface, the <see cref="LuxColors.Rule"/> ring and the scrim.
/// Stacking order, from the bottom: page, stem and foot, snackbar, scrim, sheet or dialog or menu, keyboard
/// </summary>
public static class LuxElevation
{
    #region Constants

    /// <summary>
    /// The page, on <see cref="LuxColors.SurfaceBg"/>
    /// </summary>
    public const int PageLevel = 0;

    /// <summary>
    /// A card, on <see cref="LuxColors.Surface1"/>
    /// </summary>
    public const int CardLevel = 1;

    /// <summary>
    /// A dropdown menu and the snackbar
    /// </summary>
    public const int MenuLevel = 2;

    /// <summary>
    /// A sheet and a dialog
    /// </summary>
    public const int SheetLevel = 3;

    #endregion

    #region Static fields

    /// <summary>
    /// The shadow of a dropdown menu, on <see cref="LuxColors.Surface1"/> with the <see cref="LuxColors.Rule"/> ring
    /// </summary>
    public static readonly LuxShadows Menu = new LuxShadows([new LuxShadow(0, 16, 40, 0x66000000)], [new LuxShadow(0, 16, 40, 0x66000000)]);

    /// <summary>
    /// The shadow of the snackbar, on the gradient from <see cref="LuxColors.Ribbon1"/> to <see cref="LuxColors.Ribbon2"/>
    /// </summary>
    public static readonly LuxShadows Snackbar = new LuxShadows([new LuxShadow(0, 8, 24, 0x59000000)], [new LuxShadow(0, 8, 24, 0x59000000)]);

    /// <summary>
    /// The shadow of a sheet, on <see cref="LuxColors.Surface1"/> with the <see cref="LuxColors.Rule"/> ring
    /// </summary>
    public static readonly LuxShadows Sheet = new LuxShadows([new LuxShadow(0, -12, 40, 0x2E101316)], [new LuxShadow(0, -12, 40, 0x80000000)]);

    /// <summary>
    /// The shadow of a dialog, on <see cref="LuxColors.Surface1"/> with the <see cref="LuxColors.Rule"/> ring
    /// </summary>
    public static readonly LuxShadows Dialog = new LuxShadows([new LuxShadow(0, 24, 60, 0x73000000)], [new LuxShadow(0, 24, 60, 0x73000000)]);

    /// <summary>
    /// The glow of the light, around a shape that is on: rgba(15,117,114,.4) at 4 in the light theme;
    /// rgba(97,164,161,.75) at 5 and rgba(97,164,161,.35) at 14 in the dark one
    /// </summary>
    public static readonly LuxShadows Glow = new LuxShadows([new LuxShadow(0, 0, 4, 0x660F7572)], [new LuxShadow(0, 0, 5, 0xBF61A4A1), new LuxShadow(0, 0, 14, 0x5961A4A1)]);

    #endregion
}
