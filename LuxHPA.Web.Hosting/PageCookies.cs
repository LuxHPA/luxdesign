// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.AspNetCore.Http;

namespace LuxHPA.Web.Hosting;

/// <summary>
/// The cookies the pages of a server keep in the browser
/// </summary>
public static class PageCookies
{
    #region Public methods

    /// <summary>
    /// A cookie of all the pages, which the scripts cannot read and the requests of other sites do not carry
    /// </summary>
    /// <param name="secure">Whether the browser sends it over HTTPS only</param>
    /// <param name="maxAge">How long the browser keeps the cookie, or <see langword="null"/> for the session of the browser</param>
    /// <returns>The options of the cookie</returns>
    public static CookieOptions Options(bool secure, TimeSpan? maxAge) =>
        new CookieOptions { Path = "/", HttpOnly = true, SameSite = SameSiteMode.Strict, Secure = secure, MaxAge = maxAge };

    #endregion
}
