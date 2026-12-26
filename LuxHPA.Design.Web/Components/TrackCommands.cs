// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// The commands of the <see cref="TrackBar"/> a player can take or not, by the track and by the music server
/// </summary>
[Flags]
public enum TrackCommands
{
    /// <summary>
    /// None
    /// </summary>
    None = 0,

    /// <summary>
    /// Plays, or pauses
    /// </summary>
    PlayPause = 1,

    /// <summary>
    /// Goes to the previous track
    /// </summary>
    Previous = 2,

    /// <summary>
    /// Goes to the next track
    /// </summary>
    Next = 4,

    /// <summary>
    /// Moves within the track
    /// </summary>
    Seek = 8,

    /// <summary>
    /// Every command
    /// </summary>
    All = PlayPause | Previous | Next | Seek,
}
