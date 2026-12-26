// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Api;

namespace LuxHPA.Design.Web.Player;

/// <summary>
/// The name an interface shows for a player
/// </summary>
public static class PlayerNames
{
    #region Public methods

    /// <summary>
    /// The name of a connected player: the one it declares, else the one of its host, else its id
    /// </summary>
    /// <param name="player">The player</param>
    /// <returns>The name</returns>
    public static string DisplayName(this PlayerStatus player)
    {
        string? name = string.IsNullOrEmpty(player.Name) ? player.HostName : player.Name;
        return string.IsNullOrEmpty(name) ? player.Id : name;
    }

    #endregion
}
