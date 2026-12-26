// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace LuxHPA.Design.Web.Services;

/// <summary>
/// Registers the services of the pages
/// </summary>
public static class PageServiceCollectionExtensions
{
    #region Public methods

    /// <summary>
    /// Registers the texts, the scripts, the theme and the toasts the components use
    /// </summary>
    /// <param name="services">The services of the host</param>
    /// <returns><paramref name="services"/></returns>
    public static IServiceCollection AddLuxPages(this IServiceCollection services)
    {
        services.AddLocalization();
        services.AddScoped<PageScript>();
        services.AddScoped<ThemeChoice>();
        services.AddScoped<Toasts>();
        return services;
    }

    /// <summary>
    /// Shows the pages in English or Italian, as the browser prefers
    /// </summary>
    /// <param name="services">The services of the host</param>
    /// <returns><paramref name="services"/></returns>
    public static IServiceCollection AddBrowserLanguage(this IServiceCollection services)
    {
        return services.Configure<RequestLocalizationOptions>(options =>
        {
            CultureInfo[] cultures = [new CultureInfo("en"), new CultureInfo("it")];
            options.DefaultRequestCulture = new RequestCulture("en");
            options.SupportedCultures = cultures;
            options.SupportedUICultures = cultures;
            options.RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider()];
        });
    }

    #endregion
}
