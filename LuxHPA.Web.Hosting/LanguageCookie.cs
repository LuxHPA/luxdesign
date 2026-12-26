// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Web.Services;
using Microsoft.AspNetCore.Http;

namespace LuxHPA.Web.Hosting;

/// <summary>
/// The cookie that keeps the language of the pages of a server. A change of language reloads the pages with the chosen
/// one in the address: the request that loads them takes it from there, and their document keeps it in the cookie
/// </summary>
public sealed class LanguageCookie
{
    #region Fields

    /// <summary>
    /// The name of the cookie
    /// </summary>
    private readonly string _name;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the cookie of a server
    /// </summary>
    /// <param name="name">The name of the cookie, of this server alone: a browser shares the cookies of a host among its ports</param>
    public LanguageCookie(string name)
    {
        this._name = name;
    }

    #endregion

    #region Public methods

    /// <summary>
    /// The language of a request: the one chosen for the reload of the pages, otherwise the one kept in the cookie; the
    /// languages the browser prefers do not count
    /// </summary>
    /// <param name="request">The request</param>
    /// <returns>The language</returns>
    public UiLanguage Read(HttpRequest request) => Chosen(request) ?? UiLanguages.Find(request.Cookies[this._name]);

    /// <summary>
    /// Keeps the language chosen for this load of the pages, if any, for the next ones
    /// </summary>
    /// <param name="context">The request of the document of the pages</param>
    /// <param name="secure">Whether the browser sends the cookie over HTTPS only</param>
    public void Keep(HttpContext context, bool secure)
    {
        if (Chosen(context.Request) is UiLanguage language)
            context.Response.Cookies.Append(this._name, language.Code, PageCookies.Options(secure, TimeSpan.FromDays(365)));
    }

    #endregion

    #region Private methods

    /// <summary>
    /// The language chosen for the reload of the pages
    /// </summary>
    /// <param name="request">The request</param>
    /// <returns>The language, or <see langword="null"/> when the pages load otherwise</returns>
    private static UiLanguage? Chosen(HttpRequest request)
    {
        string code = request.Query[UiLanguages.ReloadParameter].ToString();
        return UiLanguages.All.FirstOrDefault(language => language.Code == code);
    }

    #endregion
}
