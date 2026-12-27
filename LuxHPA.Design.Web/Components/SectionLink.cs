// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// A link that is current also in the pages of some sections, whatever its own address
/// </summary>
public sealed class SectionLink : NavLink
{
    #region Protected methods

    /// <inheritdoc/>
    protected override bool ShouldMatch(string uriAbsolute) =>
        base.ShouldMatch(uriAbsolute) || this.Sections.Contains(this.Navigation.ToBaseRelativePath(uriAbsolute).Split('/', '?', '#')[0]);

    #endregion

    #region Properties

    /// <summary>
    /// The first parts of the addresses of those pages
    /// </summary>
    [Parameter]
    public IReadOnlyCollection<string> Sections { get; set; } = [];

    /// <summary>
    /// Gives the addresses relative to the base of the interface
    /// </summary>
    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    #endregion
}
