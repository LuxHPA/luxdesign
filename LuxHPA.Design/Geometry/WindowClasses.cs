// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Geometry;

/// <summary>
/// The window class of the app and of LuxDSP from the size of the window, in dp or CSS px
/// </summary>
public static class WindowClasses
{
    #region Constants

    /// <summary>
    /// A window of the app, or a page of LuxDSP, lower than this is a landscape phone
    /// </summary>
    public const double PhoneLandscapeMaxHeight = 480;

    /// <summary>
    /// A window of the app at least this wide is a tablet; a page of LuxDSP narrower than this is a phone
    /// </summary>
    public const double TabletMinWidth = 600;

    /// <summary>
    /// A tablet window at least this wide is a landscape tablet
    /// </summary>
    public const double TabletLandscapeMinWidth = 840;

    /// <summary>
    /// A page narrower than this shows the destinations of the desktop as icons alone, and one pane at a time
    /// </summary>
    public const double NavLabelsMinWidth = 960;

    #endregion

    #region Public methods

    /// <summary>
    /// The class of a window of the app
    /// </summary>
    /// <param name="width">The width of the window</param>
    /// <param name="height">The height of the window</param>
    /// <returns>The class of the window</returns>
    public static WindowClass ForApp(double width, double height) =>
        height < PhoneLandscapeMaxHeight ? WindowClass.PhoneLandscape
        : width < TabletMinWidth ? WindowClass.PhonePortrait
        : width < TabletLandscapeMinWidth ? WindowClass.TabletPortrait
        : WindowClass.TabletLandscape;

    #endregion
}
