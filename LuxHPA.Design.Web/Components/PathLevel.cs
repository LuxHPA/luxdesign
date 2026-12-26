// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// A level above a page, in a <see cref="LevelPath"/>
/// </summary>
/// <param name="Name">The name of the level</param>
/// <param name="Href">The address of its page</param>
public sealed record PathLevel(string Name, string Href);
