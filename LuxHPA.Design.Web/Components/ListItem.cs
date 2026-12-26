// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// An item of a list with its place in it
/// </summary>
/// <param name="Index">The index in the list</param>
/// <param name="Item">The item</param>
/// <typeparam name="TItem">The items</typeparam>
public readonly record struct ListItem<TItem>(int Index, TItem Item);
