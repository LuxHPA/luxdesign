// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// A component drawn from the width the page gives it, which the browser tells it
/// </summary>
public abstract class MeasuredComponent : ComponentBase, IDisposable
{
    #region Fields

    /// <summary>
    /// The component as the browser calls it, once it is on the page
    /// </summary>
    private DotNetObjectReference<MeasuredComponent>? _self;

    #endregion

    #region Public methods

    /// <inheritdoc />
    public void Dispose()
    {
        this._self?.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Takes the width of the element from the browser
    /// </summary>
    /// <param name="width">The width, in CSS px</param>
    /// <returns>A task that completes when the component follows it</returns>
    [JSInvokable]
    public async Task OnWidthAsync(double width)
    {
        this.Width = width;
        await this.MeasuredAsync();
        this.StateHasChanged();
    }

    #endregion

    #region Protected methods

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
            return;
        this._self = DotNetObjectReference.Create(this);
        await this.WatchAsync(this._self);
    }

    /// <summary>
    /// Starts what the browser tells the component
    /// </summary>
    /// <param name="self">The component as the browser calls it</param>
    /// <returns>A task that completes when the browser watches</returns>
    protected virtual Task WatchAsync(DotNetObjectReference<MeasuredComponent> self) => this.Script.WatchWidthAsync(this.Element, self);

    /// <summary>
    /// Follows a new <see cref="Width"/>, before the component is drawn again
    /// </summary>
    /// <returns>A task that completes when the component can be drawn</returns>
    protected virtual Task MeasuredAsync() => Task.CompletedTask;

    #endregion

    #region Properties

    /// <summary>
    /// The functions of the page
    /// </summary>
    [Inject]
    protected PageScript Script { get; set; } = default!;

    /// <summary>
    /// The element measured
    /// </summary>
    protected ElementReference Element { get; set; }

    /// <summary>
    /// The width of the element, 0 until the browser told it
    /// </summary>
    protected double Width { get; private set; }

    #endregion
}
