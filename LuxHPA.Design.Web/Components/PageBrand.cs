// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// The product the pages belong to, which the layout cascades to the <see cref="PageHeader"/> of its pages
/// </summary>
/// <param name="Name">The name of the product, which the browser tab shows after the title of the page</param>
/// <param name="Home">The address the name above the header leads to, or <see langword="null"/> while the header stands without it</param>
/// <param name="HomeLabel">The name of that link for assistive technologies</param>
public sealed record PageBrand(string Name, string? Home, string HomeLabel);
