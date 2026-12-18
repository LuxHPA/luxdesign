// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Geometry;

/// <summary>
/// A stretch of the thread of what played on the axis, where no bar stands behind the cursor
/// </summary>
/// <param name="From">Where it starts, in drawing units</param>
/// <param name="To">Where it ends, in drawing units</param>
public readonly record struct WaveformThread(double From, double To);
