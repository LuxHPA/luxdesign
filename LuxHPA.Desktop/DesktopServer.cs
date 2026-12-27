// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Net;
using System.Net.NetworkInformation;

namespace LuxHPA.Desktop;

/// <summary>
/// The server of an app, in <c>server</c> next to it: its start, its health while it runs, why it stopped, and its stop
/// </summary>
/// <param name="product">The product</param>
/// <param name="settings">The environment and the addresses of the server</param>
public sealed class DesktopServer(DesktopProduct product, ServerSettings settings)
{
    #region Static fields

    /// <summary>
    /// The interval between two reads of the health until the server answers
    /// </summary>
    private static readonly TimeSpan s_startInterval = TimeSpan.FromMilliseconds(250);

    /// <summary>
    /// The interval between two reads of the health of a server that answers, and the longest a read takes
    /// </summary>
    private static readonly TimeSpan s_healthInterval = TimeSpan.FromSeconds(3);

    /// <summary>
    /// The time the server has to stop in order: its own shutdown takes at most twice ten seconds
    /// </summary>
    private static readonly TimeSpan s_stopTimeout = TimeSpan.FromSeconds(25);

    #endregion

    #region Fields

    /// <summary>
    /// Ends the reads of the health when the app stops the server
    /// </summary>
    private readonly CancellationTokenSource _stopping = new CancellationTokenSource();

    /// <summary>
    /// The process of the server, <see langword="null"/> until it starts
    /// </summary>
    private ServerProcess? _process;

    #endregion

    #region Public methods

    /// <summary>
    /// Whether a program of this computer already listens where <paramref name="listener"/> would
    /// </summary>
    /// <param name="listener">A listener</param>
    /// <returns>Whether the address is taken</returns>
    public static bool IsTaken(IPEndPoint listener) =>
        IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(other => other.Port == listener.Port
            && (other.Address.Equals(listener.Address) || IsAny(other.Address) || IsAny(listener.Address)));

    /// <summary>
    /// Starts the server and follows it until it ends
    /// </summary>
    /// <param name="answered">Called with what the health address answers, at each read</param>
    /// <returns>Why the server does not run, for the user; <see langword="null"/> after <see cref="StopAsync"/></returns>
    public async Task<string?> RunAsync(Action<string> answered)
    {
        try
        {
            this._process = ServerProcess.Start(
                Path.Combine(AppContext.BaseDirectory, "server", OperatingSystem.IsWindows() ? $"{product.Command}.exe" : product.Command), settings);
        }
        catch (Exception error)
        {
            return Texts.StartFailed(error.Message);
        }

        Task<ServerExit> exited = this._process.WaitForExitAsync();
        using HttpClient http = new HttpClient(new SocketsHttpHandler { UseProxy = false }) { Timeout = s_healthInterval };
        TimeSpan interval = s_startInterval;
        while (!exited.IsCompleted && !this._stopping.IsCancellationRequested)
        {
            try
            {
                answered(await http.GetStringAsync(settings.HealthUrl, this._stopping.Token));
                interval = s_healthInterval;
            }
            catch (HttpRequestException)
            {
                // The server is not listening yet, or no longer
            }
            catch (TaskCanceledException)
            {
                // A read past the interval, or the stop
            }
            await Task.WhenAny(exited, Task.Delay(interval, this._stopping.Token));
        }
        ServerExit exit = await exited;
        if (this._stopping.IsCancellationRequested)
            return null;
        // The server reports every failure with exit code 1: a port taken by another program is told apart here, so
        // the app names it in the language of the system
        return exit.Code != 0 && settings.Listener is not null && IsTaken(settings.Listener) ? Texts.PortInUse(settings.Listener.Port) : Texts.Stopped(exit);
    }

    /// <summary>
    /// Stops the server in order, once
    /// </summary>
    public async Task StopAsync()
    {
        await this._stopping.CancelAsync();
        if (this._process is not null)
            await this._process.StopAsync(s_stopTimeout);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Whether <paramref name="address"/> stands for every address of this computer
    /// </summary>
    /// <param name="address">An address</param>
    /// <returns>Whether it does</returns>
    private static bool IsAny(IPAddress address) => address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any);

    #endregion
}
