// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Collections;
using System.Net;
using System.Net.Sockets;

namespace LuxHPA.Desktop;

/// <summary>
/// The environment the app gives the server: the listener on all interfaces, data and log in the folder
/// of the user, and the stop of the server when the app closes its standard input. The variables start with the
/// command of the product, as <c>LUXDSP_</c>: one already in the environment of the user takes precedence over these
/// values, except <c>EXIT_ON_STDIN_CLOSE</c>
/// </summary>
public sealed class ServerSettings
{
    #region Constants

    /// <summary>
    /// The listener of the server
    /// </summary>
    private const string BIND = "BIND";

    /// <summary>
    /// The folder of the files of the server
    /// </summary>
    private const string DATA_DIR = "DATA_DIR";

    /// <summary>
    /// The file the server also writes its log to
    /// </summary>
    private const string LOG_FILE = "LOG_FILE";

    #endregion

    #region Fields

    /// <summary>
    /// The product
    /// </summary>
    private readonly DesktopProduct _product;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the settings from the variables the server receives
    /// </summary>
    /// <param name="product">The product</param>
    /// <param name="variables">The variables the server receives, by name</param>
    private ServerSettings(DesktopProduct product, IReadOnlyDictionary<string, string> variables)
    {
        this._product = product;
        this.Variables = variables;
        this.DataDirectory = variables[product.Prefix + DATA_DIR];
        this.Listener = ParseEndPoint(variables[product.Prefix + BIND]);
        // The interface answers on the loopback address when the server listens on all interfaces
        string host;
        if (this.Listener is null || this.Listener.Address.Equals(IPAddress.Any))
            host = "127.0.0.1";
        else if (this.Listener.Address.Equals(IPAddress.IPv6Any))
            host = "[::1]";
        else if (this.Listener.Address.AddressFamily == AddressFamily.InterNetworkV6)
            host = $"[{this.Listener.Address}]";
        else
            host = this.Listener.Address.ToString();
        this.AdminUrl = new Uri($"http://{host}:{this.Listener?.Port ?? product.Port}/");
        this.HealthUrl = new Uri(this.AdminUrl, product.HealthPath);
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Reads the settings from the environment of this process
    /// </summary>
    /// <param name="product">The product</param>
    /// <returns>The settings</returns>
    public static ServerSettings FromEnvironment(DesktopProduct product)
    {
        string data = Environment.GetEnvironmentVariable(product.Prefix + DATA_DIR)
            ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), product.Name);
        Dictionary<string, string> variables = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [product.Prefix + BIND] = $"0.0.0.0:{product.Port}",
            [product.Prefix + DATA_DIR] = data,
            [product.Prefix + LOG_FILE] = Path.Combine(data, $"{product.Command}.log"),
        };
        foreach (DictionaryEntry entry in Environment.GetEnvironmentVariables())
        {
            string name = (string)entry.Key;
            if (name.StartsWith(product.Prefix, StringComparison.Ordinal))
                variables[name] = (string?)entry.Value ?? string.Empty;
        }
        // The server stops when the app closes its standard input or ends
        variables[product.Prefix + "EXIT_ON_STDIN_CLOSE"] = "true";
        return new ServerSettings(product, variables);
    }

    /// <summary>
    /// The same settings with another listener, for an app that decides where its server answers
    /// </summary>
    /// <param name="listener">The listener of the server</param>
    /// <returns>The settings</returns>
    public ServerSettings On(IPEndPoint listener) => this.With(BIND, listener.ToString());

    /// <summary>
    /// The same settings with a variable of the server that an app decides
    /// </summary>
    /// <param name="name">The name of the variable, after the prefix of the product</param>
    /// <param name="value">The value</param>
    /// <returns>The settings</returns>
    public ServerSettings With(string name, string value) =>
        new ServerSettings(this._product, new Dictionary<string, string>(this.Variables, StringComparer.Ordinal) { [this._product.Prefix + name] = value });

    #endregion

    #region Private methods

    /// <summary>
    /// The socket address in <paramref name="text"/>
    /// </summary>
    /// <param name="text">A socket address such as <c>0.0.0.0:8790</c></param>
    /// <returns>The address, or <see langword="null"/> when the text is not one: the server then reports the error</returns>
    private static IPEndPoint? ParseEndPoint(string text) =>
        IPEndPoint.TryParse(text, out IPEndPoint? endPoint) ? endPoint : null;

    #endregion

    #region Properties

    /// <summary>
    /// The variables the server receives on top of the environment of the app, by name
    /// </summary>
    public IReadOnlyDictionary<string, string> Variables { get; }

    /// <summary>
    /// The folder of the log and the files of the server
    /// </summary>
    public string DataDirectory { get; }

    /// <summary>
    /// The listener of the server; <see langword="null"/> when its address does not parse
    /// </summary>
    public IPEndPoint? Listener { get; }

    /// <summary>
    /// The address of the interface in the browser of this computer
    /// </summary>
    public Uri AdminUrl { get; }

    /// <summary>
    /// The address that answers while the server works
    /// </summary>
    public Uri HealthUrl { get; }

    #endregion
}
