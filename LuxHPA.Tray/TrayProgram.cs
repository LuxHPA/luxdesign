// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using Avalonia;
using Avalonia.Controls;

namespace LuxHPA.Tray;

/// <summary>
/// The start of a tray app
/// </summary>
public static class TrayProgram
{
    #region Public methods

    /// <summary>
    /// Runs the tray app, once per user: a second start opens the interface of the running one and ends. The entry
    /// point that calls it is an <see cref="STAThreadAttribute"/> method
    /// </summary>
    /// <param name="product">The product</param>
    /// <param name="args">The arguments of the app, none</param>
    /// <returns>The exit code</returns>
    public static int Run(TrayProduct product, string[] args)
    {
        ServerSettings settings = ServerSettings.FromEnvironment(product);
        Directory.CreateDirectory(settings.DataDirectory);
        FileStream instance;
        try
        {
            instance = new FileStream(
                Path.Combine(settings.DataDirectory, $"{product.TrayCommand}.lock"),
                FileMode.OpenOrCreate,
                FileAccess.ReadWrite,
                FileShare.None);
        }
        catch (IOException)
        {
            TrayApp.OpenAdmin(settings.AdminUrl);
            return 0;
        }
        using (instance)
        {
            return AppBuilder.Configure(() => new TrayApp(product, settings))
                .UsePlatformDetect()
                .With(new MacOSPlatformOptions { ShowInDock = false })
                .StartWithClassicDesktopLifetime(args, ShutdownMode.OnExplicitShutdown);
        }
    }

    #endregion
}
