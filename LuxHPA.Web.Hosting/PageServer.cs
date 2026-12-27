// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace LuxHPA.Web.Hosting;

/// <summary>
/// The host of a server of pages
/// </summary>
public static class PageServer
{
    #region Public methods

    /// <summary>
    /// Creates the builder of the host. It finds the files of the interface next to the executable, whatever the working
    /// directory: a build output serves them from where the build left them, in every environment, and a publish has them
    /// in its <c>wwwroot</c>
    /// </summary>
    /// <param name="args">The arguments of the program</param>
    /// <param name="bind">The address the server listens on, <see langword="null"/> for the one of its configuration</param>
    /// <param name="application">The assembly with the pages, <see langword="null"/> for the one of the program</param>
    /// <returns>The builder</returns>
    public static WebApplicationBuilder CreateBuilder(string[] args, IPEndPoint? bind = null, string? application = null)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            ApplicationName = application,
            ContentRootPath = AppContext.BaseDirectory,
        });
        builder.WebHost.UseStaticWebAssets();
        if (bind is not null)
            builder.WebHost.ConfigureKestrel(kestrel => kestrel.Listen(bind));
        return builder;
    }

    /// <summary>
    /// Keeps the keys that protect the forms and the circuits of the pages in the folder <c>keys</c> of the data, across
    /// restarts and updates; the name of the product, in place of the install folder, lets a moved installation read them
    /// </summary>
    /// <param name="services">The services of the host</param>
    /// <param name="folder">The folder of the data</param>
    /// <param name="product">The name of the product, the same for ever</param>
    /// <returns>The services</returns>
    public static IServiceCollection AddPageKeys(this IServiceCollection services, string folder, string product)
    {
        services.AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(folder, "keys")))
            .SetApplicationName(product);
        return services;
    }

    #endregion
}
