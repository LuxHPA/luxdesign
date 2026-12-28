// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// The kinds of <see cref="LuxButton"/>
/// </summary>
public enum LuxButtonAppearance
{
    /// <summary>
    /// The main action: filled with the accent
    /// </summary>
    Primary,

    /// <summary>
    /// A main action that destroys something: filled with the error colour
    /// </summary>
    Danger,

    /// <summary>
    /// A secondary action: text over a hairline
    /// </summary>
    Ghost,

    /// <summary>
    /// A small secondary action, such as «show all»
    /// </summary>
    GhostSmall,

    /// <summary>
    /// A command of the row above a list, as its order: the text alone after its icon
    /// </summary>
    Plain,

    /// <summary>
    /// A secondary action that destroys something: text in the error colour over a hairline
    /// </summary>
    GhostDanger,

    /// <summary>
    /// A secondary action at the end of a card: text inside a border, as high as the main action beside it
    /// </summary>
    Outline,

    /// <summary>
    /// A secondary action at the end of a card that destroys something: text in the error colour inside a border
    /// </summary>
    OutlineDanger,
}
