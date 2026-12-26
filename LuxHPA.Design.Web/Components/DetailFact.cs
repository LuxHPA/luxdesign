// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Web.Components;

/// <summary>
/// A fact of a <see cref="DetailHeader"/>, as the year or the number of tracks
/// </summary>
/// <param name="Text">The fact</param>
/// <param name="Technical">The fact is a duration or a format, in Geist Mono</param>
public sealed record DetailFact(string Text, bool Technical = false);
