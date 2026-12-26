// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Globalization;

namespace LuxHPA.Design.Web.Services;

/// <summary>
/// The sizes in bytes as the pages write them, in the culture of the page
/// </summary>
public static class ByteSizes
{
    #region Static fields

    /// <summary>
    /// The decimal units of a size, the smallest first
    /// </summary>
    private static readonly string[] s_units = ["B", "kB", "MB", "GB", "TB", "PB"];

    /// <summary>
    /// The binary units of a size, the smallest first
    /// </summary>
    private static readonly string[] s_binaryUnits = ["B", "KiB", "MiB", "GiB", "TiB", "PiB"];

    #endregion

    #region Public methods

    /// <summary>
    /// A size in the largest decimal unit that keeps it at 1 or more, as the makers label their disks
    /// </summary>
    /// <param name="bytes">The size</param>
    /// <param name="format">The format of the number from the megabyte up</param>
    /// <param name="smallFormat">The format of the number of bytes and kilobytes</param>
    /// <returns>The size, as <c>3.4 GB</c></returns>
    public static string Decimal(long bytes, string format, string smallFormat) => Scaled(bytes, 1000, s_units, format, smallFormat);

    /// <summary>
    /// A size in the largest binary unit that keeps it at 1 or more, as memory is made
    /// </summary>
    /// <param name="bytes">The size</param>
    /// <param name="format">The format of the number from the mebibyte up</param>
    /// <param name="smallFormat">The format of the number of bytes and kibibytes</param>
    /// <returns>The size, as <c>3.4 GiB</c></returns>
    public static string Binary(long bytes, string format, string smallFormat) => Scaled(bytes, 1024, s_binaryUnits, format, smallFormat);

    #endregion

    #region Private methods

    /// <summary>
    /// A size in the largest unit that keeps it at 1 or more
    /// </summary>
    /// <param name="bytes">The size</param>
    /// <param name="step">How many of a unit make the next one</param>
    /// <param name="units">The units, the smallest first</param>
    /// <param name="format">The format of the number from the third unit up</param>
    /// <param name="smallFormat">The format of the number of the first two units</param>
    /// <returns>The size with its unit</returns>
    private static string Scaled(long bytes, int step, string[] units, string format, string smallFormat)
    {
        double value = bytes;
        int unit = 0;
        while (value >= step && unit < units.Length - 1)
        {
            value /= step;
            unit++;
        }
        return $"{value.ToString(unit >= 2 ? format : smallFormat, CultureInfo.CurrentCulture)} {units[unit]}";
    }

    #endregion
}
