// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// The kinds of <see cref="LuxMessageBar"/>
/// </summary>
public enum LuxMessageKind
{
    /// <summary>
    /// A piece of information
    /// </summary>
    Info,

    /// <summary>
    /// A success
    /// </summary>
    Success,

    /// <summary>
    /// A warning
    /// </summary>
    Warning,

    /// <summary>
    /// An error
    /// </summary>
    Error,
}
