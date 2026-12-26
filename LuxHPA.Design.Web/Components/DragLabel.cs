// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// What follows the pointer while items are dragged
/// </summary>
/// <param name="Title">The title of the item the drag started from</param>
/// <param name="Line">The line under it: whose it is, or how many are dragged</param>
/// <param name="Images">The addresses of the image of the item and, behind it, of another one dragged</param>
public sealed record DragLabel(string Title, string Line, IReadOnlyList<string> Images);
