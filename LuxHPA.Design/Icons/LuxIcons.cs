// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Icons;

/// <summary>
/// The icons in use in the apps and the interfaces of the products, by the function they show. Lucide on a 24 grid, stroke
/// <see cref="Tokens.LuxShape.StrokeIcon"/>, round caps and joins; only play, pause, previous, next and the selected
/// favourite are filled
/// </summary>
public static class LuxIcons
{
    #region Static fields

    /// <summary>
    /// Home
    /// </summary>
    public static readonly LuxIcon Home = new LuxIcon("house");

    /// <summary>
    /// The library
    /// </summary>
    public static readonly LuxIcon Library = new LuxIcon("library");

    /// <summary>
    /// Search
    /// </summary>
    public static readonly LuxIcon Search = new LuxIcon("search");

    /// <summary>
    /// The pages of LuxDSP in the app
    /// </summary>
    public static readonly LuxIcon Dsp = new LuxIcon("cpu");

    /// <summary>
    /// The settings of the app, the options of LuxDSP
    /// </summary>
    public static readonly LuxIcon Settings = new LuxIcon("settings");

    /// <summary>
    /// Play
    /// </summary>
    public static readonly LuxIcon Play = new LuxIcon("play", Filled: true);

    /// <summary>
    /// Pause
    /// </summary>
    public static readonly LuxIcon Pause = new LuxIcon("pause", Filled: true);

    /// <summary>
    /// The previous track
    /// </summary>
    public static readonly LuxIcon Previous = new LuxIcon("skip-back", Filled: true);

    /// <summary>
    /// The next track
    /// </summary>
    public static readonly LuxIcon Next = new LuxIcon("skip-forward", Filled: true);

    /// <summary>
    /// Shuffle
    /// </summary>
    public static readonly LuxIcon Shuffle = new LuxIcon("shuffle");

    /// <summary>
    /// Repeat the queue
    /// </summary>
    public static readonly LuxIcon Repeat = new LuxIcon("repeat");

    /// <summary>
    /// Repeat the track
    /// </summary>
    public static readonly LuxIcon RepeatOne = new LuxIcon("repeat-1");

    /// <summary>
    /// The queue
    /// </summary>
    public static readonly LuxIcon Queue = new LuxIcon("list-music");

    /// <summary>
    /// A favourite that is not selected
    /// </summary>
    public static readonly LuxIcon Favorite = new LuxIcon("heart");

    /// <summary>
    /// A selected favourite
    /// </summary>
    public static readonly LuxIcon FavoriteSelected = new LuxIcon("heart", Filled: true);

    /// <summary>
    /// The volume
    /// </summary>
    public static readonly LuxIcon Volume = new LuxIcon("volume-2");

    /// <summary>
    /// The volume muted
    /// </summary>
    public static readonly LuxIcon Muted = new LuxIcon("volume-x");

    /// <summary>
    /// Retry, check again
    /// </summary>
    public static readonly LuxIcon Retry = new LuxIcon("refresh-cw");

    /// <summary>
    /// The placeholder of a track or an album: eighth notes, <c>eighth-notes</c>
    /// </summary>
    public static readonly LuxIcon TrackPlaceholder = new LuxIcon("eighth-notes");

    /// <summary>
    /// The placeholder of an artist
    /// </summary>
    public static readonly LuxIcon Artist = new LuxIcon("user");

    /// <summary>
    /// The placeholder of a genre
    /// </summary>
    public static readonly LuxIcon Genre = new LuxIcon("tag");

    /// <summary>
    /// The placeholder of a folder
    /// </summary>
    public static readonly LuxIcon Folder = new LuxIcon("folder");

    /// <summary>
    /// The placeholder of a radio
    /// </summary>
    public static readonly LuxIcon Radio = new LuxIcon("radio");

    /// <summary>
    /// More actions (⋮)
    /// </summary>
    public static readonly LuxIcon More = new LuxIcon("ellipsis-vertical");

    /// <summary>
    /// Back
    /// </summary>
    public static readonly LuxIcon Back = new LuxIcon("arrow-left");

    /// <summary>
    /// Closing the player
    /// </summary>
    public static readonly LuxIcon ClosePlayer = new LuxIcon("chevron-down");

    /// <summary>
    /// A choice that opens its menu
    /// </summary>
    public static readonly LuxIcon Choice = new LuxIcon("chevron-down");

