// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Api.Client;
using LuxHPA.Design.Web.Player;

namespace LuxHPA.Design.Tests;

/// <summary>
/// The choice of the LuxDSP to use, as it is typed
/// </summary>
public sealed class LuxDspChoiceTests
{
    #region Public methods

    /// <summary>
    /// What is typed while the choice is the one found on the network is not an address, and an address not valid cannot be
    /// used
    /// </summary>
    /// <param name="automatic">The one found on the network</param>
    /// <param name="host">The host as typed</param>
    /// <param name="address">The address chosen</param>
    /// <param name="valid">The choice can be used</param>
    [Theory]
    [InlineData(true, "192.168.1.20", null, true)]
    [InlineData(false, "192.168.1.20", "192.168.1.20:8790", true)]
    [InlineData(false, "192.168.1", null, false)]
    [InlineData(false, null, null, false)]
    public void OnlyAValidAddressIsChosen(bool automatic, string? host, string? address, bool valid)
    {
        LuxDspChoice choice = LuxDspChoice.Of(null) with { Automatic = automatic, Host = host };

        Assert.Equal(address, choice.Address?.ToString());
        Assert.Equal(valid, choice.Valid);
    }

    /// <summary>
    /// The address in use comes back as it was
    /// </summary>
    [Fact]
    public void TheAddressInUseComesBack()
    {
        LuxDspAddress address = LuxDspAddress.Create("fd00::20", "9000")!;

        Assert.Equal(address, LuxDspChoice.Of(address).Address);
    }

    #endregion
}
