namespace AngleSharp.Css
{
    using System;

    /// <summary>
    /// A collection of units used in CSS.
    /// </summary>
    public static class UnitNames
    {
        /// <summary>
        /// Kilohertz.
        /// </summary>
        public static readonly String Khz = "khz";

        /// <summary>
        /// Hertz.
        /// </summary>
        public static readonly String Hz = "hz";

        /// <summary>
        /// Milliseconds.
        /// </summary>
        public static readonly String Ms = "ms";

        /// <summary>
        /// Seconds.
        /// </summary>
        public static readonly String S = "s";

        /// <summary>
        /// Turns.
        /// </summary>
        public static readonly String Turn = "turn";

        /// <summary>
        /// Radians.
        /// </summary>
        public static readonly String Rad = "rad";

        /// <summary>
        /// Gradians.
        /// </summary>
        public static readonly String Grad = "grad";

        /// <summary>
        /// Degrees.
        /// </summary>
        public static readonly String Deg = "deg";

        /// <summary>
        /// Big Ms.
        /// </summary>
        public static readonly String Em = "em";

        /// <summary>
        /// Big Xs.
        /// </summary>
        public static readonly String Ex = "ex"; 

        /// <summary>
        /// Centimeters.
        /// </summary>
        public static readonly String Cm = "cm";

        /// <summary>
        /// Millimeters.
        /// </summary>
        public static readonly String Mm = "mm";

        /// <summary>
        /// Inches.
        /// </summary>
        public static readonly String In = "in";

        /// <summary>
        /// Pixels.
        /// </summary>
        public static readonly String Px = "px";

        /// <summary>
        /// Chars.
        /// </summary>
        public static readonly String Ch = "ch";

        /// <summary>
        /// Viewport-Width.
        /// </summary>
        public static readonly String Vw = "vw";

        /// <summary>
        /// Viewport-Height.
        /// </summary>
        public static readonly String Vh = "vh";

        /// <summary>
        /// Viewport-Minimum (Width / Height).
        /// </summary>
        public static readonly String Vmin = "vmin";

        /// <summary>
        /// Viewport-Maximum (Width / Height).
        /// </summary>
        public static readonly String Vmax = "vmax";

        /// <summary>
        /// The svw unit (relative to the small viewport width).
        /// </summary>
        public static readonly String Svw = "svw";

        /// <summary>
        /// The svh unit (relative to the small viewport height).
        /// </summary>
        public static readonly String Svh = "svh";

        /// <summary>
        /// The svmin unit (relative to the small minimum viewport dimension).
        /// </summary>
        public static readonly String Svmin = "svmin";

        /// <summary>
        /// The svmax unit (relative to the small maximum viewport dimension).
        /// </summary>
        public static readonly String Svmax = "svmax";

        /// <summary>
        /// The lvw unit (relative to the large viewport width).
        /// </summary>
        public static readonly String Lvw = "lvw";

        /// <summary>
        /// The lvh unit (relative to the large viewport height).
        /// </summary>
        public static readonly String Lvh = "lvh";

        /// <summary>
        /// The lvmin unit (relative to the large minimum viewport dimension).
        /// </summary>
        public static readonly String Lvmin = "lvmin";

        /// <summary>
        /// The lvmax unit (relative to the large maximum viewport dimension).
        /// </summary>
        public static readonly String Lvmax = "lvmax";

        /// <summary>
        /// The dvw unit (relative to the dynamic viewport width).
        /// </summary>
        public static readonly String Dvw = "dvw";

        /// <summary>
        /// The dvh unit (relative to the dynamic viewport height).
        /// </summary>
        public static readonly String Dvh = "dvh";

        /// <summary>
        /// The dvmin unit (relative to the dynamic minimum viewport dimension).
        /// </summary>
        public static readonly String Dvmin = "dvmin";

        /// <summary>
        /// The dvmax unit (relative to the dynamic maximum viewport dimension).
        /// </summary>
        public static readonly String Dvmax = "dvmax";

