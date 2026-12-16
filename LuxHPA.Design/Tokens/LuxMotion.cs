namespace LuxHPA.Design.Tokens;

/// <summary>
/// The motion of the design system: everything moves from left to right, the way of the signal. With reduced
/// motion every transition becomes <see cref="ReducedFade"/>, the loading thread a still stroke that pulses and
/// the waveform of the foot advances without animation
/// </summary>
public static class LuxMotion
{
    #region Constants

    /// <summary>
    /// The distance from the right a page enters from, while it fades in; stem and foot stay still
    /// </summary>
    public const double PageOffset = 16;

    /// <summary>
    /// The distance from the bottom a sheet enters from, while it fades in
    /// </summary>
    public const double SheetOffset = 24;

    /// <summary>
    /// The distance from the bottom the snackbar enters from
    /// </summary>
    public const double SnackbarOffset = 12;

    /// <summary>
    /// The scale a dialog and a menu grow from to 1, while they fade in
    /// </summary>
    public const double PopupScale = 0.96;

    /// <summary>
    /// The opacity the still stroke of the loading thread pulses down to from 1, with reduced motion
    /// </summary>
    public const double LoadingPulseOpacity = 0.4;

    #endregion

    #region Static fields

    /// <summary>
    /// No easing
    /// </summary>
    public static readonly LuxCurve Linear = new LuxCurve(0, 0, 1, 1);

    /// <summary>
    /// The easing of what enters or lights up: cubic-bezier(.2,.7,.2,1)
    /// </summary>
    public static readonly LuxCurve Decelerate = new LuxCurve(0.2, 0.7, 0.2, 1);

    /// <summary>
    /// The easing of what leaves or goes off: cubic-bezier(.4,0,1,1)
    /// </summary>
    public static readonly LuxCurve Accelerate = new LuxCurve(0.4, 0, 1, 1);

    /// <summary>
    /// The pressed state
    /// </summary>
    public static readonly LuxTransition Press = new LuxTransition("motion.press", TimeSpan.FromMilliseconds(90), Linear);

    /// <summary>
    /// A change of option in a yard, tabs, a switch
    /// </summary>
    public static readonly LuxTransition Yard = new LuxTransition("motion.yard", TimeSpan.FromMilliseconds(180), Decelerate);

    /// <summary>
    /// The light going off; a menu, a dialog or the snackbar leaving
    /// </summary>
    public static readonly LuxTransition Off = new LuxTransition("motion.off", TimeSpan.FromMilliseconds(200), Accelerate);

    /// <summary>
    /// The ribbon going around a filter that is bypassed
    /// </summary>
    public static readonly LuxTransition Bypass = new LuxTransition("motion.bypass", TimeSpan.FromMilliseconds(240), Decelerate);

    /// <summary>
    /// The light going on, with the glow 80 ms later; a sheet or a dialog entering
    /// </summary>
    public static readonly LuxTransition Ignite = new LuxTransition("motion.ignite", TimeSpan.FromMilliseconds(320), Decelerate, TimeSpan.FromMilliseconds(80));

    /// <summary>
    /// The player opening: the foot opens into the wings
    /// </summary>
    public static readonly LuxTransition Confluence = new LuxTransition("motion.confluence", TimeSpan.FromMilliseconds(360), Decelerate);

    /// <summary>
    /// One cycle of the loading thread, repeated: the stroke of light runs from left to right
    /// </summary>
    public static readonly LuxTransition Loading = new LuxTransition("motion.loading", TimeSpan.FromMilliseconds(1400), Linear);

    /// <summary>
    /// The navigation between pages: the content enters from <see cref="PageOffset"/> on the right
    /// </summary>
    public static readonly LuxTransition Page = new LuxTransition("motion.page", TimeSpan.FromMilliseconds(200), Decelerate);

    /// <summary>
    /// Every transition with reduced motion
    /// </summary>
    public static readonly LuxTransition ReducedFade = new LuxTransition("motion.reduced", TimeSpan.FromMilliseconds(120), Linear);

    #endregion
}
