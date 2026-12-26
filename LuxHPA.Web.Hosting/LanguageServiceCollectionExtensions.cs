// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Web.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace LuxHPA.Web.Hosting;

/// <summary>
/// Registers the language of the pages the user chooses
/// </summary>
public static class LanguageServiceCollectionExtensions
{
    #region Public methods

    /// <summary>
    /// Shows the pages in the language the user chose, kept in a cookie. The document of the pages keeps the choice with
    /// <see cref="LanguageCookie.Keep"/>
    /// </summary>
    /// <param name="services">The services of the host</param>
    /// <param name="cookieName">The name of the cookie, of this server alone</param>
    /// <returns><paramref name="services"/></returns>
    public static IServiceCollection AddCookieLanguage(this IServiceCollection services, string cookieName)
    {
        LanguageCookie cookie = new LanguageCookie(cookieName);
        services.AddSingleton(cookie);
        services.AddScoped<IUiLanguage, CookieLanguage>();
        return services.AddPageCultures(
            UiLanguages.All.Select(language => new CultureInfo(language.Culture)).ToList(),
            new CustomRequestCultureProvider(context =>
                Task.FromResult<ProviderCultureResult?>(new ProviderCultureResult(cookie.Read(context.Request).Culture))));
    }

    #endregion
}
