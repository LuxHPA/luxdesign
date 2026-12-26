// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Api.Json;
using System.Globalization;
using System.Net;

namespace LuxHPA.Web.Hosting;

/// <summary>
/// Reads the environment variables that configure a server; an invalid value stops the start with the reason
/// </summary>
public static class EnvironmentVariables
{
    #region Public methods

    /// <summary>
    /// The socket address in the variable <paramref name="name"/>, or <paramref name="fallback"/> when it is not set
    /// </summary>
    /// <param name="name">The name of the variable</param>
    /// <param name="fallback">The address when the variable is not set</param>
    /// <returns>The socket address</returns>
    /// <exception cref="InvalidOperationException">The variable holds another value</exception>
    public static IPEndPoint Socket(string name, string fallback) =>
        SocketAddressConverter.Parse(Environment.GetEnvironmentVariable(name) ?? fallback)
        ?? throw new InvalidOperationException($"{name} must be a socket address such as {fallback}");

    /// <summary>
    /// The unsigned integer in the variable <paramref name="name"/>, or <paramref name="fallback"/> when it is not set
    /// </summary>
    /// <param name="name">The name of the variable</param>
    /// <param name="fallback">The value when the variable is not set</param>
    /// <returns>The unsigned integer</returns>
    /// <exception cref="InvalidOperationException">The variable holds another value</exception>
    public static ulong Unsigned(string name, ulong fallback)
    {
        string? text = Environment.GetEnvironmentVariable(name);
        if (text is null)
            return fallback;
        if (!ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out ulong value))
            throw new InvalidOperationException($"{name} must be an unsigned integer");
        return value;
    }

    /// <summary>
    /// The switch in the variable <paramref name="name"/>: off when it is not set
    /// </summary>
    /// <param name="name">The name of the variable</param>
    /// <returns>Whether the switch is on</returns>
    /// <exception cref="InvalidOperationException">The variable holds another value</exception>
    public static bool Switch(string name)
    {
        switch (Environment.GetEnvironmentVariable(name))
        {
            case null:
            case "0":
            case "false":
            case "FALSE":
            case "no":
            case "NO":
                return false;
            case "1":
            case "true":
            case "TRUE":
            case "yes":
            case "YES":
                return true;
            default:
                throw new InvalidOperationException($"{name} must be true/false or 1/0");
        }
    }

    #endregion
}
