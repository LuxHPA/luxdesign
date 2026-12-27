// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Desktop;

/// <summary>
/// The product an app of Windows and macOS is of. The app starts its server as a child process
/// </summary>
/// <param name="Name">Its name, shown by the app and the folder of its data</param>
/// <param name="Command">Its server, <c>luxdsp</c>, which also names its variables and its log</param>
/// <param name="Port">The port of its interface</param>
public record DesktopProduct(string Name, string Command, int Port)
{
    #region Properties

    /// <summary>
    /// The start of the names of its variables, as <c>LUXDSP_</c>
    /// </summary>
    public string Prefix { get; } = $"{Command.ToUpperInvariant()}_";

    /// <summary>
    /// The path of the address that answers while the server works, the interface by default
    /// </summary>
    public string HealthPath { get; init; } = string.Empty;

    #endregion
}
