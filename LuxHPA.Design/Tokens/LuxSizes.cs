namespace LuxHPA.Design.Tokens;

/// <summary>
/// The sizes of rows, buttons, fields, icons and touch areas, and the grid of the content, in dp or CSS px
/// </summary>
public static class LuxSizes
{
    #region Constants

    /// <summary>
    /// The smallest touch area, on each side, even where the drawing is smaller
    /// </summary>
    public const double TouchMin = 48;

    /// <summary>
    /// A node: a status dot, the mark of an option, a step of a chain
    /// </summary>
    public const double Node = 9;

    /// <summary>
    /// A node that feeds an action of the action sheet or a step of the signal path
    /// </summary>
    public const double NodeLarge = 11;

    /// <summary>
    /// A media row
    /// </summary>
    public const double RowMedia = 64;

    /// <summary>
    /// The image of a media row
    /// </summary>
    public const double RowMediaImage = 48;

    /// <summary>
    /// A track row inside an album
    /// </summary>
    public const double RowTrack = 50;

    /// <summary>
    /// An action of the action sheet
    /// </summary>
    public const double RowAction = 50;

    /// <summary>
    /// A settings row
    /// </summary>
    public const double RowSetting = 56;

    /// <summary>
    /// A row with a switch
    /// </summary>
    public const double RowSwitch = 44;

    /// <summary>
    /// A key-value row
    /// </summary>
    public const double RowData = 44;

    /// <summary>
    /// A menu item on the phone and the tablet
    /// </summary>
    public const double RowMenu = 48;

    /// <summary>
    /// A menu item on the desktop
    /// </summary>
    public const double RowMenuDesktop = 40;

    /// <summary>
    /// A filter of the chain on the desktop
    /// </summary>
    public const double RowFilterDesktop = 60;

    /// <summary>
    /// A filter of the chain on the phone
    /// </summary>
    public const double RowFilterPhone = 48;

    /// <summary>
    /// The drawing of an icon button; its touch area is <see cref="TouchMin"/>
    /// </summary>
    public const double IconButton = 40;

    /// <summary>
    /// A tag, with its status dot
    /// </summary>
    public const double TagHeight = 20;

    /// <summary>
    /// The primary button
    /// </summary>
    public const double ButtonHeight = 46;

    /// <summary>
    /// The ghost button
    /// </summary>
    public const double ButtonGhostHeight = 34;

    /// <summary>
    /// The small ghost button
    /// </summary>
    public const double ButtonGhostSmallHeight = 26;

    /// <summary>
    /// The line of the value of a field
    /// </summary>
    public const double FieldHeight = 36;

    /// <summary>
    /// The label above a field
    /// </summary>
    public const double FieldLabelHeight = 16;

    /// <summary>
    /// The distance between the label and the value of a field
    /// </summary>
    public const double FieldLabelGap = 4;

    /// <summary>
    /// The search field
    /// </summary>
    public const double SearchFieldHeight = 48;

    /// <summary>
    /// An icon
    /// </summary>
    public const double Icon = 22;

    /// <summary>
    /// An icon in a button or a settings row
    /// </summary>
    public const double IconSmall = 18;

    /// <summary>
    /// An icon in a field
    /// </summary>
    public const double IconField = 16;

    /// <summary>
    /// The horizontal gap of a grid on the phone
    /// </summary>
    public const double GridGapX = 14;

    /// <summary>
    /// The vertical gap of a grid on the phone
    /// </summary>
    public const double GridGapY = 20;

    /// <summary>
    /// The horizontal gap of a grid on the tablet
    /// </summary>
    public const double GridGapXTablet = 16;

    /// <summary>
    /// The vertical gap of a grid on the tablet
    /// </summary>
    public const double GridGapYTablet = 22;

    /// <summary>
    /// The smallest cell of a grid on the phone: the grid has as many columns as fit
    /// </summary>
    public const double GridCellMin = 150;

    /// <summary>
    /// The smallest cell of a grid on the tablet
    /// </summary>
    public const double GridCellMinTablet = 164;

    /// <summary>
    /// The cover of a card of a shelf on the phone
    /// </summary>
    public const double ShelfCover = 124;

    /// <summary>
    /// The cover of a card of a shelf on the tablet
    /// </summary>
    public const double ShelfCoverTablet = 148;

    /// <summary>
    /// The cover of the heading of a detail on the phone
    /// </summary>
    public const double DetailCover = 148;

    /// <summary>
    /// The cover of the heading of a detail on the tablet
    /// </summary>
    public const double DetailCoverTablet = 220;

    #endregion
}
