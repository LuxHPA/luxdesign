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
    /// A window of the app at least this wide is a tablet
    /// </summary>
    public const double TabletMinWidth = 600;

    /// <summary>
    /// A tablet window at least this wide is a landscape tablet
    /// </summary>
    public const double TabletLandscapeMinWidth = 840;

    /// <summary>
    /// A page of LuxDSP up to this width takes the frame of the phone
    /// </summary>
    public const double WebPhoneMaxWidth = 640;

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

    /// <summary>
    /// The class of a page of LuxDSP
    /// </summary>
    /// <param name="width">The width of the page</param>
    /// <returns><see cref="WindowClass.PhonePortrait"/> up to <see cref="WebPhoneMaxWidth"/>, otherwise <see cref="WindowClass.Desktop"/></returns>
    public static WindowClass ForWeb(double width) => width <= WebPhoneMaxWidth ? WindowClass.PhonePortrait : WindowClass.Desktop;

    #endregion
}
