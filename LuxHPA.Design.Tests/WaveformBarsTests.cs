// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Geometry;

namespace LuxHPA.Design.Tests;

/// <summary>
/// The bars of the waveform of a track, cut at the cursor
/// </summary>
public sealed class WaveformBarsTests
{
    #region Public methods

    /// <summary>
    /// After a seek back the envelope is known ahead of the cursor too, and the bars there stay 0: the thread
    /// </summary>
    [Fact]
    public void NoBarAheadOfTheCursor()
    {
        byte[] bars = new byte[4];

        WaveformBars.Raise([10, 20, 30, 40, 50, 60, 70, 80], 0.125, 0.5, bars);

        Assert.Equal([15, 35, 0, 0], bars);
    }

    /// <summary>
    /// Behind the cursor the stretch skipped by a seek forward has no points, and its bars stay 0: the thread
    /// </summary>
    [Fact]
    public void NoBarWhereNothingIsKnown()
    {
        byte[] bars = new byte[4];

        WaveformBars.Raise([10, 20, 0, 0, 0, 0, 70, 80], 0.125, 1, bars);

        Assert.Equal([15, 0, 0, 75], bars);
    }

    /// <summary>
    /// A bar is the mean of the known points in it: a stretch partly skipped by a seek takes the points it has
    /// </summary>
    [Fact]
    public void ABarTakesTheMeanOfItsKnownPoints()
    {
        byte[] bars = new byte[2];

        WaveformBars.Raise([5, 200, 0, 1, 3, 2], 1.0 / 6, 1, bars);

        Assert.Equal([103, 2], bars);
    }

    /// <summary>
    /// The bar the cursor is in takes only the points that started before it, and takes the next ones as the cursor moves on
    /// between two messages
    /// </summary>
    [Fact]
    public void TheBarsFollowTheCursor()
    {
        byte[] points = [10, 20, 30, 40, 50, 60, 70, 80];
        byte[] bars = new byte[2];

        WaveformBars.Raise(points, 0.125, 0.1875, bars);
        Assert.Equal([15, 0], bars);

        WaveformBars.Raise(points, 0.125, 0.525, bars);
        Assert.Equal([25, 50], bars);
    }

    /// <summary>
    /// More bars than points: each bar takes the point it starts in, so the waveform has no holes
    /// </summary>
    [Fact]
    public void BarsShorterThanAStepTakeTheirPoint()
    {
        byte[] bars = new byte[6];

        WaveformBars.Raise([10, 20, 30], 1.0 / 3, 1, bars);

        Assert.Equal([10, 10, 20, 20, 30, 30], bars);
    }

    /// <summary>
    /// The envelope ends before the track: the bars past it have no point
    /// </summary>
    [Fact]
    public void BarsPastTheEnvelopeAreEmpty()
    {
        byte[] bars = new byte[4];

        WaveformBars.Raise([10, 20], 0.25, 1, bars);

        Assert.Equal([10, 20, 0, 0], bars);
    }

    /// <summary>
    /// Raised with both channels, the bars are the louder of the two, as the foot draws them
    /// </summary>
    [Fact]
    public void BothChannelsGiveTheLouder()
    {
        byte[] bars = new byte[3];

        WaveformBars.Raise([10, 90, 30], 1.0 / 3, 1, bars);
        WaveformBars.Raise([50, 20, 0], 1.0 / 3, 1, bars);

        Assert.Equal([50, 90, 30], bars);
    }

    /// <summary>
    /// An envelope without a step has no bars
    /// </summary>
    [Fact]
    public void NoStepNoBars()
    {
        byte[] bars = new byte[3];

        WaveformBars.Raise([10, 20, 30], 0, 2, bars);

        Assert.Equal([0, 0, 0], bars);
    }

    /// <summary>
    /// A bar is not there at 0, at its shortest at the silence and at its tallest at full scale, linear in between
    /// </summary>
    [Fact]
    public void TheHeightIsLinearFromShortestToTallest()
    {
        Assert.Equal(0, WaveformBars.Height(0, 1.5, 20));
        Assert.Equal(1.5, WaveformBars.Height(1, 1.5, 20));
        Assert.Equal(20, WaveformBars.Height(255, 1.5, 20), 9);
        Assert.Equal(10.75, WaveformBars.Height(128, 1.5, 20), 9);
    }

    #endregion
}
