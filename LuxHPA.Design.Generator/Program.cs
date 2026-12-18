// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Icons;
using LuxHPA.Design.Tokens;
using System.Globalization;
using System.Text;
using System.Xml.Linq;
using static System.FormattableString;

namespace LuxHPA.Design.Generator;

/// <summary>
/// Writes the Android resources of the design system into a folder of resources: the colours Android draws with
/// in <c>values</c> and <c>values-night</c>, the motion of a page in <c>values</c> and <c>interpolator</c>, and a
/// vector drawable for each icon in use in <c>drawable</c>
/// </summary>
internal static class Program
{
    #region Constants

    /// <summary>
    /// The colour of the drawables, tinted where they are shown
    /// </summary>
    private const string DrawableColor = "#FFFFFFFF";

    /// <summary>
    /// The side of the grid of the Lucide icons, and of the drawables in dp
    /// </summary>
    private const int IconGrid = 24;

    /// <summary>
    /// The first line of every resource file
    /// </summary>
    private const string XmlDeclaration = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n";

    /// <summary>
    /// The opacity of an icon drawn off, for the screens that draw every icon in one colour, such as Android Auto
    /// </summary>
    private const double OffAlpha = 0.3;

    #endregion

    #region Static fields

    /// <summary>
    /// The colours Android draws with itself: the window, the system bars, the splash screen and the system dialogs
    /// </summary>
    private static readonly IReadOnlyList<LuxColor> s_androidColors =
    [
        LuxColors.SurfaceBg, LuxColors.Surface1, LuxColors.Surface2, LuxColors.Text1, LuxColors.Text2, LuxColors.Line,
        LuxColors.Rule, LuxColors.Accent, LuxColors.OnAccent, LuxColors.Error,
    ];

    /// <summary>
    /// The icons that also have a drawable of their off state, named with <c>_off</c>: the toggles of Android Auto,
    /// which draws every icon in one colour, so the off state carries its own transparency
    /// </summary>
    private static readonly IReadOnlyList<LuxIcon> s_offIcons = [LuxIcons.Shuffle, LuxIcons.Repeat];

    /// <summary>
    /// The namespace of the SVG elements
    /// </summary>
    private static readonly XNamespace s_svg = "http://www.w3.org/2000/svg";

    /// <summary>
    /// The namespace of the Android attributes
    /// </summary>
    private static readonly XNamespace s_android = "http://schemas.android.com/apk/res/android";

    #endregion

    #region Private methods

