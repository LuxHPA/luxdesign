// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Api.Presentation;
using Microsoft.Extensions.DependencyInjection;

namespace LuxHPA.Design.Web.Player;

/// <summary>
/// Registers the services of the components of a player
/// </summary>
public static class PlayerServiceCollectionExtensions
{
    #region Public methods

    /// <summary>
    /// Registers the formats and the description of the signal path, beside the services of <c>AddLuxPages</c>
    /// </summary>
    /// <param name="services">The services of the host</param>
    /// <returns><paramref name="services"/></returns>
    public static IServiceCollection AddPlayerComponents(this IServiceCollection services)
    {
        services.AddScoped<Formats>();
        services.AddScoped<SignalPathDescriber>();
        return services;
    }

    #endregion
}
