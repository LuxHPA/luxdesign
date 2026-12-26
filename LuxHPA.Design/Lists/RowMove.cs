// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Lists;

/// <summary>
/// A row that moves in a list
/// </summary>
/// <param name="From">The index of the row</param>
/// <param name="To">The index the row has once moved</param>
public readonly record struct RowMove(int From, int To)
{
    #region Public methods

    /// <summary>
    /// The moves that bring rows together where they are dropped, in their order: each counts on the ones before it
    /// </summary>
    /// <param name="rows">The indexes of the rows dropped, in the order of the list</param>
    /// <param name="gap">The index of the row they are dropped before, or the number of rows after the last one</param>
    /// <returns>The moves; none for rows dropped where they are</returns>
    public static IReadOnlyList<RowMove> Drop(IReadOnlyCollection<int> rows, int gap)
    {
        // The rows above the gap go down starting from the nearest to it, those below go up the same way: a move leaves the
        // ones still to move where they are
        IEnumerable<RowMove> down = rows.Where(row => row < gap).Reverse().Select((row, moved) => new RowMove(row, gap - 1 - moved));
        IEnumerable<RowMove> up = rows.Where(row => row >= gap).Select((row, moved) => new RowMove(row, gap + moved));

        return down.Concat(up).Where(move => move.From != move.To).ToList();
    }

    /// <summary>
    /// Where rows dropped are once moved
    /// </summary>
    /// <param name="rows">The indexes of the rows dropped, in the order of the list</param>
    /// <param name="gap">The gap, as in <see cref="Drop"/></param>
    /// <returns>The rows</returns>
    public static RowRange Landed(IReadOnlyCollection<int> rows, int gap)
    {
        int first = gap - rows.Count(row => row < gap);

        return new RowRange(first, first + rows.Count - 1);
    }

    #endregion
}
