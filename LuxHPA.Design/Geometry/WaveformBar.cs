// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Geometry;

/// <summary>
/// A bar of the waveform behind the cursor, <see cref="WaveformGeometry.BarWidth"/> wide with round ends
/// </summary>
/// <param name="X">Its left side, in drawing units</param>
/// <param name="Half">The height of each half, away from the axis, in drawing units</param>
public readonly record struct WaveformBar(double X, double Half);
