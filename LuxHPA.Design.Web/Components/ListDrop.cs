// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Lists;

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// Items dragged out of their list and dropped on something else
/// </summary>
/// <param name="Target">What they are dropped on, as it names itself: <see cref="DropRow.Target"/>, <see cref="TrackBar.Drop"/></param>
/// <param name="Items">The items, by their place in the list</param>
public sealed record ListDrop(string Target, ListSelection Items);
