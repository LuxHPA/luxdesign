// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Tokens;

namespace LuxHPA.Design.Geometry;

/// <summary>
/// The grid of the covers in a width of the desktop: as many columns as fit, each at least
/// <see cref="LuxSizes.GridCellMinTablet"/> wide, and rows of the same height, a cover with its two lines of text and the
/// gap to the next row
/// </summary>
/// <param name="Columns">The covers in a row, at least one</param>
/// <param name="RowHeight">The distance between two rows</param>
public readonly record struct CoverGrid(int Columns, double RowHeight)
{
    #region Public methods

    /// <summary>
    /// The grid that fits a width
    /// </summary>
    /// <param name="width">The width of the grid, in CSS px</param>
    /// <returns>The grid</returns>
    public static CoverGrid Fit(double width)
    {
        const double gap = LuxSizes.GridGapXTablet;
        int columns = Math.Max(1, (int)((width + gap) / (LuxSizes.GridCellMinTablet + gap)));
        double cover = (width - (columns - 1) * gap) / columns;

        return new CoverGrid(columns, cover + LuxSizes.CellTitleGap + LuxType.Item.LineHeight + LuxType.Secondary.LineHeight + LuxSizes.GridGapYTablet);
    }

    #endregion
}
