// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Geometry;

/// <summary>
/// The class of a window, which sets the measures of the frame and the layout of the content
/// </summary>
public enum WindowClass
{
    /// <summary>
    /// A phone held upright: one column
    /// </summary>
    PhonePortrait,

    /// <summary>
    /// A phone held sideways: one wide column
    /// </summary>
    PhoneLandscape,

    /// <summary>
    /// A tablet held upright: one column
    /// </summary>
    TabletPortrait,

    /// <summary>
    /// A tablet held sideways: two panes, master and detail
    /// </summary>
    TabletLandscape,

    /// <summary>
    /// LuxDSP in a window wider than a phone
    /// </summary>
    Desktop,
}
