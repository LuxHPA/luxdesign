// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Tokens;

namespace LuxHPA.Design.Tests;

/// <summary>
/// Recomputes the contrasts of the colours from the tokens, as WCAG 2.1 defines them, against the AA level of each
/// pair the design system allows: 4.5 for text, 3 for the outlines of controls
/// </summary>
public sealed class ContrastTests
{
    #region Constants

    /// <summary>
    /// AA for text
    /// </summary>
    private const double Text = 4.5;

    /// <summary>
    /// AA for the outlines of controls
    /// </summary>
    private const double Control = 3;

    #endregion

    #region Static fields

    /// <summary>
    /// Every pair the design system allows, with its level: on <see cref="LuxColors.Surface2"/> only
    /// <see cref="LuxColors.Text1"/> and <see cref="LuxColors.Text2"/> are written
    /// </summary>
    public static readonly TheoryData<string, string, double> Pairs = new TheoryData<string, string, double>
    {
        { "text.1", "surface.bg", Text }, { "text.1", "surface.1", Text }, { "text.1", "surface.2", Text },
        { "text.2", "surface.bg", Text }, { "text.2", "surface.1", Text }, { "text.2", "surface.2", Text },
        { "text.3", "surface.bg", Text }, { "text.3", "surface.1", Text },
        { "accent", "surface.bg", Text }, { "accent", "surface.1", Text },
        { "error", "surface.bg", Text }, { "error", "surface.1", Text },
        { "warning", "surface.bg", Text }, { "warning", "surface.1", Text },
        { "good", "surface.bg", Text }, { "good", "surface.1", Text },
        { "on-accent", "accent", Text },
        { "on-error", "error", Text },
        { "on-ribbon", "ribbon.1", Text }, { "on-ribbon", "ribbon.2", Text }, { "on-ribbon", "ribbon.3", Text },
        { "line", "surface.bg", Control }, { "line", "surface.1", Control },
    };

    #endregion

    #region Public methods

    /// <summary>
    /// A pair reaches its level in the light and in the dark theme
    /// </summary>
    /// <param name="foreground">The name of the colour of the text or of the outline</param>
    /// <param name="background">The name of the colour under it</param>
    /// <param name="minimum">The level the pair reaches</param>
    [Theory]
    [MemberData(nameof(Pairs))]
    public void ReachesAa(string foreground, string background, double minimum)
    {
        LuxColor front = LuxColors.All.Single(color => color.Name == foreground);
        LuxColor back = LuxColors.All.Single(color => color.Name == background);

        Assert.InRange(Contrast(front.Light, back.Light), minimum, double.MaxValue);
        Assert.InRange(Contrast(front.Dark, back.Dark), minimum, double.MaxValue);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// The contrast ratio of two opaque colours
    /// </summary>
    /// <param name="first">One colour, as 0xAARRGGBB</param>
    /// <param name="second">The other colour, as 0xAARRGGBB</param>
    /// <returns>The ratio of the lighter luminance to the darker one, both plus 0.05</returns>
    private static double Contrast(uint first, uint second)
    {
        double lighter = Math.Max(Luminance(first), Luminance(second));
        double darker = Math.Min(Luminance(first), Luminance(second));
        return (lighter + 0.05) / (darker + 0.05);
    }

    /// <summary>
    /// The relative luminance of an opaque colour
    /// </summary>
    /// <param name="argb">The colour, as 0xAARRGGBB</param>
    /// <returns>The luminance, from 0 for black to 1 for white</returns>
    private static double Luminance(uint argb)
    {
        Assert.Equal(0xFFu, argb >> 24);
        double Channel(int shift)
        {
            double value = ((argb >> shift) & 0xFF) / 255.0;
            return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }
        return 0.2126 * Channel(16) + 0.7152 * Channel(8) + 0.0722 * Channel(0);
    }

    #endregion
}
