// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using LuxHPA.Desktop;
using System.Reflection;

namespace LuxHPA.Tray;

/// <summary>
/// The tray app: an icon in the notification area on Windows and in the menu bar on macOS, no window. It starts the
/// server as a child process, shows its status, opens the interface in the browser and stops the server on Quit
/// </summary>
public sealed class TrayApp : Application
{
    #region Fields

    /// <summary>
    /// The product
    /// </summary>
    private readonly TrayProduct _product;

    /// <summary>
    /// The environment and the addresses of the server
    /// </summary>
    private readonly ServerSettings _settings;

    /// <summary>
    /// The server
    /// </summary>
    private readonly DesktopServer _server;

    /// <summary>
    /// The status line of the menu
    /// </summary>
    private readonly NativeMenuItem _status = new NativeMenuItem { IsEnabled = false };

    /// <summary>
    /// Whether the user chose Quit
    /// </summary>
    private bool _quitting;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the app for the server described by <paramref name="settings"/>
    /// </summary>
    /// <param name="product">The product</param>
    /// <param name="settings">The environment and the addresses of the server</param>
    public TrayApp(TrayProduct product, ServerSettings settings)
    {
        this._product = product;
        this._settings = settings;
        this._server = new DesktopServer(product, settings);
        this.Name = product.Name;
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Loads the theme: on Windows the menu of the icon is an Avalonia window, whose items have no look without one
    /// </summary>
    public override void Initialize() =>
        this.Styles.Add(new FluentTheme());

    /// <summary>
    /// Builds the icon and its menu, then starts the server
    /// </summary>
    public override void OnFrameworkInitializationCompleted()
    {
        // The app runs only with the desktop lifetime that Program starts
        if (this.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
            throw new InvalidOperationException("the tray app needs the classic desktop lifetime");
        this._status.Header = Texts.Starting;
        NativeMenuItem open = new NativeMenuItem(Texts.Open(this._product.Name));
        open.Click += (_, _) => DesktopApp.OpenInBrowser(this._settings.AdminUrl);
        NativeMenuItem version = new NativeMenuItem(Texts.Version(
            Assembly.GetEntryAssembly()!.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion))
        {
            IsEnabled = false,
        };
        NativeMenuItem quit = new NativeMenuItem(Texts.Quit);
        quit.Click += async (_, _) => await this.QuitAsync(desktop);

        // On macOS the icon is a template: the menu bar draws it in its own colors
        TrayIcon tray = new TrayIcon
        {
            Icon = new WindowIcon(AssetLoader.Open(DesktopApp.Asset(OperatingSystem.IsMacOS() ? "Assets/tray-macos.png" : "Assets/app-windows.ico"))),
            ToolTipText = this._product.Name,
            Menu = [this._status, open, new NativeMenuItemSeparator(), version, new NativeMenuItemSeparator(), quit],
        };
        MacOSProperties.SetIsTemplateIcon(tray, true);
        // On Windows the left click opens the interface and the right click the menu; on macOS a click opens the menu
        if (OperatingSystem.IsWindows())
            tray.Clicked += (_, _) => DesktopApp.OpenInBrowser(this._settings.AdminUrl);
        TrayIcon.SetIcons(this, [tray]);

        // Opening the app again while it runs, which macOS turns into a reopen of this one, opens the interface
        IActivatableLifetime? activation = this.TryGetFeature<IActivatableLifetime>();
        if (activation is not null)
        {
            activation.Activated += (_, activated) =>
            {
                if (activated.Kind == ActivationKind.Reopen)
                    DesktopApp.OpenInBrowser(this._settings.AdminUrl);
            };
        }

        _ = this.WatchAsync();
        base.OnFrameworkInitializationCompleted();
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Shows the status of the server: its health while it runs, then why it stopped
    /// </summary>
    private async Task WatchAsync()
    {
        string? stopped = await this._server.RunAsync(answer => this.SetStatus(this._product.Limit?.Invoke(answer) ?? Texts.Running));
        if (stopped is not null)
            this.SetStatus(stopped);
    }

    /// <summary>
    /// Shows <paramref name="text"/> in the status line
    /// </summary>
    /// <param name="text">The status</param>
    private void SetStatus(string text) =>
        Dispatcher.UIThread.Post(() => this._status.Header = text);

    /// <summary>
    /// Stops the server in order and closes the app
    /// </summary>
    /// <param name="desktop">The lifetime of the app</param>
    private async Task QuitAsync(IClassicDesktopStyleApplicationLifetime desktop)
    {
        if (this._quitting)
            return;
        this._quitting = true;
        this._status.Header = Texts.Stopping;
        await this._server.StopAsync();
        desktop.Shutdown();
    }

    #endregion
}
