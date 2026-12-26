// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Lists;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// A list whose items are dragged elsewhere, on a playlist or on the bar of the track. The browser follows the pointer;
/// the list learns that a drag started, to say what it carries, and where it ended
/// </summary>
/// <typeparam name="TItem">The items</typeparam>
public abstract class DraggedList<TItem> : MeasuredComponent
{
    #region Public methods

    /// <summary>
    /// Takes the start of a drag from the browser
    /// </summary>
    /// <param name="index">The index of the item it started from</param>
    /// <returns>A task that completes when what follows the pointer is drawn</returns>
    [JSInvokable]
    public async Task OnLiftAsync(int index)
    {
        ListSelection lifted = await this.LiftAsync(index);
        int other = lifted.Rows.FirstOrDefault(row => row != index, index);
        List<TItem> items = [await this.ItemAsync(index)];

        if (other != index)
            items.Add(await this.ItemAsync(other));
        this.Follower = this.Carried!(items, lifted.Count);
        this.Lifted = lifted;
        this.StateHasChanged();
    }

    /// <summary>
    /// Takes the end of a drag on something else from the browser
    /// </summary>
    /// <param name="target">What the items are dropped on</param>
    /// <returns>A task that completes when they are</returns>
    [JSInvokable]
    public Task OnDropAsync(string target) => this.Dropped.InvokeAsync(new ListDrop(target, this.Lifted!));

    /// <summary>
    /// Takes the end of a drag, wherever it ended
    /// </summary>
    [JSInvokable]
    public void OnLand()
    {
        this.Follower = null;
        this.Lifted = null;
        this.StateHasChanged();
    }

    #endregion

    #region Protected methods

    /// <inheritdoc />
    protected override async Task WatchAsync(DotNetObjectReference<MeasuredComponent> self)
    {
        await base.WatchAsync(self);
        await this.Script.WatchListAsync(this.Element, self);
    }

    /// <summary>
    /// What a drag from an item carries
    /// </summary>
    /// <param name="index">The index of the item</param>
    /// <returns>The items</returns>
    protected virtual Task<ListSelection> LiftAsync(int index)
    {
        ListSelection alone = new ListSelection();

        alone.Pick(index);
        return Task.FromResult(alone);
    }

    /// <summary>
    /// An item of the list
    /// </summary>
    /// <param name="index">Its index</param>
    /// <returns>The item</returns>
    protected abstract ValueTask<TItem> ItemAsync(int index);

    #endregion

    #region Properties

    /// <summary>
    /// What follows the pointer, null while nothing is dragged
    /// </summary>
    protected DragLabel? Follower { get; private set; }

    /// <summary>
    /// The items dragged, null while none is
    /// </summary>
    protected ListSelection? Lifted { get; private set; }

    /// <summary>
    /// The items can be dropped elsewhere
    /// </summary>
    protected bool Carries => this.Carried is not null && this.Dropped.HasDelegate;

    /// <summary>
    /// What follows the pointer, from the item dragged, another one dragged with it when there is, and how many they are; a
    /// list without it has nothing to drag
    /// </summary>
    [Parameter]
    public Func<IReadOnlyList<TItem>, int, DragLabel>? Carried { get; set; }

    /// <summary>
    /// Raised when items are dropped on something else
    /// </summary>
    [Parameter]
    public EventCallback<ListDrop> Dropped { get; set; }

    #endregion
}
