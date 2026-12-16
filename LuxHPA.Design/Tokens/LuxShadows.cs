namespace LuxHPA.Design.Tokens;

/// <summary>
/// A shadow or a glow of the design system, made of layers, in the light and in the dark theme
/// </summary>
/// <param name="Light">The layers in the light theme</param>
/// <param name="Dark">The layers in the dark theme</param>
public sealed record LuxShadows(IReadOnlyList<LuxShadow> Light, IReadOnlyList<LuxShadow> Dark);
