// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.JSInterop;

namespace LuxHPA.Design.Web.Services;

/// <summary>
/// The functions of a JavaScript module of the page, imported on first use
/// </summary>
public abstract class PageModule : IAsyncDisposable
{
    #region Fields

    /// <summary>
    /// The JavaScript runtime of the page
    /// </summary>
    private readonly IJSRuntime _js;

    /// <summary>
    /// The address of the module, relative to the pages
    /// </summary>
    private readonly string _address;

    /// <summary>
    /// The import of the module, started on first use
    /// </summary>
    private Task<IJSObjectReference>? _module;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the module of a circuit
    /// </summary>
    /// <param name="js">The JavaScript runtime of the page</param>
    /// <param name="address">The address of the module, relative to the pages, as <c>./ui.js</c></param>
    protected PageModule(IJSRuntime js, string address)
    {
        this._js = js;
        this._address = address;
    }

    #endregion

    #region Public methods

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        // An import still under way or failed has no reference to release
        if (this._module is null || !this._module.IsCompletedSuccessfully)
            return;

        try
        {
            await this._module.Result.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // A page that is gone took the reference with it
        }
    }

    #endregion

    #region Protected methods

    /// <summary>
    /// Runs a function of the module
    /// </summary>
    /// <param name="function">The name of the function</param>
    /// <param name="arguments">Its arguments</param>
    /// <returns>A task that completes when the function has run</returns>
    protected async Task RunAsync(string function, params object?[] arguments) =>
        await (await this.ModuleAsync()).InvokeVoidAsync(function, arguments);

    /// <summary>
    /// Runs a function of the module that answers
    /// </summary>
    /// <param name="function">The name of the function</param>
    /// <param name="arguments">Its arguments</param>
    /// <typeparam name="TAnswer">The type of the answer</typeparam>
    /// <returns>The answer</returns>
    protected async Task<TAnswer> AskAsync<TAnswer>(string function, params object?[] arguments) =>
        await (await this.ModuleAsync()).InvokeAsync<TAnswer>(function, arguments);

    #endregion

    #region Private methods

    /// <summary>
    /// The module, imported on first use
    /// </summary>
    /// <returns>The import of the module</returns>
    private Task<IJSObjectReference> ModuleAsync() => this._module ??= this._js.InvokeAsync<IJSObjectReference>("import", this._address).AsTask();

    #endregion
}
