// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using System.Diagnostics;
using System.Reflection;

namespace LuxHPA.Desktop;

/// <summary>
/// What an app of Windows and macOS does whatever it shows
/// </summary>
public static class DesktopApp
{
    #region Public methods

    /// <summary>
    /// Makes this process the one of the user, until the returned file closes
    /// </summary>
    /// <param name="settings">The data folder of the server, created if missing</param>
    /// <returns>The file held, or <see langword="null"/> while the app already runs</returns>
    public static FileStream? TryHold(ServerSettings settings)
    {
        Directory.CreateDirectory(settings.DataDirectory);
        try
        {
            return new FileStream(Path.Combine(settings.DataDirectory, $"{Command}.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        }
        catch (IOException)
        {
            return null;
        }
    }

    /// <summary>
    /// Opens an address in the default browser
    /// </summary>
    /// <param name="url">The address</param>
    public static void OpenInBrowser(Uri url) =>
        Process.Start(new ProcessStartInfo(url.AbsoluteUri) { UseShellExecute = true })?.Dispose();

    /// <summary>
    /// Follows the user who opens the app again while it runs, which macOS turns into a reopen of this process
    /// </summary>
    /// <param name="app">The app</param>
    /// <param name="reopened">Runs at each reopen, on the UI thread</param>
    public static void OnReopen(this Application app, Action reopened)
    {
        if (app.TryGetFeature<IActivatableLifetime>() is not IActivatableLifetime activation)
            return;
        activation.Activated += (_, activated) =>
        {
            if (activated.Kind == ActivationKind.Reopen)
                reopened();
        };
    }

    /// <summary>
    /// The address of a file among the resources of the app
    /// </summary>
    /// <param name="path">The path of the file</param>
    /// <returns>The address</returns>
    public static Uri Asset(string path) => new Uri($"avares://{Command}/{path}");

    #endregion

    #region Properties

    /// <summary>
    /// The executable of the app
    /// </summary>
    public static string Command { get; } = Assembly.GetEntryAssembly()!.GetName().Name!;

    #endregion
}
