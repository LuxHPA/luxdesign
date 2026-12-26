// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LuxHPA.Web.Hosting;

/// <summary>
/// The stop of a server with the program that started it
/// </summary>
public static class StandardInputShutdown
{
    #region Public methods

    /// <summary>
    /// Stops the server when its standard input closes. The tray app holds the standard input of the server it starts:
    /// it closes it to stop the server, and the system closes it when the tray app ends
    /// </summary>
    /// <param name="host">The server, started</param>
    /// <param name="logger">The log of the stop</param>
    public static void StopWithStandardInput(this IHost host, ILogger logger)
    {
        IHostApplicationLifetime lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();
        _ = Task.Run(async () =>
        {
            await using Stream stdin = Console.OpenStandardInput();
            await stdin.CopyToAsync(Stream.Null);
            logger.LogInformation("standard input closed; stopping");
            lifetime.StopApplication();
        });
    }

    #endregion
}
