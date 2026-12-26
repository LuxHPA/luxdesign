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

                Run(RowMove.Drop(rows, gap), list);

                Assert.Equal(expected, list);
                Assert.Equal(rows, list.GetRange(landed.First, landed.Count));
            }
        }
    }

    /// <summary>
    /// Any rows moved by one place keep their distances, and stay when one of them is at that end of the list
    /// </summary>
    /// <param name="distance">1 for down, -1 for up</param>
    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void TheMovesOneByOneBringEachRowToTheNextPlace(int distance)
    {
        const int total = 6;

        for (int chosen = 1; chosen < 1 << total; chosen++)
        {
            List<int> rows = Enumerable.Range(0, total).Where(row => (chosen >> row & 1) == 1).ToList();
            bool stay = rows.Contains(distance > 0 ? total - 1 : 0);
            List<int> list = Enumerable.Range(0, total).ToList();

            Run(RowMove.Shift(rows, distance, total), list);

            Assert.Equal(rows, rows.Select(row => list[stay ? row : row + distance]));
            Assert.Equal(Enumerable.Range(0, total).Except(rows), list.Except(rows));
        }
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Runs moves on a list one by one, as the server does
    /// </summary>
    /// <param name="moves">The moves</param>
    /// <param name="list">The list</param>
    private static void Run(IReadOnlyList<RowMove> moves, List<int> list)
    {
        foreach (RowMove move in moves)
        {
            int row = list[move.From];
            list.RemoveAt(move.From);
            list.Insert(move.To, row);
        }
    }

    #endregion
}
