// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Geometry;

/// <summary>
/// The bars of the waveform of a track, in the foot and in the wings: one bar every <see cref="Pitch"/> along the track,
/// <see cref="BarWidth"/> wide with round ends. Each half of a bar rises from the axis at least
/// <see cref="ShortestHalf"/>, up to the height of the energy of the stretch it covers, the tallest at a point of 255
/// </summary>
public static class WaveformGeometry
{
    #region Constants

    /// <summary>
    /// The distance between two bars
    /// </summary>
    public const double Pitch = 4;

    /// <summary>
    /// The width of a bar
    /// </summary>
    public const double BarWidth = 2;

    /// <summary>
    /// The shortest half of a bar
    /// </summary>
    public const double ShortestHalf = 1.5;

    /// <summary>
    /// The tallest half of a bar in the foot of the desktop
    /// </summary>
    public const double TallestHalfDesktop = 12;

    #endregion
}
