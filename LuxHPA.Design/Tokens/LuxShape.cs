// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.Design.Tokens;

/// <summary>
/// The radii and the strokes of the design system, in dp or CSS px; nothing is a circle or a pill, every dot is a
/// squircle
/// </summary>
public static class LuxShape
{
    #region Constants

    /// <summary>
    /// Covers and their placeholders
    /// </summary>
    public const double RadiusCover = 3;

    /// <summary>
    /// A node up to <see cref="NodeSmallSide"/> on a side
    /// </summary>
    public const double RadiusNodeSmall = 2.5;

    /// <summary>
    /// The side up to which a node takes <see cref="RadiusNodeSmall"/>
    /// </summary>
    public const double NodeSmallSide = 9;

    /// <summary>
    /// A node larger than <see cref="NodeSmallSide"/>
    /// </summary>
    public const double RadiusNode = 3.5;

    /// <summary>
    /// The 16 dp thumb of a switch or a slider
    /// </summary>
    public const double RadiusThumb = 5;

    /// <summary>
    /// The radius of the image of an artist, as a fraction of its side
    /// </summary>
    public const double RadiusPersonRatio = 0.27;

    /// <summary>
    /// The radius of a chip, as a fraction of its side
    /// </summary>
    public const double RadiusChipRatio = 0.27;

    /// <summary>
    /// Buttons, snackbar, message bar, focus ring
    /// </summary>
    public const double RadiusControl = 12;

    /// <summary>
    /// Cards and dropdown menus
    /// </summary>
    public const double RadiusCard = 14;

    /// <summary>
    /// Sheets (top corners only) and dialogs
    /// </summary>
    public const double RadiusSheet = 22;

    /// <summary>
    /// The stroke of the icons
    /// </summary>
    public const double StrokeIcon = 1.6;

    /// <summary>
    /// Hairlines and outlines that are off
    /// </summary>
    public const double StrokeHair = 1;

    /// <summary>
    /// The outline of a control: checkbox, radio, idle chip, chip block, the cursor of the wings
    /// </summary>
    public const double StrokeControl = 1.5;

    /// <summary>
    /// The thread of light, the active underline, focus
    /// </summary>
    public const double StrokeLight = 2;

    /// <summary>
    /// The distance of the focus ring from the shape it surrounds
    /// </summary>
    public const double FocusOffset = 3;

    #endregion

    #region Classes

    /// <summary>
    /// The SoX engine in the signal path, a box with pins along its top and bottom
    /// </summary>
    public static class ChipBlock
    {
        /// <summary>
        /// The radius of the box
        /// </summary>
        public const double Radius = 20;

        /// <summary>
        /// The width of a pin
        /// </summary>
        public const double PinWidth = 3;

        /// <summary>
        /// The length of a pin, away from the box
        /// </summary>
        public const double PinLength = 6;

        /// <summary>
        /// The distance between the box and its pins
        /// </summary>
        public const double PinOffset = 3;

        /// <summary>
        /// The distance of the first and the last pin from the corners of the box
        /// </summary>
        public const double PinInset = 30;

        /// <summary>
        /// The least distance between two pins; the pins spread evenly along the side
        /// </summary>
        public const double PinPitch = 34;
    }

    /// <summary>
    /// The yard: each option a ribbon that thins into the chip
    /// </summary>
    public static class Yard
    {
        /// <summary>
        /// The thickness of a ribbon at its option
        /// </summary>
        public const double RibbonStart = 3;

        /// <summary>
        /// The thickness of a ribbon at the chip
        /// </summary>
        public const double RibbonEnd = 1.2;
    }

    /// <summary>
    /// The badge of LuxDSP, text with a ring in the status colour
    /// </summary>
    public static class Badge
    {
        /// <summary>
        /// The radius of the ring
        /// </summary>
        public const double Radius = 8;
    }

    /// <summary>
    /// The checkbox, an 18 dp squircle
    /// </summary>
    public static class Checkbox
    {
        /// <summary>
        /// The radius of the box
        /// </summary>
        public const double Radius = 5;
    }

    /// <summary>
    /// The radio, an 18 dp squircle
    /// </summary>
    public static class Radio
    {
        /// <summary>
        /// The radius of the box
        /// </summary>
        public const double Radius = 6;
    }

    /// <summary>
    /// A row, such as a media row or a menu item
    /// </summary>
    public static class Row
    {
        /// <summary>
        /// The radius of the pressed veil of a row; the other elements without a background take
        /// <see cref="RadiusControl"/>
        /// </summary>
        public const double PressedRadius = 6;
    }

    /// <summary>
    /// The handle at the top of a sheet
    /// </summary>
    public static class SheetHandle
    {
        /// <summary>
        /// The width of the handle
        /// </summary>
        public const double Width = 36;

        /// <summary>
        /// The height of the handle
        /// </summary>
        public const double Height = 3;
    }

    #endregion
}
