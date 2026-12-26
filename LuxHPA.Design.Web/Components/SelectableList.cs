// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Lists;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.JSInterop;
using System.Globalization;

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// A list of any length, of which only the part in view is read and drawn, whose rows are selected with the mouse and the
/// keyboard, played, removed and dragged to another place. The list has the focus, and one of its rows is the current one, so
/// that the keyboard goes on when the row leaves the view and is no longer drawn. It scrolls in the ScrollArea around it
/// </summary>
/// <typeparam name="TItem">The items</typeparam>
public abstract class SelectableList<TItem> : DraggedList<TItem>
{
    #region Fields

    /// <summary>
    /// What the ids of the rows start with
    /// </summary>
    private readonly string _id = LuxId.New();

    /// <summary>
    /// The item last scrolled to, which stands for its line while the line is the first in view
    /// </summary>
    private int _target;

    /// <summary>
    /// Whether each row read is a heading, in a list with headings; other rows take their places when the list changes
    /// </summary>
    private readonly Dictionary<int, bool> _headings = new Dictionary<int, bool>();

    #endregion

    #region Public methods

    /// <summary>
    /// Scrolls to an item, as the first of a letter
    /// </summary>
    /// <param name="index">The index of the item in the list</param>
    /// <returns>A task that completes when the list has scrolled</returns>
    public async Task ScrollToAsync(int index)
    {
        this._target = index;
        await this.Script.ScrollToRowAsync(this.Element, index / this.PerLine);
        await this.FirstChanged.InvokeAsync(index);
    }

    /// <summary>
    /// Reads the list again from its top, as after its filter or its order changed: the rows are others, and none is selected
    /// </summary>
    /// <returns>A task that completes when the rows in view are read</returns>
    public async Task ResetAsync()
    {
        this.Selection?.Clear();
        await this.ScrollToAsync(0);
        this._headings.Clear();
        await this.RefreshAsync();
        await this.SelectionChanged.InvokeAsync();
    }

    /// <summary>
    /// Reads the rows in view again, where they are
    /// </summary>
    /// <returns>A task that completes when they are drawn</returns>
    public abstract Task RefreshAsync();

    /// <summary>
    /// Takes the first line in view from the browser
    /// </summary>
    /// <param name="line">The index of the line</param>
    /// <returns>A task that completes when the page follows it</returns>
    [JSInvokable]
    public Task OnFirstRowAsync(int line)
    {
        this.First = line * this.PerLine;
        return this.FirstChanged.InvokeAsync(this._target / this.PerLine == line ? this._target : this.First);
    }

    /// <summary>
    /// Takes a click on a row from the browser
    /// </summary>
    /// <param name="index">The index of the row</param>
    /// <param name="extend">Shift is down</param>
    /// <param name="toggle">Ctrl, or Cmd on a Mac, is down</param>
    /// <returns>A task that completes when the page follows the selection</returns>
    [JSInvokable]
    public async Task OnPickAsync(int index, bool extend, bool toggle)
    {
        if (extend)
        {
            this.Selection!.Extend(index);
            await this.LeaveHeadingsAsync();
        }
        else if (toggle)
        {
            this.Selection!.Toggle(index);
        }
        else
        {
            this.Selection!.Pick(index);
        }
        await this.SelectionChanged.InvokeAsync();
    }

    /// <summary>
    /// Takes a double click on a row from the browser
    /// </summary>
    /// <param name="index">The index of the row</param>
    /// <returns>A task that completes when the item plays</returns>
    [JSInvokable]
    public async Task OnRunAsync(int index) => await this.Run.InvokeAsync(new ListItem<TItem>(index, await this.ItemAsync(index)));

