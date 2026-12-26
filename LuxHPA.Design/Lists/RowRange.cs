// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Lists;

/// <summary>
/// Rows of a list one after the other
/// </summary>
/// <param name="First">The index of the first row</param>
/// <param name="Last">The index of the last row</param>
public readonly record struct RowRange(int First, int Last)
{
    #region Properties

    /// <summary>
    /// How many rows they are
    /// </summary>
    public int Count => this.Last - this.First + 1;

    #endregion
}