        /// <summary>
        /// The cqw unit (relative to the width of the query container).
        /// </summary>
        public static readonly String Cqw = "cqw";

        /// <summary>
        /// The cqh unit (relative to the height of the query container).
        /// </summary>
        public static readonly String Cqh = "cqh";

        /// <summary>
        /// The cqi unit (relative to the inline size of the query container).
        /// </summary>
        public static readonly String Cqi = "cqi";

        /// <summary>
        /// The cqb unit (relative to the block size of the query container).
        /// </summary>
        public static readonly String Cqb = "cqb";

        /// <summary>
        /// The cqmin unit (relative to the smaller one of cqi and cqb).
        /// </summary>
        public static readonly String Cqmin = "cqmin";

        /// <summary>
        /// The cqmax unit (relative to the larger one of cqi and cqb).
        /// </summary>
        public static readonly String Cqmax = "cqmax";

        /// <summary>
        /// Dots per inch.
        /// </summary>
        public static readonly String Dpi = "dpi";

        /// <summary>
        /// Dots per centimeter.
        /// </summary>
        public static readonly String Dpcm = "dpcm";

        /// <summary>
        /// Dots per pixel.
        /// </summary>
        public static readonly String Dppx = "dppx";

        /// <summary>
        /// Dots per pixel, given by its alias x.
        /// </summary>
        public static readonly String X = "x";

        /// <summary>
        /// Points.
        /// </summary>
        public static readonly String Pt = "pt";

        /// <summary>
        /// Font size of the root element.
        /// </summary>
        public static readonly String Rem = "rem";

        /// <summary>
        /// Picas.
        /// </summary>
        public static readonly String Pc = "pc";

        /// <summary>
        /// Fractions.
        /// </summary>
        public static readonly String Fr = "fr";

        /// <summary>
        /// Percent.
        /// </summary>
        public static readonly String Percent = "%";

        /// <summary>
        /// Quarter-millimeters.
        /// </summary>
        public static readonly String Q = "q";

        /// <summary>
        /// Cap height of the font.
        /// </summary>
        public static readonly String Cap = "cap";

        /// <summary>
        /// Advance of a full-width (CJK) glyph.
        /// </summary>
        public static readonly String Ic = "ic";

        /// <summary>
        /// Line height of the element.
        /// </summary>
        public static readonly String Lh = "lh";

        /// <summary>
        /// The ex unit of the root element.
        /// </summary>
        public static readonly String Rex = "rex";

        /// <summary>
        /// The cap unit of the root element.
        /// </summary>
        public static readonly String Rcap = "rcap";

        /// <summary>
        /// The ch unit of the root element.
        /// </summary>
        public static readonly String Rch = "rch";

        /// <summary>
        /// The ic unit of the root element.
        /// </summary>
        public static readonly String Ric = "ric";

        /// <summary>
        /// Line height of the root element.
        /// </summary>
        public static readonly String Rlh = "rlh";

        /// <summary>
        /// Size of the viewport in the inline axis of the root element.
        /// </summary>
        public static readonly String Vi = "vi";

        /// <summary>
        /// Size of the viewport in the block axis of the root element.
        /// </summary>
        public static readonly String Vb = "vb";

        /// <summary>
        /// Size of the small viewport in the inline axis of the root element.
        /// </summary>
        public static readonly String Svi = "svi";

        /// <summary>
        /// Size of the small viewport in the block axis of the root element.
        /// </summary>
        public static readonly String Svb = "svb";

        /// <summary>
        /// Size of the large viewport in the inline axis of the root element.
        /// </summary>
        public static readonly String Lvi = "lvi";

        /// <summary>
        /// Size of the large viewport in the block axis of the root element.
        /// </summary>
        public static readonly String Lvb = "lvb";

        /// <summary>
        /// Size of the dynamic viewport in the inline axis of the root element.
        /// </summary>
        public static readonly String Dvi = "dvi";

        /// <summary>
        /// Size of the dynamic viewport in the block axis of the root element.
        /// </summary>
        public static readonly String Dvb = "dvb";
    }
}