    /// <summary>
    /// Takes a key pressed on the list from the browser
    /// </summary>
    /// <param name="key">The key</param>
    /// <param name="extend">Shift is down</param>
    /// <param name="page">How many rows are in view</param>
    /// <returns>The index of the row to keep in view, null to stay</returns>
    [JSInvokable]
    public async Task<int?> OnKeyAsync(string key, bool extend, int page)
    {
        ListSelection selection = this.Selection!;
        int current = selection.Current;
        int? next = key switch
        {
            "ArrowUp" => current - 1,
            "ArrowDown" => current + 1,
            "PageUp" => current - page,
            "PageDown" => current + page,
            "Home" => 0,
            "End" => this.Total - 1,
            _ => null,
        };

        if (this.Total == 0)
            return null;
        if (next is not null)
        {
            int row = await this.RowAsync(Math.Clamp(next.Value, 0, this.Total - 1), key is "ArrowUp" or "PageUp" or "End" ? -1 : 1);
            if (row < 0 || row >= this.Total)
                return null;
            await this.OnPickAsync(row, extend, false);
            // The first row of a group comes into view with its heading
            return row <= current && this._headings.GetValueOrDefault(row - 1) ? row - 1 : row;
        }

        switch (key)
        {
            case "Enter" when current >= 0 && current < this.Total:
                await this.OnRunAsync(current);
                break;
            case "Delete" when selection.Count > 0:
                await this.Remove.InvokeAsync();
                break;
            case "Escape":
                selection.Clear();
                await this.SelectionChanged.InvokeAsync();
                break;
            case "a":
                selection.SelectAll(this.Total);
                await this.LeaveHeadingsAsync();
                await this.SelectionChanged.InvokeAsync();
                break;
        }
        return null;
    }

    /// <summary>
    /// Takes the end of a drag between two rows from the browser: the rows dragged stay selected where they land
    /// </summary>
    /// <param name="gap">The index of the row they are dropped before, or the number of rows after the last one</param>
    /// <returns>A task that completes when they are moved</returns>
    [JSInvokable]
    public async Task OnMoveAsync(int gap)
    {
        List<int> rows = this.Lifted!.Rows.ToList();
        IReadOnlyList<RowMove> moves = RowMove.Drop(rows, gap);

        if (moves.Count == 0)
            return;
        this.Selection!.Pick(RowMove.Landed(rows, gap));
        await this.MoveAsync(moves);
    }

    /// <summary>
    /// Takes the keys that move the rows selected by one place from the browser
    /// </summary>
    /// <param name="distance">1 for down, -1 for up</param>
    /// <returns>The index of the row to keep in view, null to stay</returns>
    [JSInvokable]
    public async Task<int?> OnShiftAsync(int distance)
    {
        IReadOnlyList<RowMove> moves = RowMove.Shift(this.Selection!.Rows.ToList(), distance, this.Total);

        if (moves.Count == 0)
            return null;
        this.Selection.Shift(distance);
        await this.MoveAsync(moves);
        return moves[0].To;
    }

    #endregion

    #region Protected methods

    /// <inheritdoc />
    protected override async Task WatchAsync(DotNetObjectReference<MeasuredComponent> self)
    {
        await base.WatchAsync(self);
        await this.Script.WatchFirstRowAsync(this.Element, self);
    }

    /// <summary>
    /// Reads a part of the list
    /// </summary>
    /// <param name="request">The part</param>
    /// <returns>Its items, and how many the list has</returns>
    protected virtual async ValueTask<ItemsProviderResult<TItem>> ReadAsync(ItemsProviderRequest request)
    {
        ItemsProviderResult<TItem> items = await this.ItemsProvider!(request);
        bool changed = this.Total != items.TotalItemCount;

        if (changed)
        {
            this.Total = items.TotalItemCount;
            this._headings.Clear();
        }
        if (this.HeadingOf is not null)
        {
            foreach ((int index, TItem item) in items.Items.Index())
                this._headings[request.StartIndex + index] = this.HeadingOf(item);
        }
        // Drawn once its headings are known, as the current row is none of them
        if (changed)
            this.StateHasChanged();
        return items;
    }

