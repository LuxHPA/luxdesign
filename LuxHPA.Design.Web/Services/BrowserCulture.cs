// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Globalization;

namespace LuxHPA.Design.Web.Services;

/// <summary>
/// The culture of a browser, with its language and its formats, for the work that reaches its pages from elsewhere: a
/// change of the server comes on a thread of its own, or from the circuit of another browser, whose culture is not the one
/// of the pages. Create it in the circuit, where the request localization set the culture
/// </summary>
public sealed class BrowserCulture
{
    #region Fields

    /// <summary>
    /// The culture of the formats
    /// </summary>
    private readonly CultureInfo _formats = CultureInfo.CurrentCulture;

    /// <summary>
    /// The culture of the texts
    /// </summary>
    private readonly CultureInfo _texts = CultureInfo.CurrentUICulture;

    #endregion

    #region Public methods

    /// <summary>
    /// Runs work in the culture of the browser, then gives back the one of the caller
    /// </summary>
    /// <param name="work">The work</param>
    public void Run(Action work)
    {
        CultureInfo formats = CultureInfo.CurrentCulture;
        CultureInfo texts = CultureInfo.CurrentUICulture;

        this.Enter();
        try
        {
            work();
        }
        finally
        {
            CultureInfo.CurrentCulture = formats;
            CultureInfo.CurrentUICulture = texts;
        }
    }

    /// <summary>
    /// Runs work in the culture of the browser, which lasts across its awaits and ends with it
    /// </summary>
    /// <param name="work">The work</param>
    /// <returns>The work, until it ends</returns>
    public async Task RunAsync(Func<Task> work)
    {
        this.Enter();
        await work();
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Makes the culture of the browser the current one
    /// </summary>
    private void Enter()
    {
        CultureInfo.CurrentCulture = this._formats;
        CultureInfo.CurrentUICulture = this._texts;
    }

    #endregion
}
