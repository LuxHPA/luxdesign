// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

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

    /// <summary>
    /// The width of the navigation with its labels beside the stem
    /// </summary>
    public const double NavWidth = 246;

    /// <summary>
    /// The title of a group of destinations
    /// </summary>
    public const double RowNavGroup = 36;

    /// <summary>
    /// A row of the list a destination opens
    /// </summary>
    public const double RowNavNested = 26;

    /// <summary>
    /// How far the names of that list start from the stem
    /// </summary>
    public const double NavNestedIndent = 26;

    /// <summary>
    /// The fade over an end of that list, while it goes on past it
    /// </summary>
    public const double NavFade = 28;

    /// <summary>
    /// The distance between the commands of the wide navigation and the bottom of the window, above the bend of the stem
    /// </summary>
    public const double NavCommandsBottom = 110;

    /// <summary>
    /// A media row on the desktop
    /// </summary>
    public const double RowMediaDesktop = 52;

    /// <summary>
    /// The image of a media row on the desktop
    /// </summary>
    public const double RowMediaImageDesktop = 36;

    /// <summary>
    /// The distance between a cover of a grid and its title
    /// </summary>
    public const double CellTitleGap = 9;

    /// <summary>
    /// The smallest cover of a shelf on the desktop: the shelf shows as many as fit
    /// </summary>
    public const double ShelfCoverMinDesktop = 140;

    /// <summary>
    /// A card of a shelf with the name beside its image, on the desktop
    /// </summary>
    public const double CardMediaDesktop = 72;

    /// <summary>
    /// The image of that card
    /// </summary>
    public const double CardMediaImageDesktop = 64;

    /// <summary>
    /// The narrowest that card is: the shelf shows as many as fit
    /// </summary>
    public const double ShelfCardMinDesktop = 240;

    /// <summary>
    /// The cover of the heading of a detail on the desktop
    /// </summary>
    public const double DetailCoverDesktop = 176;

    /// <summary>
    /// The list beside a detail on the desktop
    /// </summary>
    public const double ListPane = 348;

    /// <summary>
    /// The gap between a list and its detail, the rule in its middle
    /// </summary>
    public const double PaneGap = 56;

    /// <summary>
    /// The room between the content and the panel beside it
    /// </summary>
    public const double PanelGap = 80;

    /// <summary>
    /// The fade at the bottom of what scrolls above the foot
    /// </summary>
    public const double ScrollFade = 40;

    /// <summary>
    /// The fade over an end of a text on one line, while it goes on past it
    /// </summary>
    public const double TextFade = 24;

    /// <summary>
    /// The search field in the header of a page
    /// </summary>
    public const double SearchFieldWidth = 300;

    /// <summary>
    /// The field that filters a list
    /// </summary>
    public const double FilterFieldWidth = 240;

    /// <summary>
    /// The room a list leaves to the letter index at its right
    /// </summary>
    public const double LetterColumn = 32;

    /// <summary>
    /// The largest distance between two letters of the index
    /// </summary>
    public const double LetterPitch = 21.5;

    /// <summary>
    /// The cover of the foot on the desktop
    /// </summary>
    public const double FootCover = 52;

    /// <summary>
    /// Where that cover starts, from the left edge, on the thread that leaves the stem
    /// </summary>
    public const double FootCoverLeft = 182;

    /// <summary>
    /// The thumb of a slider
    /// </summary>
    public const double SliderThumb = 16;

    /// <summary>
    /// The volume in the foot
    /// </summary>
    public const double VolumeWidth = 180;

    /// <summary>
    /// The volume opened by its icon, where the foot has no room for it
    /// </summary>
    public const double VolumePopupWidth = 360;

    /// <summary>
    /// The circle that selects a cover
    /// </summary>
    public const double CoverPick = 24;

    /// <summary>
    /// A row of a table
    /// </summary>
    public const double RowTable = 36;

    /// <summary>
    /// The narrowest a column of text of a table is before another one goes
    /// </summary>
    public const double TableColumnMin = 150;

    /// <summary>
    /// The first column of a table, with the mark of the row that plays
    /// </summary>
    public const double TableMark = 28;

    /// <summary>
    /// The first column of a table whose rows are moved, with their handle
    /// </summary>
    public const double TableGrip = 34;

    /// <summary>
    /// The first column of a table whose rows are numbered
    /// </summary>
    public const double TableNumber = 44;

    /// <summary>
    /// A column of values, as the times
    /// </summary>
    public const double TableValue = 84;

    /// <summary>
    /// The last column of a table, with the ⋮
    /// </summary>
    public const double TableMore = 38;

    /// <summary>
    /// The part of a row of a catalog its title takes, with the gap after it
    /// </summary>
    public const double BrowseTitleRatio = .44;

    /// <summary>
    /// The handle that moves a row
    /// </summary>
    public const double RowGrip = 28;

    #endregion
}