    /// <summary>
    /// A section that expands
    /// </summary>
    public static readonly LuxIcon Expand = new LuxIcon("chevron-down");

    /// <summary>
    /// A row that opens a page
    /// </summary>
    public static readonly LuxIcon OpensPage = new LuxIcon("chevron-right");

    /// <summary>
    /// A row that opens outside the app
    /// </summary>
    public static readonly LuxIcon OpensOutside = new LuxIcon("external-link");

    /// <summary>
    /// The sort order
    /// </summary>
    public static readonly LuxIcon Sort = new LuxIcon("arrow-up-down");

    /// <summary>
    /// A column in ascending order
    /// </summary>
    public static readonly LuxIcon SortedUp = new LuxIcon("arrow-up");

    /// <summary>
    /// A column in descending order
    /// </summary>
    public static readonly LuxIcon SortedDown = new LuxIcon("arrow-down");

    /// <summary>
    /// The handle a row is dragged by
    /// </summary>
    public static readonly LuxIcon Grip = new LuxIcon("grip-vertical");

    /// <summary>
    /// Add
    /// </summary>
    public static readonly LuxIcon Add = new LuxIcon("plus");

    /// <summary>
    /// Increase, such as the volume or the zoom
    /// </summary>
    public static readonly LuxIcon Increase = new LuxIcon("plus");

    /// <summary>
    /// Decrease, such as the volume or the zoom
    /// </summary>
    public static readonly LuxIcon Decrease = new LuxIcon("minus");

    /// <summary>
    /// Clear the text, close
    /// </summary>
    public static readonly LuxIcon Clear = new LuxIcon("x");

    /// <summary>
    /// Delete: a bin, <c>trash</c>
    /// </summary>
    public static readonly LuxIcon Delete = new LuxIcon("trash");

    /// <summary>
    /// Save, in LuxDSP
    /// </summary>
    public static readonly LuxIcon Save = new LuxIcon("save");

    /// <summary>
    /// Confirm, a ticked checkbox
    /// </summary>
    public static readonly LuxIcon Confirm = new LuxIcon("check");

    /// <summary>
    /// Information
    /// </summary>
    public static readonly LuxIcon Info = new LuxIcon("info");

    /// <summary>
    /// A warning: an exclamation point in a triangle, <c>triangle-exclamation-point</c>
    /// </summary>
    public static readonly LuxIcon Warning = new LuxIcon("triangle-exclamation-point");

    /// <summary>
    /// An error: an exclamation point in a circle, <c>circle-exclamation-point</c>
    /// </summary>
    public static readonly LuxIcon Error = new LuxIcon("circle-exclamation-point");

    /// <summary>
    /// The albums of the library
    /// </summary>
    public static readonly LuxIcon Album = new LuxIcon("disc-3");

    /// <summary>
    /// Recently added
    /// </summary>
    public static readonly LuxIcon RecentlyAdded = new LuxIcon("calendar-plus");

    /// <summary>
    /// Recently played: a clock with an arrow turning back, <c>rotate-ccw-clock</c>
    /// </summary>
    public static readonly LuxIcon RecentlyPlayed = new LuxIcon("rotate-ccw-clock");

    /// <summary>
    /// Services and radios
    /// </summary>
    public static readonly LuxIcon Services = new LuxIcon("layout-grid");

    /// <summary>
    /// The playlists
    /// </summary>
    public static readonly LuxIcon Playlist = new LuxIcon("square-library");

    /// <summary>
    /// Play next
    /// </summary>
    public static readonly LuxIcon PlayNext = new LuxIcon("list-start");

    /// <summary>
    /// Add to the queue
    /// </summary>
    public static readonly LuxIcon AddToQueue = new LuxIcon("list-end");

    /// <summary>
    /// Add to a playlist
    /// </summary>
    public static readonly LuxIcon AddToPlaylist = new LuxIcon("list-plus");

    /// <summary>
    /// Start the radio
    /// </summary>
    public static readonly LuxIcon StartRadio = new LuxIcon("radio");

    /// <summary>
    /// Go to the artist
    /// </summary>
    public static readonly LuxIcon GoToArtist = new LuxIcon("user");

    /// <summary>
    /// Go to the album
    /// </summary>
    public static readonly LuxIcon GoToAlbum = new LuxIcon("disc-3");

