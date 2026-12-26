// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Web.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;

namespace LuxHPA.Design.Tests;

/// <summary>
/// The requests a server of the home takes, decided on the address of the connection and on the headers of a proxy
/// </summary>
public sealed class HomeGateTests
{
    #region Public methods

    /// <summary>
    /// The home network passes, also as an IPv4-mapped address; a public address and a connection without an address are
    /// refused
    /// </summary>
    /// <param name="peer">The address of the connection, or <see langword="null"/> for none</param>
    /// <param name="passes">Whether the request passes</param>
    [Theory]
    [InlineData("192.168.1.20", true)]
    [InlineData("::ffff:192.168.1.20", true)]
    [InlineData("10.8.0.2", true)]
    [InlineData("172.16.4.1", true)]
    [InlineData("127.0.0.1", true)]
    [InlineData("::1", true)]
    [InlineData("fe80::1%3", true)]
    [InlineData("fd00::5", true)]
    [InlineData("8.8.8.8", false)]
    [InlineData("::ffff:8.8.8.8", false)]
    [InlineData("172.32.0.1", false)]
    [InlineData("100.64.0.1", false)]
    [InlineData("2001:4860:4860::8888", false)]
    [InlineData(null, false)]
    public Task OnlyTheHomeNetworkPasses(string? peer, bool passes) => CheckAsync(Context(peer), passes);

    /// <summary>
    /// A request that passed through a proxy is refused, also from the home network
    /// </summary>
    /// <param name="header">The header of the proxy</param>
    [Theory]
    [InlineData("X-Forwarded-For")]
    [InlineData("x-forwarded-proto")]
    [InlineData("Forwarded")]
    public Task AProxiedRequestIsRefused(string header)
    {
        DefaultHttpContext context = Context("192.168.1.20");
        context.Request.Headers[header] = "192.168.1.30";
        return CheckAsync(context, false);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// A request from <paramref name="peer"/>
    /// </summary>
    /// <param name="peer">The address of the connection, or <see langword="null"/> for none</param>
    /// <returns>The request</returns>
    private static DefaultHttpContext Context(string? peer)
    {
        DefaultHttpContext context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = peer is null ? null : IPAddress.Parse(peer);
        return context;
    }

    /// <summary>
    /// Runs the gate on <paramref name="context"/> and checks that it passes the request on, or answers 403
    /// </summary>
    /// <param name="context">The request</param>
    /// <param name="passes">Whether the request passes</param>
    private static async Task CheckAsync(DefaultHttpContext context, bool passes)
    {
        bool passed = false;
        HomeGate gate = new HomeGate(
            _ => { passed = true; return Task.CompletedTask; },
            new LocalNetworks(),
            NullLogger<HomeGate>.Instance);

        await gate.InvokeAsync(context);

        Assert.Equal(passes, passed);
        Assert.Equal(passes ? StatusCodes.Status200OK : StatusCodes.Status403Forbidden, context.Response.StatusCode);
    }

    #endregion
}
