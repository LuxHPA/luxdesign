// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// What a <see cref="TrackBar"/> can show and command
/// </summary>
public enum TrackBarState
{
    /// <summary>
    /// A track, playing or paused, with its commands
    /// </summary>
    Ready,

    /// <summary>
    /// No track: the thread reaches a tile that is off
    /// </summary>
    Empty,

    /// <summary>
    /// The link to the server is being restored: the last state stays in view and the commands stand still
    /// </summary>
    Reconnecting,

    /// <summary>
    /// The server cannot be reached: the thread reaches a dead tile, without commands
    /// </summary>
    Unreachable,
}
