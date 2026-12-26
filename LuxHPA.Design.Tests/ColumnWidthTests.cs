// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Geometry;

namespace LuxHPA.Design.Tests;

/// <summary>
/// The columns of a table in the widths a page gives it: title, artist, album and time
/// </summary>
public sealed class ColumnWidthTests
{
    #region Fields

    /// <summary>
    /// The columns, the album first to go and then the artist
    /// </summary>
    private static readonly ColumnWidth[] s_columns = [new ColumnWidth(0.36), new ColumnWidth(0.24, Rank: 1), new ColumnWidth(0, Rank: 2), new ColumnWidth(0, 84)];

    #endregion

    #region Public methods

    /// <summary>
    /// The columns fill the table, and in a narrow one the least important goes first
    /// </summary>
    /// <param name="width">The width of the table</param>
    /// <param name="shown">How many columns are shown</param>
    [Theory]
    [InlineData(1120, 4)]
    [InlineData(700, 3)]
    [InlineData(400, 2)]
    [InlineData(200, 2)]
    public void TheLeastImportantColumnsGoFirst(double width, int shown)
    {
        IReadOnlyList<double> widths = ColumnWidth.Fit(s_columns, width, 66);

        Assert.Equal(shown, widths.Count(column => column > 0));
        Assert.True(widths[0] > 0 && widths[3] == 84);
        Assert.Equal(shown < 4, widths[2] == 0);
        Assert.Equal(width - 66, widths.Sum(), 6);
    }

    /// <summary>
    /// A share is of the whole table while a column takes the rest
    /// </summary>
    [Fact]
    public void AShareIsOfTheWholeTable()
    {
        IReadOnlyList<double> widths = ColumnWidth.Fit(s_columns, 1000, 66);

        Assert.Equal(360, widths[0], 6);
        Assert.Equal(240, widths[1], 6);
        Assert.Equal(250, widths[2], 6);
    }

    /// <summary>
    /// The columns start on whole pixels
    /// </summary>
    [Fact]
    public void ColumnsStartOnWholePixels()
    {
        IReadOnlyList<double> widths = ColumnWidth.Fit(s_columns, 1117, 66);

        Assert.All(widths, width => Assert.Equal(Math.Round(width), width));
        Assert.Equal(1117 - 66, widths.Sum());
    }

    #endregion
}
