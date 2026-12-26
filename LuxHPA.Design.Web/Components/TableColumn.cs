// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Geometry;
using LuxHPA.Design.Tokens;
using Microsoft.AspNetCore.Components;

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// A column of a <see cref="LuxTable{TItem}"/>
/// </summary>
/// <param name="Title">Its heading</param>
/// <param name="Cell">What it shows of an item, on one line; a link in it is left out of the Tab order, as the rows are walked with the arrows</param>
/// <typeparam name="TItem">The items</typeparam>
public sealed record TableColumn<TItem>(string Title, RenderFragment<TItem> Cell)
{
    #region Properties

    /// <summary>
    /// The share of the table it takes, from 0 to 1; one without takes what the others leave
    /// </summary>
    public double Share { get; init; }

    /// <summary>
    /// It shows a value, as a time: in the font of the values, at the end of a column of its own width
    /// </summary>
    public bool Value { get; init; }

    /// <summary>
    /// When it goes in a narrow table: the highest first, and 0 stays
    /// </summary>
    public int Rank { get; init; }

    /// <summary>
    /// The name of its order, when the list has it: its heading sorts the table
    /// </summary>
    public string? Order { get; init; }

    /// <summary>
    /// The width it asks for
    /// </summary>
    internal ColumnWidth Width => new ColumnWidth(this.Share, this.Value ? LuxSizes.TableValue : 0, this.Rank);

    #endregion
}
