// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Desktop;

namespace LuxHPA.Tray;

/// <summary>
/// The product a tray app is of
/// </summary>
/// <param name="Name">Its name, in the menu and as the folder of its data</param>
/// <param name="Command">Its server, <c>luxdsp</c>, which also names its variables and its log</param>
/// <param name="Port">The port of its interface</param>
public sealed record TrayProduct(string Name, string Command, int Port) : DesktopProduct(Name, Command, Port)
{
    #region Properties

    /// <summary>
    /// The status for an answer that says the server runs with something missing, <see langword="null"/> while all works
    /// </summary>
    public Func<string, string?>? Limit { get; init; }

    #endregion
}
