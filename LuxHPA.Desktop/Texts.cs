// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Globalization;

namespace LuxHPA.Desktop;

/// <summary>
/// The texts of an app, in Italian when the language of the system is Italian and in English otherwise
/// </summary>
public static class Texts
{
    #region Static fields

    /// <summary>
    /// Whether the language of the system is Italian
    /// </summary>
    private static readonly bool s_italian = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "it";

    #endregion

    #region Public methods

    /// <summary>
    /// The text in the language of the system
    /// </summary>
    /// <param name="english">The text in English</param>
    /// <param name="italian">The text in Italian</param>
    /// <returns>The text</returns>
    public static string Of(string english, string italian) => s_italian ? italian : english;

    /// <summary>
    /// The item that opens the interface in the browser
    /// </summary>
    /// <param name="product">The name of the product</param>
    /// <returns>The text</returns>
    public static string Open(string product) => Of($"Open {product}", $"Apri {product}");

    /// <summary>
    /// The status while the port of the server is taken by another program
    /// </summary>
    /// <param name="port">The port</param>
    /// <returns>The text</returns>
    public static string PortInUse(int port) =>
        Of($"Port {port} already in use", $"Porta {port} già in uso");

    /// <summary>
    /// The status after the server stopped on its own
    /// </summary>
    /// <param name="exit">How the server ended</param>
    /// <returns>The text</returns>
    public static string Stopped(ServerExit exit)
    {
        if (exit.Error is not null)
            return Of($"Server stopped: {exit.Error}", $"Server fermo: {exit.Error}");
        return Of($"Server stopped (exit code {exit.Code})", $"Server fermo (codice {exit.Code})");
    }

    /// <summary>
    /// The status when the server could not start
    /// </summary>
    /// <param name="reason">Why it could not start</param>
    /// <returns>The text</returns>
    public static string StartFailed(string reason) =>
        Of($"Could not start the server: {reason}", $"Impossibile avviare il server: {reason}");

    /// <summary>
    /// The version line
    /// </summary>
    /// <param name="version">The version of the product</param>
    /// <returns>The text</returns>
    public static string Version(string version) =>
        Of($"Version {version}", $"Versione {version}");

    #endregion

    #region Properties

    /// <summary>
    /// The status until the server answers
    /// </summary>
    public static string Starting => Of("Starting…", "Avvio in corso…");

    /// <summary>
    /// The status while the server answers
    /// </summary>
    public static string Running => Of("Running", "In esecuzione");

    /// <summary>
    /// The status while the server stops
    /// </summary>
    public static string Stopping => Of("Stopping…", "Arresto in corso…");

    /// <summary>
    /// The item that stops the server and closes the app
    /// </summary>
    public static string Quit => Of("Quit", "Esci");

    #endregion
}