    /// <summary>
    /// The players of LuxDSP
    /// </summary>
    public static readonly LuxIcon Players = new LuxIcon("speaker");

    /// <summary>
    /// The profiles of LuxDSP
    /// </summary>
    public static readonly LuxIcon Profiles = new LuxIcon("sliders-horizontal");

    /// <summary>
    /// The FIR impulses of LuxDSP
    /// </summary>
    public static readonly LuxIcon Impulses = new LuxIcon("audio-waveform");

    /// <summary>
    /// The diagnostics of LuxDSP
    /// </summary>
    public static readonly LuxIcon Diagnostics = new LuxIcon("square-activity");

    /// <summary>
    /// The language of LuxDSP
    /// </summary>
    public static readonly LuxIcon Language = new LuxIcon("globe");

    /// <summary>
    /// The light theme of LuxDSP
    /// </summary>
    public static readonly LuxIcon ThemeLight = new LuxIcon("sun");

    /// <summary>
    /// The dark theme of LuxDSP
    /// </summary>
    public static readonly LuxIcon ThemeDark = new LuxIcon("moon");

    /// <summary>
    /// Signing out of LuxDSP
    /// </summary>
    public static readonly LuxIcon SignOut = new LuxIcon("log-out");

    /// <summary>
    /// Import a file
    /// </summary>
    public static readonly LuxIcon Import = new LuxIcon("import");

    /// <summary>
    /// Download a file
    /// </summary>
    public static readonly LuxIcon Download = new LuxIcon("download");

    /// <summary>
    /// The zoom of the response graph
    /// </summary>
    public static readonly LuxIcon Zoom = new LuxIcon("zoom-in");

    /// <summary>
    /// Moving the response graph to lower frequencies
    /// </summary>
    public static readonly LuxIcon PanLower = new LuxIcon("arrow-left");

    /// <summary>
    /// Moving the response graph to higher frequencies
    /// </summary>
    public static readonly LuxIcon PanHigher = new LuxIcon("arrow-right");

    /// <summary>
    /// The signal path of a player
    /// </summary>
    public static readonly LuxIcon SignalPath = new LuxIcon("activity");

    /// <summary>
    /// Opening the remote sign-in again
    /// </summary>
    public static readonly LuxIcon Unlock = new LuxIcon("lock-open");

    /// <summary>
    /// The rate of a profile
    /// </summary>
    public static readonly LuxIcon Rate = new LuxIcon("gauge");

    /// <summary>
    /// Edit
    /// </summary>
    public static readonly LuxIcon Edit = new LuxIcon("pencil");

    /// <summary>
    /// The log of a player
    /// </summary>
    public static readonly LuxIcon Log = new LuxIcon("file-text");

    /// <summary>
    /// Reset
    /// </summary>
    public static readonly LuxIcon Reset = new LuxIcon("rotate-ccw");

    /// <summary>
    /// One step up in a number field
    /// </summary>
    public static readonly LuxIcon StepUp = new LuxIcon("chevron-up");

    /// <summary>
    /// One step down in a number field
    /// </summary>
    public static readonly LuxIcon StepDown = new LuxIcon("chevron-down");

    /// <summary>
    /// Restart and shut down
    /// </summary>
    public static readonly LuxIcon Power = new LuxIcon("power");

    /// <summary>
    /// Every icon in use, a function each
    /// </summary>
    public static readonly IReadOnlyList<LuxIcon> All =
    [
        Home, Library, Search, Dsp, Settings, Play, Pause, Previous, Next, Shuffle, Repeat, RepeatOne, Queue, Favorite,
        FavoriteSelected, Volume, Muted, Retry, TrackPlaceholder, Artist, Genre, Folder, Radio, More, Back, ClosePlayer,
        Choice, Expand, OpensPage, OpensOutside, Sort, Add, Increase, Decrease, Clear, Delete, Save, Confirm, Info,
        Warning, Error, Album, RecentlyAdded, RecentlyPlayed, Services, Playlist, PlayNext, AddToQueue, AddToPlaylist,
        StartRadio, GoToArtist, GoToAlbum, Players, Profiles, Impulses, Diagnostics, Language, ThemeLight, ThemeDark,
        SignOut, Import, Download, Zoom, PanLower, PanHigher, SignalPath, Unlock, Rate, Edit, Log, Reset, StepUp,
        StepDown, Power, SortedUp, SortedDown, Grip,
    ];

    #endregion
}
