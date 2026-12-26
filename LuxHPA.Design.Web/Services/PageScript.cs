// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Geometry;
using LuxHPA.Design.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Globalization;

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

    /// <summary>
    /// Opens the popup of an element, as a press on the element does
    /// </summary>
    /// <param name="anchor">The id of the element</param>
    /// <returns>A task that completes when the popup is open</returns>
    public Task OpenPopupAsync(string anchor) => this.RunAsync("openPopup", anchor);

    /// <summary>
    /// Whether the viewport matches a media query now
    /// </summary>
    /// <param name="query">The media query, as <see cref="PhoneMedia"/></param>
    /// <returns>Whether it matches</returns>
    public Task<bool> MatchesMediaAsync(string query) => this.AskAsync<bool>("matchesMedia", query);

    /// <summary>
    /// Tells a component the width of its element, now and at each change
    /// </summary>
    /// <param name="element">The element</param>
    /// <param name="component">The component told, through its <see cref="MeasuredComponent.OnWidthAsync"/></param>
    /// <returns>A task that completes when the width is watched</returns>
    public Task WatchWidthAsync(ElementReference element, DotNetObjectReference<MeasuredComponent> component) =>
        this.RunAsync("watchWidth", element, component);

    /// <summary>
    /// Tells a list its first row in view, at each change
    /// </summary>
    /// <param name="list">The element of the list, in a <see cref="ScrollArea"/></param>
    /// <param name="component">The list told, through its <c>OnFirstRowAsync</c></param>
    /// <returns>A task that completes when the list is watched</returns>
    public Task WatchFirstRowAsync(ElementReference list, DotNetObjectReference<MeasuredComponent> component) =>
        this.RunAsync("watchFirstRow", list, component);

    /// <summary>
    /// Gives a list the component its rows are selected and dragged for
    /// </summary>
    /// <param name="list">The list</param>
    /// <param name="component">The component</param>
    /// <returns>A task that completes when the browser follows the pointer and the keys on it</returns>
    public Task WatchListAsync(ElementReference list, DotNetObjectReference<MeasuredComponent> component) =>
        this.RunAsync("watchList", list, component);

    /// <summary>
    /// Scrolls a list to one of its rows
    /// </summary>
    /// <param name="list">The element of the list, in a <see cref="ScrollArea"/></param>
    /// <param name="row">The index of the row</param>
    /// <returns>A task that completes when the list has scrolled</returns>
    public Task ScrollToRowAsync(ElementReference list, int row) => this.RunAsync("scrollToRow", list, row);

    #endregion

    #region Properties

    /// <summary>
    /// The media query of a page as narrow as a phone
    /// </summary>
    public static string PhoneMedia { get; } = string.Create(CultureInfo.InvariantCulture, $"(width < {WindowClasses.TabletMinWidth}px)");

    #endregion
}
