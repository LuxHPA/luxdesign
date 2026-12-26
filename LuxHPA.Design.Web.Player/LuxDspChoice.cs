// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Api.Client;

namespace LuxHPA.Design.Web.Player;

/// <summary>
/// Which LuxDSP to use, as a form holds it: the one found on the network, or the one at an address as typed
/// </summary>
/// <param name="Automatic">The one found on the network</param>
/// <param name="Host">The host as typed</param>
/// <param name="Port">The port as typed</param>
public sealed record LuxDspChoice(bool Automatic, string? Host, string? Port)
{
    #region Public methods

    /// <summary>
    /// The choice in force, with the port of LuxDSP ready while there is no address
    /// </summary>
    /// <param name="address">The address in use; <see langword="null"/> for the one found on the network</param>
    /// <returns>The choice</returns>
    public static LuxDspChoice Of(LuxDspAddress? address) =>
        new LuxDspChoice(address is null, address?.Host, (address?.Port ?? LuxDspAddress.DefaultPort).ToString());

    #endregion

    #region Properties

    /// <summary>
    /// The address chosen; <see langword="null"/> for the one found on the network, and while what is typed is not valid
    /// </summary>
    public LuxDspAddress? Address => this.Automatic ? null : LuxDspAddress.Create(this.Host, this.Port);

    /// <summary>
    /// The choice can be used
    /// </summary>
    public bool Valid => this.Automatic || this.Address is not null;

    #endregion
}