    /// <summary>
    /// Writes the resources into the folder given as the only argument
    /// </summary>
    /// <param name="args">The folder of the resources</param>
    /// <returns>0 once the resources are written, 2 without the folder</returns>
    private static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("usage: LuxHPA.Design.Generator <resource folder>");
            return 2;
        }

        string resources = args[0];
        WriteColors(Path.Combine(resources, "values"), dark: false);
        WriteColors(Path.Combine(resources, "values-night"), dark: true);
        WritePageMotion(resources);

        string drawables = Path.Combine(resources, "drawable");
        Directory.CreateDirectory(drawables);
        // A drawable is named lux_ and the Lucide name, with _filled for a filled icon
        foreach (LuxIcon icon in LuxIcons.All.Distinct())
            File.WriteAllText(Path.Combine(drawables, $"lux_{icon.Lucide.Replace('-', '_')}{(icon.Filled ? "_filled" : string.Empty)}.xml"), XmlDeclaration + Drawable(icon, 1));
        foreach (LuxIcon icon in s_offIcons)
            File.WriteAllText(Path.Combine(drawables, $"lux_{icon.Lucide.Replace('-', '_')}_off.xml"), XmlDeclaration + Drawable(icon, OffAlpha));
        return 0;
    }

    /// <summary>
    /// Writes <c>lux_colors.xml</c> with the colours of one theme
    /// </summary>
    /// <param name="folder">The values folder of the theme</param>
    /// <param name="dark">The values of the dark theme, otherwise those of the light one</param>
    private static void WriteColors(string folder, bool dark)
    {
        Directory.CreateDirectory(folder);
        XElement colors = new XElement("resources",
            s_androidColors.Select(color => new XElement("color",
                new XAttribute("name", "lux_" + color.Name.Replace('.', '_').Replace('-', '_')),
                "#" + (dark ? color.Dark : color.Light).ToString("X8", CultureInfo.InvariantCulture))));
        File.WriteAllText(Path.Combine(folder, "lux_colors.xml"), XmlDeclaration + colors);
    }

    /// <summary>
    /// Writes the motion of a page entering or leaving, for the animations of the navigation between pages: its
    /// duration and its offset in <c>values/lux_motion.xml</c>, its curve in <c>interpolator/lux_motion_page.xml</c>
    /// </summary>
    /// <param name="resources">The folder of the resources</param>
    private static void WritePageMotion(string resources)
    {
        string interpolators = Path.Combine(resources, "interpolator");
        LuxCurve curve = LuxMotion.Page.Curve;
        XElement motion = new XElement("resources",
            new XElement("integer", new XAttribute("name", "lux_motion_page"), (int)LuxMotion.Page.Duration.TotalMilliseconds),
            new XElement("dimen", new XAttribute("name", "lux_motion_page_offset"), Invariant($"{LuxMotion.PageOffset}dp")));
        XElement interpolator = new XElement("pathInterpolator",
            new XAttribute(XNamespace.Xmlns + "android", s_android),
            new XAttribute(s_android + "controlX1", curve.X1.ToString(CultureInfo.InvariantCulture)),
            new XAttribute(s_android + "controlY1", curve.Y1.ToString(CultureInfo.InvariantCulture)),
            new XAttribute(s_android + "controlX2", curve.X2.ToString(CultureInfo.InvariantCulture)),
            new XAttribute(s_android + "controlY2", curve.Y2.ToString(CultureInfo.InvariantCulture)));

        File.WriteAllText(Path.Combine(resources, "values", "lux_motion.xml"), XmlDeclaration + motion);
        Directory.CreateDirectory(interpolators);
        File.WriteAllText(Path.Combine(interpolators, "lux_motion_page.xml"), XmlDeclaration + interpolator);
    }

    /// <summary>
    /// The vector drawable of an icon: every shape of the SVG file becomes a path with the stroke of the icons, filled
    /// as well for a filled icon or a shape the SVG fills
    /// </summary>
    /// <param name="icon">The icon</param>
    /// <param name="alpha">The opacity of the drawable, 1 for an icon drawn on</param>
    /// <returns>The root element of the drawable</returns>
    /// <exception cref="NotSupportedException">The SVG file has a shape or an attribute the drawable cannot carry</exception>
    private static XElement Drawable(LuxIcon icon, double alpha)
    {
        XElement svg = XElement.Parse(icon.ReadSvg());
        XElement vector = new XElement("vector",
            new XAttribute(XNamespace.Xmlns + "android", s_android),
            new XAttribute(s_android + "width", $"{IconGrid}dp"),
            new XAttribute(s_android + "height", $"{IconGrid}dp"),
            new XAttribute(s_android + "viewportWidth", IconGrid),
            new XAttribute(s_android + "viewportHeight", IconGrid));
        if (alpha < 1)
            vector.Add(new XAttribute(s_android + "alpha", alpha.ToString(CultureInfo.InvariantCulture)));
        foreach (XElement shape in svg.Elements())
        {
            string? fill = (string?)shape.Attribute("fill");
            if (fill is not null && fill != "currentColor")
                throw new NotSupportedException($"The fill {fill} of a shape of {icon.Lucide}");
            XElement path = new XElement("path",
                new XAttribute(s_android + "pathData", PathData(icon, shape)),
                new XAttribute(s_android + "strokeColor", DrawableColor),
                new XAttribute(s_android + "strokeWidth", LuxShape.StrokeIcon.ToString(CultureInfo.InvariantCulture)),
                new XAttribute(s_android + "strokeLineCap", "round"),
                new XAttribute(s_android + "strokeLineJoin", "round"));
            if (icon.Filled || fill is not null)
                path.Add(new XAttribute(s_android + "fillColor", DrawableColor));
            vector.Add(path);
        }
        return vector;
    }

    /// <summary>
    /// The path data of a shape of an SVG file
    /// </summary>
    /// <param name="icon">The icon the shape belongs to</param>
    /// <param name="shape">A path, circle, rect or line element</param>
    /// <returns>The path data, every number apart</returns>
    /// <exception cref="NotSupportedException">The shape is of another kind</exception>
    private static string PathData(LuxIcon icon, XElement shape)
    {
        double Number(string attribute) => double.Parse((string?)shape.Attribute(attribute) ?? "0", CultureInfo.InvariantCulture);

        if (shape.Name == s_svg + "path")
            return SeparatedPath((string)shape.Attribute("d")!);
        if (shape.Name == s_svg + "circle")
        {
            double r = Number("r");
            return Invariant($"M{Number("cx") - r} {Number("cy")}a{r} {r} 0 1 0 {2 * r} 0a{r} {r} 0 1 0 {-2 * r} 0z");
        }
        if (shape.Name == s_svg + "line")
            return Invariant($"M{Number("x1")} {Number("y1")}L{Number("x2")} {Number("y2")}");
        if (shape.Name == s_svg + "rect")
        {
            double x = Number("x"), y = Number("y"), width = Number("width"), height = Number("height");
            double rx = Math.Min(Number("rx"), width / 2);
            double ry = Math.Min(shape.Attribute("ry") is null ? rx : Number("ry"), height / 2);
            double straightX = width - 2 * rx, straightY = height - 2 * ry;
            return rx == 0
                ? Invariant($"M{x} {y}h{width}v{height}h{-width}z")
                : Invariant($"M{x + rx} {y}h{straightX}a{rx} {ry} 0 0 1 {rx} {ry}v{straightY}a{rx} {ry} 0 0 1 {-rx} {ry}h{-straightX}a{rx} {ry} 0 0 1 {-rx} {-ry}v{-straightY}a{rx} {ry} 0 0 1 {rx} {-ry}z");
        }
        throw new NotSupportedException($"The shape {shape.Name.LocalName} of {icon.Lucide}");
    }

    /// <summary>
    /// The SVG path data with every number apart, the arc flags included, which SVG lets touch each other and
    /// the path parser of Android reads as one number
    /// </summary>
    /// <param name="data">The path data of an SVG file</param>
    /// <returns>The same path, a space before every number</returns>
    private static string SeparatedPath(string data)
    {
        StringBuilder separated = new StringBuilder(data.Length * 2);
        char command = ' ';
        int argument = 0;
        int i = 0;
        while (i < data.Length)
        {
            char c = data[i];
            if (char.IsWhiteSpace(c) || c == ',')
            {
                i++;
            }
            else if (char.IsLetter(c))
            {
                separated.Append(c);
                command = c;
                argument = 0;
                i++;
            }
            else
            {
                int start = i;
                // The fourth and fifth arguments of an arc are flags of one digit each
                if (command is 'a' or 'A' && argument % 7 is 3 or 4)
                {
                    i++;
                }
                else
                {
                    if (data[i] is '+' or '-')
                        i++;
                    bool point = false;
                    while (i < data.Length && (char.IsDigit(data[i]) || (data[i] == '.' && !point)))
                    {
                        point |= data[i] == '.';
                        i++;
                    }
                    if (i < data.Length && data[i] is 'e' or 'E')
                    {
                        i++;
                        if (data[i] is '+' or '-')
                            i++;
                        while (i < data.Length && char.IsDigit(data[i]))
                            i++;
                    }
                }
                separated.Append(' ').Append(data, start, i - start);
                argument++;
            }
        }
        return separated.ToString();
    }

    #endregion
}
