// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Tray;

/// <summary>
/// The product a tray app is of
/// </summary>
/// <param name="Name">Its name, in the menu and as the folder of its data</param>
/// <param name="Command">Its server, <c>luxdsp</c>, which also names its variables, its log and its icon</param>
/// <param name="Port">The port of its interface</param>
public sealed record TrayProduct(string Name, string Command, int Port)
{
    #region Properties

    /// <summary>
    /// The start of the names of its variables, as <c>LUXDSP_</c>
    /// </summary>
    public string Prefix { get; } = $"{Command.ToUpperInvariant()}_";

    /// <summary>
    /// The tray app: on a case-insensitive file system the name of the product is the one of its server
    /// </summary>
    public string TrayCommand { get; } = $"{Command}-tray";

    /// <summary>
    /// The path of the address that answers while the server works, the interface by default
    /// </summary>
    public string HealthPath { get; init; } = string.Empty;

    /// <summary>
    /// The status for an answer that says the server runs with something missing, <see langword="null"/> while all works
    /// </summary>
    public Func<string, string?>? Limit { get; init; }

    #endregion
}
