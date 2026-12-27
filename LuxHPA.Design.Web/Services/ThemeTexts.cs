// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Web.Localization;
using Microsoft.Extensions.Localization;

namespace LuxHPA.Design.Web.Services;

/// <summary>
/// The themes in words
/// </summary>
public static class ThemeTexts
{
    #region Public methods

    /// <summary>
    /// The name of a theme
    /// </summary>
    /// <param name="texts">The texts of the components</param>
    /// <param name="mode">The theme</param>
    /// <returns>The name</returns>
    public static string Theme(this IStringLocalizer<Strings> texts, ThemeMode mode) => texts["theme." + mode.ToString().ToLowerInvariant()];

    #endregion
}
