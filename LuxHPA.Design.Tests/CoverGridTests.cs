// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Geometry;

namespace LuxHPA.Design.Tests;

/// <summary>
/// The grid of the covers in the widths a page gives it
/// </summary>
public sealed class CoverGridTests
{
    #region Public methods

    /// <summary>
    /// A row holds as many covers as fit, and one even in less than a cover
    /// </summary>
    /// <param name="width">The width of the grid</param>
    /// <param name="columns">The covers expected in a row</param>
    [Theory]
    [InlineData(1078, 6)]
    [InlineData(730, 4)]
    [InlineData(524, 3)]
    [InlineData(523, 2)]
    [InlineData(100, 1)]
    public void ARowHoldsAsManyCoversAsFit(double width, int columns)
    {
        Assert.Equal(columns, CoverGrid.Fit(width).Columns);
    }

    /// <summary>
    /// The rows are as far apart as a cover, its two lines and the gap, whatever the covers leave of the width
    /// </summary>
    [Fact]
    public void TheRowsFollowTheCover()
    {
        // Three covers of 170 and two gaps of 16
        Assert.Equal(170 + 9 + 19 + 18 + 22, CoverGrid.Fit(542).RowHeight);
    }

    #endregion
}
