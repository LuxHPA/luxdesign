// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Icons;

/// <summary>
/// An icon of the design system: an original Lucide icon, drawn with its stroke or filled
/// </summary>
/// <param name="Lucide">The name of the icon in the Lucide release, such as <c>house</c></param>
/// <param name="Filled">The icon is filled as well as stroked</param>
public sealed record LuxIcon(string Lucide, bool Filled = false)
{
    #region Public methods

    /// <summary>
    /// The original SVG file of the icon, from the Lucide release
    /// </summary>
    /// <returns>The text of the SVG file</returns>
    public string ReadSvg()
    {
        using Stream stream = typeof(LuxIcon).Assembly.GetManifestResourceStream($"lucide/{this.Lucide}.svg")
            ?? throw new InvalidOperationException($"The Lucide icon {this.Lucide} is not in the library");
        using StreamReader reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    #endregion
}
