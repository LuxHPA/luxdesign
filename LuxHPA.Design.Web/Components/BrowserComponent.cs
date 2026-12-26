// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Web.Services;
using Microsoft.AspNetCore.Components;

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// A component that draws in the culture of its browser whatever starts the drawing: its <see cref="InvokeAsync(Action)"/>
/// runs the work in the <see cref="BrowserCulture"/> it was created in, so that a change of the server draws it again with
/// its own texts, dates and numbers
/// </summary>
public abstract class BrowserComponent : ComponentBase
{
    #region Fields

    /// <summary>
    /// The culture of the browser
    /// </summary>
    private readonly BrowserCulture _culture = new BrowserCulture();

    #endregion

    #region Protected methods

    /// <summary>
    /// Runs work on the dispatcher of the page, in the culture of the browser
    /// </summary>
    /// <param name="workItem">The work</param>
    /// <returns>The work, until it ends</returns>
    protected new Task InvokeAsync(Action workItem) => base.InvokeAsync(() => this._culture.Run(workItem));

    /// <summary>
    /// Runs work on the dispatcher of the page, in the culture of the browser
    /// </summary>
    /// <param name="workItem">The work</param>
    /// <returns>The work, until it ends</returns>
    protected new Task InvokeAsync(Func<Task> workItem) => base.InvokeAsync(() => this._culture.RunAsync(workItem));

    #endregion
}
