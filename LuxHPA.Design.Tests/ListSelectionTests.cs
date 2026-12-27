// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Lists;

namespace LuxHPA.Design.Tests;

/// <summary>
/// The rows selected with the mouse and the keyboard: a wrong one plays or removes the wrong track
/// </summary>
public sealed class ListSelectionTests
{
    #region Public methods

    /// <summary>
    /// A row picked is selected alone
    /// </summary>
    [Fact]
    public void APickSelectsOneRowAlone()
    {
        ListSelection selection = new ListSelection();

        selection.Pick(3);
        selection.Pick(7);

        Assert.Equal([7], selection.Rows);
        Assert.Equal(7, selection.Current);
    }

    /// <summary>
    /// An extension goes from the row picked, whichever way it turns
    /// </summary>
    [Fact]
    public void AnExtensionTurnsAroundTheRowPicked()
    {
        ListSelection selection = new ListSelection();

        selection.Pick(5);
        selection.Extend(8);
        selection.Extend(3);

        Assert.Equal([new RowRange(3, 5)], selection.Ranges);
        Assert.Equal(3, selection.Current);
    }

    /// <summary>
    /// An extension starts from the row toggled last
    /// </summary>
    [Fact]
    public void AnExtensionStartsFromTheRowToggled()
    {
        ListSelection selection = new ListSelection();

        selection.Pick(1);
        selection.Toggle(6);
        selection.Extend(8);

        Assert.Equal([6, 7, 8], selection.Rows);
    }

    /// <summary>
    /// Toggling rows gives the same rows as toggling them in a set, ranges apart by a row at least and in order
    /// </summary>
    [Fact]
    public void TogglesKeepTheRowsAndTheirOrder()
    {
        ListSelection selection = new ListSelection();
        SortedSet<int> expected = new SortedSet<int>();
        Random random = new Random(1);

        for (int step = 0; step < 2000; step++)
        {
            int row = random.Next(20);
            if (!expected.Remove(row))
                expected.Add(row);
            selection.Toggle(row);

            Assert.Equal(expected, selection.Rows);
            Assert.Equal(expected.Count, selection.Count);
            Assert.All(selection.Ranges.Zip(selection.Ranges.Skip(1)), pair => Assert.True(pair.First.Last + 1 < pair.Second.First));
        }
    }

    /// <summary>
    /// Every row is selected, also those never read, and one of them can be taken away
    /// </summary>
    [Fact]
    public void AllTheRowsAreSelectedWithoutBeingRead()
    {
        ListSelection selection = new ListSelection();

        selection.SelectAll(20000);
        selection.Toggle(12345);

        Assert.Equal([new RowRange(0, 12344), new RowRange(12346, 19999)], selection.Ranges);
        Assert.Equal(19999, selection.Count);
        Assert.False(selection.Contains(12345));
    }

    /// <summary>
    /// An empty list has nothing to select
    /// </summary>
    [Fact]
    public void AnEmptyListSelectsNothing()
    {
        ListSelection selection = new ListSelection();

        selection.SelectAll(0);

        Assert.Equal(0, selection.Count);
    }

    /// <summary>
    /// Cleared, the selection is empty and the keyboard goes on from where it was
    /// </summary>
    [Fact]
    public void ClearingKeepsTheCurrentRow()
    {
        ListSelection selection = new ListSelection();

        selection.Pick(4);
        selection.Clear();

        Assert.Equal(0, selection.Count);
        Assert.Equal(4, selection.Current);
    }

    /// <summary>
    /// On other rows nothing of the ones before is left: no row is current, and an extension starts from the first
    /// </summary>
    [Fact]
    public void OtherRowsStartWithoutACurrentOne()
    {
        ListSelection selection = new ListSelection();

        selection.Pick(4);
        selection.Reset();

        Assert.Equal(0, selection.Count);
        Assert.Equal(-1, selection.Current);

        selection.Extend(2);
        Assert.Equal([0, 1, 2], selection.Rows);
    }

    /// <summary>
    /// The headings among the rows of an extension or of the whole list are left out, wherever they stand
    /// </summary>
    [Fact]
    public void TheHeadingsAreLeftOut()
    {
        ListSelection selection = new ListSelection();

        selection.SelectAll(8);
        selection.Except([0, 3, 4, 7]);

        Assert.Equal([new RowRange(1, 2), new RowRange(5, 6)], selection.Ranges);
        Assert.Equal(4, selection.Count);
    }

    /// <summary>
    /// The selection and the row of the keyboard stay on the rows that move, also when that row was just left out
    /// </summary>
    [Fact]
    public void TheSelectionFollowsTheRowsThatMove()
    {
        ListSelection selection = new ListSelection();

        selection.Pick(2);
        selection.Toggle(5);
        selection.Shift(1);
        Assert.Equal([3, 6], selection.Rows);
        Assert.Equal(6, selection.Current);

        selection.Toggle(6);
        selection.Shift(-1);
        Assert.Equal([2], selection.Rows);
        Assert.Equal(2, selection.Current);

        selection.Extend(4);
        Assert.Equal([2, 3, 4], selection.Rows);
    }

    #endregion
}
