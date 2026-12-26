// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;
using System.Net;

namespace LuxHPA.Web.Hosting;

/// <summary>
/// The first middleware of a server of the home: it lets through the requests that come straight from the home network
/// and answers 403 to the others, those from a public address and those that passed through a proxy. It reads the
/// address of the connection, before any header can replace it, and covers the pages, the WebSockets and the files alike.
/// A server that takes other requests too derives from it and overrides <see cref="Admit"/>
/// </summary>
public class HomeGate
{
    #region Fields

    /// <summary>
    /// The next middleware
    /// </summary>
    private readonly RequestDelegate _next;

    /// <summary>
    /// The networks that are not public
    /// </summary>
    private readonly LocalNetworks _local;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the middleware
    /// </summary>
    /// <param name="next">The next middleware</param>
    /// <param name="local">The networks that are not public</param>
    /// <param name="logger">The log of the refused requests</param>
    public HomeGate(RequestDelegate next, LocalNetworks local, ILogger<HomeGate> logger)
    {
        this._next = next;
        this._local = local;
        this.Logger = logger;
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Passes the request on, or refuses it
    /// </summary>
    /// <param name="context">The request</param>
    /// <returns>The handling of the request</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        IPAddress? address = context.Features.Get<IHttpConnectionFeature>()?.RemoteIpAddress;
        IPAddress? peer = address is null ? null : LocalNetworks.Canonical(address);
        string? refusal = peer is null ? "no peer address" : this.Admit(context, peer);
        if (refusal is not null)
        {
            this.LogRefusal(refusal, peer?.ToString() ?? "none", context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }
        await this._next(context);
    }

    #endregion

    #region Protected methods

    /// <summary>
    /// Decides whether the request passes: here, when it carries no header of a proxy and its peer is in the home network
    /// </summary>
    /// <param name="context">The request</param>
    /// <param name="peer">The address of the connection, in the form of <see cref="LocalNetworks.Canonical"/></param>
    /// <returns>Why the request is refused, or <see langword="null"/> when it passes</returns>
    protected virtual string? Admit(HttpContext context, IPAddress peer)
    {
        if (context.Request.Headers.Keys.Any(name => name.StartsWith("X-Forwarded-", StringComparison.OrdinalIgnoreCase)
                || name.Equals("Forwarded", StringComparison.OrdinalIgnoreCase)))
            return "proxy headers from a peer that is not a trusted proxy";
        return this._local.Contains(peer) ? null : "public address without the proxy";
    }

    /// <summary>
    /// Logs a refused request
    /// </summary>
    /// <param name="reason">Why the request is refused</param>
    /// <param name="peer">The address of the peer</param>
    /// <param name="path">The path of the request</param>
    protected virtual void LogRefusal(string reason, string peer, PathString path) =>
        this.Logger.LogWarning("request refused: {Reason} peer={Peer} path={Path}", reason, peer, path.Value);

    #endregion

    #region Properties

    /// <summary>
    /// The log of the refused requests
    /// </summary>
    protected ILogger Logger { get; }

    #endregion
}
