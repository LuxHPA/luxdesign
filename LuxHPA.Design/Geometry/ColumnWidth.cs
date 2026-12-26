// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Tokens;

namespace LuxHPA.Design.Geometry;

/// <summary>
/// The width a column of a table asks for
/// </summary>
/// <param name="Share">The share of the table a column of text takes, from 0 to 1; 0 takes what the others leave</param>
/// <param name="Fixed">The width of a column that keeps it, as the one of the times; 0 for a column of text</param>
/// <param name="Rank">When the column goes in a narrow table: the highest first, and 0 stays</param>
public readonly record struct ColumnWidth(double Share, double Fixed = 0, int Rank = 0)
{
    #region Public methods

    /// <summary>
    /// The widths of the columns in a table: those of text have at least <see cref="LuxSizes.TableColumnMin"/>, and where
    /// they do not fit the least important go, leaving their room to the others
    /// </summary>
    /// <param name="columns">The columns</param>
    /// <param name="width">The width of the table, in CSS px</param>
    /// <param name="taken">What the mark, the grip and the ⋮ take of it</param>
    /// <returns>The width of each column, 0 for one that goes</returns>
    public static IReadOnlyList<double> Fit(IReadOnlyList<ColumnWidth> columns, double width, double taken)
    {
        double[] widths = new double[columns.Count];
        List<int> shown = Enumerable.Range(0, columns.Count).ToList();

        while (true)
        {
            List<int> texts = shown.Where(index => columns[index].Fixed == 0).ToList();
            double room = width - taken - shown.Sum(index => columns[index].Fixed);
            double shares = texts.Sum(index => columns[index].Share);
            int rests = texts.Count(index => columns[index].Share == 0);
            // Without a column that takes the rest, the shares divide all the room there is
            double whole = rests > 0 ? width : room / shares;
            int leaving = shown.MaxBy(index => columns[index].Rank);

            Array.Clear(widths);
            foreach (int index in shown)
                widths[index] = columns[index] switch
                {
                    { Fixed: > 0 } column => column.Fixed,
                    { Share: > 0 } column => column.Share * whole,
                    _ => (room - shares * width) / rests,
                };
            if (columns[leaving].Rank == 0 || texts.All(index => widths[index] >= LuxSizes.TableColumnMin))
            {
                // Whole pixels leave no seam between the grounds of two columns; the last text takes what they round off
                foreach (int index in texts)
                    widths[index] = Math.Round(widths[index]);
                widths[texts[^1]] += width - taken - widths.Sum();
                return widths;
            }
            shown.Remove(leaving);
        }
    }

    #endregion
}
