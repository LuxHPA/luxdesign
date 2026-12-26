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
        return services.AddPageCultures([new CultureInfo("en"), new CultureInfo("it")], new AcceptLanguageHeaderRequestCultureProvider());
    }

    /// <summary>
    /// Shows the pages in one of some cultures
    /// </summary>
    /// <param name="services">The services of the host</param>
    /// <param name="cultures">The cultures, the one of a request without a choice first</param>
    /// <param name="choice">Reads the culture of a request</param>
    /// <returns><paramref name="services"/></returns>
    public static IServiceCollection AddPageCultures(this IServiceCollection services, IList<CultureInfo> cultures, IRequestCultureProvider choice)
    {
        return services.Configure<RequestLocalizationOptions>(options =>
        {
            options.DefaultRequestCulture = new RequestCulture(cultures[0]);
            options.SupportedCultures = cultures;
            options.SupportedUICultures = cultures;
            options.RequestCultureProviders = [choice];
        });
    }

    #endregion
}
