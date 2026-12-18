// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Tokens;

/// <summary>
/// A motion token of the design system
/// </summary>
/// <param name="Name">The name of the design system, such as <c>motion.press</c></param>
/// <param name="Duration">How long the motion lasts</param>
/// <param name="Curve">The easing of the motion</param>
/// <param name="GlowDelay">How long after the start the glow follows, when it has its own delay</param>
public sealed record LuxTransition(string Name, TimeSpan Duration, LuxCurve Curve, TimeSpan GlowDelay = default);