    /// <inheritdoc />
    protected override async ValueTask<TItem> ItemAsync(int index) => (await this.ReadAsync(new ItemsProviderRequest(index, 1, CancellationToken.None))).Items.First();

    /// <inheritdoc />
    protected override async Task<ListSelection> LiftAsync(int index)
    {
        if (this.Selection?.Contains(index) == true)
            return this.Selection;
        if (!this.Picks)
            return await base.LiftAsync(index);
        await this.OnPickAsync(index, false, false);
        return this.Selection!;
    }

    /// <summary>
    /// The attributes of a row, which the browser and assistive technologies read
    /// </summary>
    /// <param name="index">The index of the row</param>
    /// <returns>The attributes</returns>
    protected Dictionary<string, object> Row(int index)
    {
        if (this._headings.GetValueOrDefault(index))
            return new Dictionary<string, object> { ["role"] = "row", ["aria-rowindex"] = index + 1 };

        Dictionary<string, object> attributes = new Dictionary<string, object> { ["data-item"] = index };

        if (this.Lifted?.Contains(index) == true && this.Moved.HasDelegate)
            attributes["data-lifted"] = string.Empty;
        if (this.Selection?.Contains(index) == true)
            attributes["data-selected"] = string.Empty;
        if (!this.Picks)
            return attributes;
        attributes["id"] = $"{this._id}-{index}";
        attributes["role"] = "row";
        attributes["aria-rowindex"] = index + 1;
        attributes["aria-selected"] = this.Selection!.Contains(index) ? "true" : "false";
        attributes["data-context"] = string.Empty;
        if (index == this.Current)
            attributes["data-current"] = string.Empty;
        return attributes;
    }

    #endregion

    #region Private methods

    /// <summary>
    /// The row the keyboard reaches: the first from an index that is no heading, or the nearest the other way when only
    /// headings are left
    /// </summary>
    /// <param name="index">The index</param>
    /// <param name="way">1 to look down, -1 to look up</param>
    /// <returns>The index of the row, out of the list when it has only headings</returns>
    private async Task<int> RowAsync(int index, int way)
    {
        int row = index;

        while (row >= 0 && row < this.Total && await this.IsHeadingAsync(row))
            row += way;
        if (row >= 0 && row < this.Total)
            return row;
        row = index;
        while (row >= 0 && row < this.Total && await this.IsHeadingAsync(row))
            row -= way;
        return row;
    }

    /// <summary>
    /// Whether a row is a heading, which is read when it was not yet
    /// </summary>
    /// <param name="index">The index of the row</param>
    /// <returns>True when it is</returns>
    private async Task<bool> IsHeadingAsync(int index)
    {
        if (this.HeadingOf is not null && !this._headings.ContainsKey(index))
            await this.ItemAsync(index);
        return this._headings.GetValueOrDefault(index);
    }

    /// <summary>
    /// Takes the headings away from the rows just selected in one range, which are read to know them
    /// </summary>
    /// <returns>A task that completes when only rows are selected</returns>
    private async Task LeaveHeadingsAsync()
    {
        if (this.HeadingOf is null || this.Selection!.Count == 0)
            return;

        RowRange range = this.Selection.Ranges[0];

        if (this.Selection.Rows.Any(row => !this._headings.ContainsKey(row)))
            await this.ReadAsync(new ItemsProviderRequest(range.First, range.Count, CancellationToken.None));
        this.Selection.Except(this._headings.Where(row => row.Value).Select(row => row.Key));
    }

    /// <summary>
    /// Has the page move rows, which are already selected where they go, and draws them there
    /// </summary>
    /// <param name="moves">The moves</param>
    /// <returns>A task that completes when the rows are drawn</returns>
    private async Task MoveAsync(IReadOnlyList<RowMove> moves)
    {
        await this.Moved.InvokeAsync(moves);
        await this.RefreshAsync();
        await this.SelectionChanged.InvokeAsync();
    }

