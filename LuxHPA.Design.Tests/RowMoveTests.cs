// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Lists;

namespace LuxHPA.Design.Tests;

/// <summary>
/// The moves of the rows dropped in a list, which the server runs one by one
/// </summary>
public sealed class RowMoveTests
{
    #region Public methods

    /// <summary>
    /// One row takes the index it has in the list without it
    /// </summary>
    /// <param name="row">The row dropped</param>
    /// <param name="gap">Where it is dropped</param>
    /// <param name="to">The index it moves to</param>
    [Theory]
    [InlineData(10, 6, 6)]
    [InlineData(2, 6, 5)]
    [InlineData(0, 12, 11)]
    public void ARowTakesItsNewIndex(int row, int gap, int to)
    {
        Assert.Equal([new RowMove(row, to)], RowMove.Drop([row], gap));
    }

    /// <summary>
    /// A row dropped at its own sides stays
    /// </summary>
    /// <param name="gap">Where it is dropped</param>
    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    public void ARowDroppedWhereItIsStays(int gap)
    {
        Assert.Empty(RowMove.Drop([4], gap));
    }

    /// <summary>
    /// Any rows dropped anywhere end together, in their order, where they land, and the others keep theirs
    /// </summary>
    [Fact]
    public void TheMovesOneByOneBringTheRowsTogether()
    {
        const int total = 6;

        for (int chosen = 1; chosen < 1 << total; chosen++)
        {
            List<int> rows = Enumerable.Range(0, total).Where(row => (chosen >> row & 1) == 1).ToList();
            for (int gap = 0; gap <= total; gap++)
            {
                List<int> others = Enumerable.Range(0, total).Except(rows).ToList();
                List<int> expected = [.. others.Where(row => row < gap), .. rows, .. others.Where(row => row >= gap)];
                List<int> list = Enumerable.Range(0, total).ToList();
                RowRange landed = RowMove.Landed(rows, gap);

                foreach (RowMove move in RowMove.Drop(rows, gap))
                {
                    int row = list[move.From];
                    list.RemoveAt(move.From);
                    list.Insert(move.To, row);
                }

                Assert.Equal(expected, list);
                Assert.Equal(rows, list.GetRange(landed.First, landed.Count));
            }
        }
    }

    #endregion
}
