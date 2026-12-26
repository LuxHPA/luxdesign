// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// How a <see cref="Chip"/> is drawn
/// </summary>
public enum ChipState
{
    /// <summary>
    /// Lit: filled with the accent, with its glow
    /// </summary>
    On,

    /// <summary>
    /// At rest: outlined in text.1 on the background of the page, no light comes out of it
    /// </summary>
    Idle,

    /// <summary>
    /// Failed: outlined with a dashed error line, empty
    /// </summary>
    Dead,

    /// <summary>
    /// Nothing to light it, as a player without a track: outlined in the colour of the thread
    /// </summary>
    Off,

    /// <summary>
    /// Waiting for the server: outlined in the warning colour
    /// </summary>
    Waiting,

    /// <summary>
    /// The current destination, dug into the ribbon of the stem: the background of the page, its pins in on-ribbon
    /// </summary>
    Nav,
}
