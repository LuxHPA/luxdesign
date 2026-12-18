// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Geometry;

namespace LuxHPA.Design.Tests;

/// <summary>
/// The waveform placed along the track: bars behind the cursor, the thread where a bar is missing
/// </summary>
public sealed class WaveformTrackTests
{
    #region Public methods

    /// <summary>
    /// The bars stop at the cursor, even where the envelope is known ahead of it
    /// </summary>
    [Fact]
    public void TheBarsStopAtTheCursor()
    {
        WaveformTrack track = WaveformTrack.Place([[255, 255, 255, 255]], 0.25, 0.5, 0, 16, 20);

        Assert.Equal([0, 4], track.Bars.Select(bar => bar.X));
        Assert.Empty(track.Threads);
        Assert.Equal(8, track.Cursor);
    }

    /// <summary>
    /// Where a bar is missing the thread runs from the end of the bar before it to the next bar
    /// </summary>
    [Fact]
    public void TheThreadFillsAMissingStretch()
    {
        WaveformTrack track = WaveformTrack.Place([[100, 0, 0, 100]], 0.25, 1, 0, 16, 20);

        Assert.Equal([0, 12], track.Bars.Select(bar => bar.X));
        Assert.Equal([new WaveformThread(2, 12)], track.Threads);
    }

    /// <summary>
    /// The thread runs from the start up to the first bar, and after the last bar up to the cursor
    /// </summary>
    [Fact]
    public void TheThreadReachesTheStartAndTheCursor()
    {
        Assert.Equal([new WaveformThread(0, 4)], WaveformTrack.Place([[0, 100, 100, 100]], 0.25, 1, 0, 16, 20).Threads);
        Assert.Equal([new WaveformThread(2, 14.4)], WaveformTrack.Place([[100, 0, 0, 0]], 0.25, 0.9, 0, 16, 20).Threads);
    }

    /// <summary>
    /// A half is at most the room at its place, and never shorter than the shortest half
    /// </summary>
    [Fact]
    public void TheHalfKeepsToTheRoomAndTheShortest()
    {
        WaveformTrack track = WaveformTrack.Place([[255, 1]], 0.5, 1, 0, 8, 20, room: x => x < 4 ? 10 : 0);

        Assert.Equal([10, WaveformGeometry.ShortestHalf], track.Bars.Select(bar => bar.Half));
    }

    /// <summary>
    /// Placed one at a time, each channel shows the thread where its own bar is missing; placed together, the louder
    /// one stands
    /// </summary>
    [Fact]
    public void EachChannelKeepsItsOwnThread()
    {
        byte[] left = [100, 0];
        byte[] right = [0, 100];

        Assert.Equal([new WaveformThread(2, 8)], WaveformTrack.Place([left], 0.5, 1, 0, 8, 20).Threads);
        Assert.Equal([new WaveformThread(0, 4)], WaveformTrack.Place([right], 0.5, 1, 0, 8, 20).Threads);
        Assert.Empty(WaveformTrack.Place([left, right], 0.5, 1, 0, 8, 20).Threads);
    }

    /// <summary>
    /// The measures of the bars scale with the unit of the drawing
    /// </summary>
    [Fact]
    public void TheMeasuresScaleWithTheUnit()
    {
        WaveformTrack track = WaveformTrack.Place([[1, 1, 1, 1]], 0.25, 1, 0, 32, 20, unit: 2);

        Assert.Equal([0, 8, 16, 24], track.Bars.Select(bar => bar.X));
        Assert.All(track.Bars, bar => Assert.Equal(WaveformGeometry.ShortestHalf * 2, bar.Half));
    }

    #endregion
}
