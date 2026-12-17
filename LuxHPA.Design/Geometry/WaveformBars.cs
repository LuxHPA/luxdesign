namespace LuxHPA.Design.Geometry;

/// <summary>
/// The bars of the waveform of a track as the player draws them. The track is split into bars of the same length; each
/// bar is as loud as the loudest point of the envelope that falls in it behind the cursor. A bar ahead of the cursor, or
/// with no known point behind it, is 0, and the thread shows in its place. A point is the peak of a step of the track,
/// 0 when it is not known, 1 at the silence and 255 at full scale.
/// </summary>
public static class WaveformBars
{
    #region Public methods

    /// <summary>
    /// Raises each bar of <paramref name="bars"/> to the loudest point of <paramref name="points"/> that starts in it
    /// before the cursor at <paramref name="played"/>; a bar that starts at or past the cursor stays as it is. A bar
    /// shorter than a step takes the point it starts in. Raising the same bars with both channels gives the louder of
    /// the two.
    /// </summary>
    /// <param name="points">The envelope of one channel, one point every <paramref name="step"/> from the start of the
    /// track</param>
    /// <param name="step">The length of a point, as a share of the track</param>
    /// <param name="played">Where the cursor is, as a share of the track</param>
    /// <param name="bars">The bars along the whole track</param>
    public static void Raise(ReadOnlySpan<byte> points, double step, double played, Span<byte> bars)
    {
        if (step <= 0)
            return;
        for (int index = 0; index < bars.Length; index++)
        {
            double start = (double)index / bars.Length;
            int last;

            if (start >= played)
                break;
            last = Math.Min(points.Length, (int)Math.Ceiling(Math.Min((double)(index + 1) / bars.Length, played) / step));
            for (int point = (int)(start / step); point < last; point++)
                bars[index] = Math.Max(bars[index], points[point]);
        }
    }

    /// <summary>
    /// The height of a bar: 0 for a bar that is not there, from <paramref name="shortest"/> at the silence up to
    /// <paramref name="tallest"/> at full scale
    /// </summary>
    /// <param name="bar">The bar</param>
    /// <param name="shortest">The height of a bar at the silence</param>
    /// <param name="tallest">The height of a bar at full scale</param>
    /// <returns>The height, in the unit of <paramref name="shortest"/> and <paramref name="tallest"/></returns>
    public static double Height(byte bar, double shortest, double tallest)
    {
        return bar == 0 ? 0 : shortest + (tallest - shortest) * (bar - 1) / (byte.MaxValue - 1);
    }

    #endregion
}
