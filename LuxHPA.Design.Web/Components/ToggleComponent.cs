// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.AspNetCore.Components;

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// A control that is on or off, over a native checkbox
/// </summary>
public abstract class ToggleComponent : ComponentBase
{
    #region Fields

    /// <summary>
    /// The state the user gave, drawn while its owner takes it
    /// </summary>
    private bool? _drawn;

    #endregion

    #region Protected methods

    /// <summary>
    /// Takes the state the user gave, which stays as its owner keeps it
    /// </summary>
    /// <param name="args">The change</param>
    /// <returns>A task that completes when the value is given</returns>
    protected async Task ChangedAsync(ChangeEventArgs args)
    {
        // The new state is drawn first, so that a state the owner refuses is drawn back
        this._drawn = args.Value is true;
        this.StateHasChanged();
        await Task.Yield();
        await this.ValueChanged.InvokeAsync(this._drawn.Value);
        this._drawn = null;
    }

    #endregion

    #region Properties

    /// <summary>
    /// The control is drawn as on: the state the user gave while its owner takes it, else the value
    /// </summary>
    protected bool Checked => this._drawn ?? this.Value;

    /// <summary>
    /// The control is on
    /// </summary>
    [Parameter]
    public bool Value { get; set; }

    /// <summary>
    /// Raised with the new state
    /// </summary>
    [Parameter]
    public EventCallback<bool> ValueChanged { get; set; }

    /// <summary>
    /// The name of the control in its form
    /// </summary>
    [Parameter]
    public string? Name { get; set; }

    /// <summary>
    /// The control cannot be used
    /// </summary>
    [Parameter]
    public bool Disabled { get; set; }

    #endregion
}
