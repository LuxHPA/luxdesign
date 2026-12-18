// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Geometry;

/// <summary>
/// The waveform of a track placed along its length: the bars behind the cursor and the thread where a bar is missing
/// behind it. Ahead of the cursor nothing is placed, and the thread to play stays.
/// </summary>
/// <param name="Bars">The bars behind the cursor, from the left</param>
/// <param name="Threads">The stretches of the thread behind the cursor, from the left</param>
/// <param name="Cursor">Where the cursor is, in drawing units</param>
public sealed record WaveformTrack(IReadOnlyList<WaveformBar> Bars, IReadOnlyList<WaveformThread> Threads, double Cursor)
{
    #region Public methods

    /// <summary>
    /// Places the waveform of <paramref name="channels"/> from <paramref name="from"/> to <paramref name="to"/>: one
    /// bar every <see cref="WaveformGeometry.Pitch"/>, as loud as the loudest channel there (see
    /// <see cref="WaveformBars.Raise"/>), each half as tall as <see cref="WaveformBars.Height"/> tells, at most
    /// <paramref name="room"/> at its place where given and at least <see cref="WaveformGeometry.ShortestHalf"/>. Where
    /// a bar is missing behind the cursor the thread runs in its place, from the end of the bar before it. Placed once
    /// for each channel, every channel keeps its own thread.
    /// </summary>
    /// <param name="channels">The envelopes of the channels, one point every <paramref name="step"/></param>
    /// <param name="step">The length of a point of the envelopes, as a share of the track</param>
    /// <param name="played">How far the track played, from 0 to 1</param>
    /// <param name="from">The left of the first bar, in drawing units</param>
    /// <param name="to">Where the track ends, in drawing units</param>
    /// <param name="tallest">The tallest half, at full scale, in drawing units</param>
    /// <param name="unit">The length of a unit of the design system in drawing units, as the density of the screen</param>
    /// <param name="room">The tallest half at a place, both in drawing units; null for no limit</param>
    /// <returns>The waveform placed</returns>
    public static WaveformTrack Place(IReadOnlyList<byte[]> channels, double step, double played, double from, double to, double tallest,
        double unit = 1, Func<double, double>? room = null)
    {
        double pitch = WaveformGeometry.Pitch * unit;
        double width = WaveformGeometry.BarWidth * unit;
        double shortest = WaveformGeometry.ShortestHalf * unit;
        double cursor = from + (to - from) * Math.Clamp(played, 0, 1);
        byte[] levels = new byte[Math.Max(0, (int)((to - from) / pitch))];
        List<WaveformBar> bars = [];
        List<WaveformThread> threads = [];
        double? missing = from;

        foreach (byte[] channel in channels)
            WaveformBars.Raise(channel, step, played, levels);
        for (int index = 0; index < levels.Length; index++)
        {
            double x = from + index * pitch;

            if (x >= cursor)
                break;
            if (levels[index] == 0)
            {
                missing ??= x - pitch + width;
                continue;
            }
            if (missing is double start && start < x)
                threads.Add(new WaveformThread(start, x));
            missing = null;
            bars.Add(new WaveformBar(x, Math.Max(shortest, Math.Min(WaveformBars.Height(levels[index], shortest, tallest), room?.Invoke(x) ?? tallest))));
        }
        if (missing is double end && end < cursor)
            threads.Add(new WaveformThread(end, cursor));
        return new WaveformTrack(bars, threads, cursor);
    }

    #endregion
}
