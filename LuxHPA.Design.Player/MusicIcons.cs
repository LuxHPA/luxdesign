// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Api;
using LuxHPA.Api.Presentation;
using LuxHPA.Design.Icons;

namespace LuxHPA.Design.Player;

/// <summary>
/// The icons of the music of a player, the same in every app
/// </summary>
public static class MusicIcons
{
    #region Public methods

    /// <summary>
    /// The icon of an action on an item
    /// </summary>
    /// <param name="action">The action</param>
    /// <returns>The icon</returns>
    /// <exception cref="ArgumentOutOfRangeException">The action is not one of <see cref="MusicAction"/></exception>
    public static LuxIcon Of(MusicAction action) => action switch
    {
        MusicAction.PlayNow => LuxIcons.Play,
        MusicAction.PlayShuffled => LuxIcons.Shuffle,
        MusicAction.PlayNext => LuxIcons.PlayNext,
        MusicAction.AddToQueue => LuxIcons.AddToQueue,
        MusicAction.StartRadio => LuxIcons.StartRadio,
        MusicAction.AddToPlaylist => LuxIcons.AddToPlaylist,
        MusicAction.GoToAlbum => LuxIcons.GoToAlbum,
        MusicAction.GoToArtist => LuxIcons.GoToArtist,
        MusicAction.Info => LuxIcons.Info,
        MusicAction.Rename => LuxIcons.Edit,
        MusicAction.Delete => LuxIcons.Delete,
        _ => throw new ArgumentOutOfRangeException(nameof(action), action, null),
    };

    /// <summary>
    /// The icon of an item of a catalog without an image
    /// </summary>
    /// <param name="kind">What the item is</param>
    /// <returns>The icon</returns>
    public static LuxIcon Of(CatalogKind kind) => kind switch
    {
        CatalogKind.Folder => LuxIcons.Folder,
        CatalogKind.Station => LuxIcons.Radio,
        _ => LuxIcons.TrackPlaceholder,
    };

    #endregion
}
