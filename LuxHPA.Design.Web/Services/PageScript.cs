// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace LuxHPA.Design.Web.Services;

/// <summary>
/// The functions of the page the components use, from the module <c>ui.js</c> of this library
/// </summary>
public sealed class PageScript : PageModule
{
    #region Constructor

    /// <summary>
    /// Creates the script of a circuit
    /// </summary>
    /// <param name="js">The JavaScript runtime of the page</param>
    public PageScript(IJSRuntime js)
        : base(js, "./_content/LuxHPA.Design.Web/ui.js")
    {
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Makes leaving the page ask for a confirmation, or stop asking
    /// </summary>
    /// <param name="guard">Whether leaving asks for a confirmation</param>
    /// <returns>A task that completes when the page applied it</returns>
    public Task GuardUnloadAsync(bool guard) => this.RunAsync("guardUnload", guard);

    /// <summary>
    /// The theme the browser keeps
    /// </summary>
    /// <returns><c>system</c>, <c>light</c> or <c>dark</c></returns>
    public Task<string> ThemeModeAsync() => this.AskAsync<string>("themeMode");

    /// <summary>
    /// Keeps a theme in the browser and applies it
    /// </summary>
    /// <param name="mode"><c>system</c>, <c>light</c> or <c>dark</c></param>
    /// <returns>A task that completes when the theme is applied</returns>
    public Task ChooseThemeAsync(string mode) => this.RunAsync("chooseTheme", mode);

    /// <summary>
    /// Opens a dialog as modal
    /// </summary>
    /// <param name="dialog">The dialog element</param>
    /// <returns>A task that completes when the dialog is open</returns>
    public Task ShowDialogAsync(ElementReference dialog) => this.RunAsync("showDialog", dialog);

    #endregion
}