    #endregion

    #region Properties

    /// <summary>
    /// The attributes of the element of the list
    /// </summary>
    protected Dictionary<string, object> Attributes
    {
        get
        {
            Dictionary<string, object> attributes = new Dictionary<string, object>
            {
                ["data-list"] = string.Empty,
                ["data-row-height"] = this.LineHeight.ToString(CultureInfo.InvariantCulture),
            };

            if (this.Selection?.Count > 0)
                attributes["data-picking"] = string.Empty;
            if (this.Carries)
                attributes["data-carries"] = string.Empty;
            if (!this.Picks)
                return attributes;
            attributes["data-picks"] = this.Total;
            attributes["role"] = "grid";
            attributes["tabindex"] = 0;
            attributes["aria-multiselectable"] = "true";
            attributes["aria-rowcount"] = this.Total;
            attributes["aria-activedescendant"] = $"{this._id}-{this.Current}";
            if (this.Label is not null)
                attributes["aria-label"] = this.Label;
            if (this.Remove.HasDelegate)
                attributes["data-removes"] = string.Empty;
            if (this.Moved.HasDelegate)
            {
                attributes["data-moves"] = string.Empty;
                attributes["aria-keyshortcuts"] = "Alt+ArrowUp Alt+ArrowDown";
            }
            return attributes;
        }
    }

    /// <summary>
    /// The rows are selected with a click and the arrows, rather than each with a control of its own
    /// </summary>
    protected virtual bool Picks => this.Selection is not null;

    /// <summary>
    /// Tells the items that are headings of those after them, which are not selected; a list without headings has none
    /// </summary>
    protected virtual Func<TItem, bool>? HeadingOf => null;

    /// <summary>
    /// The row the keyboard is on; before the first key, the first that is no heading
    /// </summary>
    private int Current => this.Selection!.Current >= 0 ? this.Selection.Current : Enumerable.Range(0, this._headings.Count + 1).First(row => !this._headings.GetValueOrDefault(row));

    /// <summary>
    /// How many items are on a line
    /// </summary>
    protected virtual int PerLine => 1;

    /// <summary>
    /// The distance between two lines
    /// </summary>
    protected abstract double LineHeight { get; }

    /// <summary>
    /// The first item in view
    /// </summary>
    protected int First { get; private set; }

    /// <summary>
    /// How many items the list has, once a part of it is read
    /// </summary>
    protected int Total { get; set; }

    /// <summary>
    /// Reads a part of the list
    /// </summary>
    [Parameter]
    public ItemsProviderDelegate<TItem>? ItemsProvider { get; set; }

    /// <summary>
    /// The name of the list
    /// </summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>
    /// The rows selected, which the page keeps; a list without it selects none
    /// </summary>
    [Parameter]
    public ListSelection? Selection { get; set; }

    /// <summary>
    /// Raised when the user selects other rows
    /// </summary>
    [Parameter]
    public EventCallback SelectionChanged { get; set; }

    /// <summary>
    /// Plays an item, at a double click or Enter
    /// </summary>
    [Parameter]
    public EventCallback<ListItem<TItem>> Run { get; set; }

    /// <summary>
    /// Removes the rows selected, at Delete; a list that is not edited has none
    /// </summary>
    [Parameter]
    public EventCallback Remove { get; set; }

    /// <summary>
    /// Moves rows, one move after the other, when they are dragged to another place or moved by one with Alt and an arrow; a
    /// list that keeps its order has none
    /// </summary>
    [Parameter]
    public EventCallback<IReadOnlyList<RowMove>> Moved { get; set; }

    /// <summary>
    /// Raised with the index of the first item in view when it changes, or of the item scrolled to in the first line
    /// </summary>
    [Parameter]
    public EventCallback<int> FirstChanged { get; set; }

    #endregion
}
