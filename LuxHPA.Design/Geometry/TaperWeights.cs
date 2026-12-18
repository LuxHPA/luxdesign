// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Tokens;

namespace LuxHPA.Design.Geometry;

/// <summary>
/// The tapered title: every letter has its own weight, from <see cref="First"/> on the first letter to
/// <see cref="Last"/> on the last, linearly; spaces count as letters
/// </summary>
public static class TaperWeights
{
    #region Constants

    /// <summary>
    /// The weight of the first letter
    /// </summary>
    public const int First = 720;

    /// <summary>
    /// The weight of the last letter, and of the ellipsis of a title that does not fit
    /// </summary>
    public const int Last = 160;

    #endregion

    #region Static fields

    /// <summary>
    /// The sizes a title steps down through, from the first, when it does not fit on one line; past the last it
    /// ends with an ellipsis
    /// </summary>
    public static readonly IReadOnlyList<LuxTypeStyle> Steps = [LuxType.Display, LuxType.DisplayMd, LuxType.DisplaySm];

    #endregion

    #region Public methods

    /// <summary>
    /// The weight of a letter of a title
    /// </summary>
    /// <param name="index">The position of the letter, from 0</param>
    /// <param name="count">The number of letters of the title, spaces included</param>
    /// <returns>The weight of the letter, from <see cref="First"/> to <see cref="Last"/></returns>
    public static double Weight(int index, int count) =>
        count <= 1 ? First : First + (Last - First) * (double)index / (count - 1);

    #endregion
}
