namespace LuxHPA.Design.Tokens;

/// <summary>
/// A cubic Bézier easing curve from (0,0) to (1,1), by its two control points
/// </summary>
/// <param name="X1">The abscissa of the first control point</param>
/// <param name="Y1">The ordinate of the first control point</param>
/// <param name="X2">The abscissa of the second control point</param>
/// <param name="Y2">The ordinate of the second control point</param>
public sealed record LuxCurve(double X1, double Y1, double X2, double Y2);
