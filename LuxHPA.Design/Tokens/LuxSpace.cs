// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Tokens;

/// <summary>
/// The spacing scale of the design system, in dp or CSS px: every distance is one of its steps, named by its value
/// </summary>
public static class LuxSpace
{
    #region Constants

    /// <summary>
    /// 2
    /// </summary>
    public const double Space2 = 2;

    /// <summary>
    /// 4
    /// </summary>
    public const double Space4 = 4;

    /// <summary>
    /// 8
    /// </summary>
    public const double Space8 = 8;

    /// <summary>
    /// 12
    /// </summary>
    public const double Space12 = 12;

    /// <summary>
    /// 14
    /// </summary>
    public const double Space14 = 14;

    /// <summary>
    /// 16
    /// </summary>
    public const double Space16 = 16;

    /// <summary>
    /// 20
    /// </summary>
    public const double Space20 = 20;

    /// <summary>
    /// 24
    /// </summary>
    public const double Space24 = 24;

    /// <summary>
    /// 28
    /// </summary>
    public const double Space28 = 28;

    /// <summary>
    /// 36
    /// </summary>
    public const double Space36 = 36;

    #endregion

    #region Static fields

    /// <summary>
    /// Every step, from the smallest
    /// </summary>
    public static readonly IReadOnlyList<double> Scale = [Space2, Space4, Space8, Space12, Space14, Space16, Space20, Space24, Space28, Space36];

    #endregion
}
