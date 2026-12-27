// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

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
