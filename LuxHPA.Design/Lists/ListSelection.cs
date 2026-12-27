// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Lists;

/// <summary>
/// The rows selected in a list, kept as positions, so that a list of any length is selected without being read
/// </summary>
public sealed class ListSelection
{
    #region Fields

    /// <summary>
    /// The rows selected, in order, with a row between a range and the next at least
    /// </summary>
    private List<RowRange> _ranges = new List<RowRange>();

    /// <summary>
    /// The row an extension starts from
    /// </summary>
    private int _anchor;

    #endregion

    #region Public methods

    /// <summary>
    /// Whether a row is selected
    /// </summary>
    /// <param name="index">The index of the row</param>
    /// <returns>True when it is</returns>
    public bool Contains(int index) => this._ranges.Any(range => range.First <= index && index <= range.Last);

    /// <summary>
    /// Selects one row alone, as a click does
    /// </summary>
    /// <param name="index">The index of the row</param>
    public void Pick(int index) => this.Pick(new RowRange(index, index));

    /// <summary>
    /// Selects these rows alone, the first of them current
    /// </summary>
    /// <param name="rows">The rows</param>
    public void Pick(RowRange rows)
    {
        this._ranges = [rows];
        this._anchor = rows.First;
        this.Current = rows.First;
    }

    /// <summary>
    /// Adds a row to the selection or takes it away, as a click with Ctrl or Cmd does
    /// </summary>
    /// <param name="index">The index of the row</param>
    public void Toggle(int index)
    {
        if (this.Contains(index))
        {
            this.Except([index]);
        }
        else
        {
            List<RowRange> ranges = new List<RowRange>();
            RowRange added = new RowRange(index, index);

            foreach (RowRange range in this._ranges)
            {
                if (range.Last == index - 1)
                    added = added with { First = range.First };
                else if (range.First == index + 1)
                    added = added with { Last = range.Last };
                else
                    ranges.Add(range);
            }
            ranges.Add(added);
            this._ranges = ranges.OrderBy(range => range.First).ToList();
        }
        this._anchor = index;
        this.Current = index;
    }

    /// <summary>
    /// Takes rows away from the selection, as the headings among the rows of an extension
    /// </summary>
    /// <param name="rows">The indexes of the rows</param>
    public void Except(IEnumerable<int> rows)
    {
        foreach (int row in rows)
        {
            int at = this._ranges.FindIndex(range => range.First <= row && row <= range.Last);
            if (at < 0)
                continue;
            RowRange range = this._ranges[at];
            this._ranges.RemoveAt(at);
            if (row < range.Last)
                this._ranges.Insert(at, range with { First = row + 1 });
            if (range.First < row)
                this._ranges.Insert(at, range with { Last = row - 1 });
        }
    }

    /// <summary>
    /// Follows the rows selected when each of them moves by the same distance; one of them is the current one then
    /// </summary>
    /// <param name="distance">How many places they move down, negative for up</param>
    public void Shift(int distance)
    {
        if (!this.Contains(this.Current))
            this.Current = this._ranges[0].First;
        this.Current += distance;
        this._anchor = this.Current;
        this._ranges = this._ranges.Select(range => new RowRange(range.First + distance, range.Last + distance)).ToList();
    }

    /// <summary>
    /// Selects the rows from the last one picked or toggled to a row, as a click with Shift does
    /// </summary>
    /// <param name="index">The index of the row</param>
    public void Extend(int index)
    {
        this._ranges = [new RowRange(Math.Min(this._anchor, index), Math.Max(this._anchor, index))];
        this.Current = index;
    }

    /// <summary>
    /// Selects every row
    /// </summary>
    /// <param name="total">How many rows the list has</param>
    public void SelectAll(int total)
    {
        this._ranges = total > 0 ? [new RowRange(0, total - 1)] : [];
    }

    /// <summary>
    /// Selects nothing; the keyboard goes on from the current row
    /// </summary>
    public void Clear() => this._ranges = [];

    /// <summary>
    /// Starts over on other rows: none is selected or current, and an extension starts from the first
    /// </summary>
    public void Reset()
    {
        this.Clear();
        this._anchor = 0;
        this.Current = -1;
    }

    #endregion

    #region Properties

    /// <summary>
    /// The rows selected, in the order of the list
    /// </summary>
    public IReadOnlyList<RowRange> Ranges => this._ranges;

    /// <summary>
    /// How many rows are selected
    /// </summary>
    public int Count => this._ranges.Sum(range => range.Count);

    /// <summary>
    /// The indexes of the rows selected, in the order of the list
    /// </summary>
    public IEnumerable<int> Rows => this._ranges.SelectMany(range => Enumerable.Range(range.First, range.Count));

    /// <summary>
    /// The row the keyboard moves from, -1 before the first one
    /// </summary>
    public int Current { get; private set; } = -1;

    #endregion
}
