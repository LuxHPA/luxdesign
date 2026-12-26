// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// The order of a table
/// </summary>
/// <param name="Column">The column it follows, as <see cref="TableColumn{TItem}.Order"/> names it</param>
/// <param name="Descending">From the last to the first</param>
public sealed record TableOrder(string Column, bool Descending = false);
