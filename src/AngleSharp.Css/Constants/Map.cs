namespace AngleSharp.Css
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Values;
    using AngleSharp.Dom;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// A collection of mappings for CSS (keywords to constants).
    /// </summary>
    static class Map
    {
        /// <summary>
        /// Contains the string-Whitespace mapping.
        /// </summary>
        public static readonly Dictionary<String, Whitespace> Whitespaces = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Normal, Whitespace.Normal },
            { CssKeywords.Pre, Whitespace.Pre },
            { CssKeywords.Nowrap, Whitespace.NoWrap },
            { CssKeywords.PreWrap, Whitespace.PreWrap },
            { CssKeywords.PreLine, Whitespace.PreLine },
            { CssKeywords.BreakSpaces, Whitespace.BreakSpaces },
        };

        /// <summary>
        /// Contains the string-Angle mapping for linear-gradients.s
        /// </summary>
        public static readonly Dictionary<String, CssAngleValue> GradientAngles = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Left, new CssAngleValue(270.0, CssAngleValue.Unit.Deg) },
            { CssKeywords.Top, new CssAngleValue(0.0, CssAngleValue.Unit.Deg) },
            { CssKeywords.Right, new CssAngleValue(90.0, CssAngleValue.Unit.Deg) },
            { CssKeywords.Bottom, new CssAngleValue(180.0, CssAngleValue.Unit.Deg) },
            { CssKeywords.LeftTop, new CssAngleValue(315.0, CssAngleValue.Unit.Deg) },
            { CssKeywords.LeftBottom, new CssAngleValue(225.0, CssAngleValue.Unit.Deg) },
            { CssKeywords.RightTop, new CssAngleValue(45.0, CssAngleValue.Unit.Deg) },
            { CssKeywords.RightBottom, new CssAngleValue(135.0, CssAngleValue.Unit.Deg) },
        };

        /// <summary>
        /// Contains the string-TextTransform mapping.
        /// </summary>
        public static readonly Dictionary<String, TextTransform> TextTransforms = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, TextTransform.None },
            { CssKeywords.Capitalize, TextTransform.Capitalize },
            { CssKeywords.Uppercase, TextTransform.Uppercase },
            { CssKeywords.Lowercase, TextTransform.Lowercase },
            { CssKeywords.FullWidth, TextTransform.FullWidth },
        };

        /// <summary>
        /// Contains the string-TextAlignLast mapping.
        /// </summary>
        public static readonly Dictionary<String, TextAlignLast> TextAlignLasts = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Auto, TextAlignLast.Auto },
            { CssKeywords.Start, TextAlignLast.Start },
            { CssKeywords.End, TextAlignLast.End },
            { CssKeywords.Right, TextAlignLast.Right },
            { CssKeywords.Left, TextAlignLast.Left },
            { CssKeywords.Center, TextAlignLast.Center },
            { CssKeywords.Justify, TextAlignLast.Justify }
        };

        /// <summary>
        /// Contains the string-TextAnchor mapping.
        /// </summary>
        public static readonly Dictionary<String, TextAnchor> TextAnchors = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Start, TextAnchor.Start },
            { CssKeywords.Middle, TextAnchor.Middle },
            { CssKeywords.End, TextAnchor.End }
        };

        /// <summary>
        /// Contains the string-TextJustify mapping.
        /// </summary>
        public static readonly Dictionary<String, TextJustify> TextJustifies = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Auto, TextJustify.Auto },
            { CssKeywords.Distribute, TextJustify.Distribute },
            { CssKeywords.DistributeAllLines, TextJustify.DistributeAllLines },
            { CssKeywords.DistributeCenterLast, TextJustify.DistributeCenterLast },
            { CssKeywords.InterCluster, TextJustify.InterCluster },
            { CssKeywords.InterIdeograph, TextJustify.InterIdeograph },
            { CssKeywords.InterWord, TextJustify.InterWord },
            { CssKeywords.Kashida, TextJustify.Kashida },
            { CssKeywords.Newspaper, TextJustify.Newspaper }
        };

        /// <summary>
        /// Contains the string-HorizontalAlignment mapping.
        /// </summary>
        public static readonly Dictionary<String, TextAlign> HorizontalAlignments = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Left, TextAlign.Left },
            { CssKeywords.Right, TextAlign.Right },
            { CssKeywords.Center, TextAlign.Center },
            { CssKeywords.Justify, TextAlign.Justify },
            { CssKeywords.Start, TextAlign.Start },
            { CssKeywords.End, TextAlign.End },
            { CssKeywords.JustifyAll, TextAlign.JustifyAll },
            { CssKeywords.MatchParent, TextAlign.MatchParent },
            { "-webkit-center", TextAlign.WebkitCenter },
            { "-webkit-left", TextAlign.WebkitLeft },
            { "-webkit-right", TextAlign.WebkitRight },
        };

        /// <summary>
        /// Contains the string-VerticalAlignment mapping.
        /// </summary>
        public static readonly Dictionary<String, VerticalAlignment> VerticalAlignments = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Baseline, VerticalAlignment.Baseline },
            { CssKeywords.Sub, VerticalAlignment.Sub },
            { CssKeywords.Super, VerticalAlignment.Super },
            { CssKeywords.TextTop, VerticalAlignment.TextTop },
            { CssKeywords.TextBottom, VerticalAlignment.TextBottom },
            { CssKeywords.Middle, VerticalAlignment.Middle },
            { CssKeywords.Top, VerticalAlignment.Top },
            { CssKeywords.Bottom, VerticalAlignment.Bottom },
        };

        /// <summary>
        /// Contains the string-LineStyle mapping.
        /// </summary>
        public static readonly Dictionary<String, LineStyle> LineStyles = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, LineStyle.None },
            { CssKeywords.Solid, LineStyle.Solid },
            { CssKeywords.Double, LineStyle.Double },
            { CssKeywords.Dotted, LineStyle.Dotted },
            { CssKeywords.Dashed, LineStyle.Dashed },
            { CssKeywords.Inset, LineStyle.Inset },
            { CssKeywords.Outset, LineStyle.Outset },
            { CssKeywords.Ridge, LineStyle.Ridge },
            { CssKeywords.Groove, LineStyle.Groove },
            { CssKeywords.Hidden, LineStyle.Hidden },
        };

        /// <summary>
        /// Contains the string-BoxModel mapping.
        /// </summary>
        public static readonly Dictionary<String, BoxModel> BoxModels = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.BorderBox, BoxModel.BorderBox },
            { CssKeywords.PaddingBox, BoxModel.PaddingBox },
            { CssKeywords.ContentBox, BoxModel.ContentBox },
        };

        /// <summary>
        /// Contains the string-TimingFunction mapping.
        /// </summary>
        public static readonly Dictionary<String, ICssTimingFunctionValue> TimingFunctions = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Ease, new CssCubicBezierValue(0.25, 0.1, 0.25, 1.0) },
            { CssKeywords.EaseIn, new CssCubicBezierValue(0.42, 0.0, 1.0, 1.0) },
            { CssKeywords.EaseOut, new CssCubicBezierValue(0.0, 0.0, 0.58, 1.0) },
            { CssKeywords.EaseInOut, new CssCubicBezierValue(0.42, 0.0, 0.58, 1.0) },
            { CssKeywords.Linear, new CssCubicBezierValue(0.0, 0.0, 1.0, 1.0) },
            { CssKeywords.StepStart, new CssStepsValue(CssIntegerValue.One, true) },
            { CssKeywords.StepEnd, new CssStepsValue(CssIntegerValue.One, false) },
        };

        /// <summary>
        /// Contains the string-AnimationFillStyle mapping.
        /// </summary>
        public static readonly Dictionary<String, AnimationFillStyle> AnimationFillStyles = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, AnimationFillStyle.None },
            { CssKeywords.Forwards, AnimationFillStyle.Forwards },
            { CssKeywords.Backwards, AnimationFillStyle.Backwards },
            { CssKeywords.Both, AnimationFillStyle.Both },
        };

        /// <summary>
        /// Contains the string-AnimationDirection mapping.
        /// </summary>
        public static readonly Dictionary<String, AnimationDirection> AnimationDirections = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Normal, AnimationDirection.Normal },
            { CssKeywords.Reverse, AnimationDirection.Reverse },
            { CssKeywords.Alternate, AnimationDirection.Alternate },
            { CssKeywords.AlternateReverse, AnimationDirection.AlternateReverse },
        };

        /// <summary>
        /// Contains the string-Visibility mapping.
        /// </summary>
        public static readonly Dictionary<String, Visibility> Visibilities = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Visible, Visibility.Visible },
            { CssKeywords.Hidden, Visibility.Hidden },
            { CssKeywords.Collapse, Visibility.Collapse },
        };

        /// <summary>
        /// Contains the string-PlayState mapping.
        /// </summary>
        public static readonly Dictionary<String, PlayState> PlayStates = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Running, PlayState.Running },
            { CssKeywords.Paused, PlayState.Paused },
        };

        /// <summary>
        /// Contains the string-FontVariant mapping.
        /// </summary>
        public static readonly Dictionary<String, FontVariant> FontVariants = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Normal, FontVariant.Normal },
            { CssKeywords.SmallCaps, FontVariant.SmallCaps },
        };

        /// <summary>
        /// Contains the string-DirectionMode mapping.
        /// </summary>
        public static readonly Dictionary<String, DirectionMode> DirectionModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Ltr, DirectionMode.Ltr },
            { CssKeywords.Rtl, DirectionMode.Rtl },
        };

        /// <summary>
        /// Contains the string-SymbolsType mapping.
        /// </summary>
        public static readonly Dictionary<String, SymbolsType> SymbolsTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Cyclic, SymbolsType.Cyclic },
            { CssKeywords.Numeric, SymbolsType.Numeric },
            { CssKeywords.Alphabetic, SymbolsType.Alphabetic },
            { CssKeywords.Symbolic, SymbolsType.Symbolic },
            { CssKeywords.Fixed, SymbolsType.Fixed },
        };

        /// <summary>
        /// Contains the string-ListStyle mapping.
        /// </summary>
        public static readonly Dictionary<String, ListStyle> ListStyles = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, ListStyle.None },
            { CssKeywords.Disc, ListStyle.Disc },
            { CssKeywords.Circle, ListStyle.Circle },
            { CssKeywords.Square, ListStyle.Square },
            { CssKeywords.Decimal, ListStyle.Decimal },
            { CssKeywords.CjkDecimal, ListStyle.CjkDecimal },
            { CssKeywords.DecimalLeadingZero, ListStyle.DecimalLeadingZero },
            { CssKeywords.LowerRoman, ListStyle.LowerRoman },
            { CssKeywords.UpperRoman, ListStyle.UpperRoman },
            { CssKeywords.LowerGreek, ListStyle.LowerGreek },
            { CssKeywords.LowerLatin, ListStyle.LowerLatin },
            { CssKeywords.LowerAlpha, ListStyle.LowerLatin },
            { CssKeywords.UpperLatin, ListStyle.UpperLatin },
            { CssKeywords.UpperAlpha, ListStyle.UpperLatin },
            { CssKeywords.ArabicIndic, ListStyle.ArabicIndic },
            { CssKeywords.Armenian, ListStyle.Armenian },
            { CssKeywords.Bengali, ListStyle.Bengali },
            { CssKeywords.Cambodian, ListStyle.Cambodian },
            { CssKeywords.CjkEarthlyBranch, ListStyle.CjkEarthlyBranch },
            { CssKeywords.CjkHeavenlyStem, ListStyle.CjkHeavenlyStem },
            { CssKeywords.CjkIdeographic, ListStyle.TradChineseInformal },
            { CssKeywords.Devanagari, ListStyle.Devanagari },
            { CssKeywords.EthiopicNumeric, ListStyle.EthiopicNumeric },
            { CssKeywords.Georgian, ListStyle.Georgian },
            { CssKeywords.Gurmukhi, ListStyle.Gurmukhi },
            { CssKeywords.Hebrew, ListStyle.Hebrew },
            { CssKeywords.Gujarati, ListStyle.Gujarati },
            { CssKeywords.Hiragana, ListStyle.Hiragana },
            { CssKeywords.HiraganaIroha, ListStyle.IrohaHiragana },
            { CssKeywords.JapaneseFormal, ListStyle.JapaneseFormal },
            { CssKeywords.JapaneseInformal, ListStyle.JapaneseInformal },
            { CssKeywords.Kannada, ListStyle.Kannada },
            { CssKeywords.KatakanaIroha, ListStyle.KatakanaIroha },
            { CssKeywords.Katakana, ListStyle.Katakana },
            { CssKeywords.KoreanHangulFormal, ListStyle.KoreanHangulFormal },
            { CssKeywords.KoreanHanjaFormal, ListStyle.KoreanHanjaFormal },
            { CssKeywords.KoreanHanjaInformal, ListStyle.KoreanHanjaInformal },
            { CssKeywords.Lao, ListStyle.Lao },
            { CssKeywords.UpperArmenian, ListStyle.UpperArmenian },
            { CssKeywords.LowerArmenian, ListStyle.LowerArmenian },
            { CssKeywords.Malayalam, ListStyle.Malayalam },
            { CssKeywords.Mongolian, ListStyle.Mongolian },
            { CssKeywords.Myanmar, ListStyle.Myanmar },
            { CssKeywords.Oriya, ListStyle.Oriya },
            { CssKeywords.Persian, ListStyle.Persian },
            { CssKeywords.SimpChineseFormal, ListStyle.SimpChineseFormal },
            { CssKeywords.SimpChineseInformal, ListStyle.SimpChineseInformal },
            { CssKeywords.Tamil, ListStyle.Tamil },
            { CssKeywords.Telugu, ListStyle.Telugu },
            { CssKeywords.Thai, ListStyle.Thai },
            { CssKeywords.Tibetan, ListStyle.Tibetan },
            { CssKeywords.TradChineseFormal, ListStyle.TradChineseFormal },
            { CssKeywords.TradChineseInformal, ListStyle.TradChineseInformal },
            { CssKeywords.DisclosureClosed, ListStyle.DisclosureClosed },
            { CssKeywords.DisclosureOpen, ListStyle.DisclosureOpen },
        };

        /// <summary>
        /// Contains the string-ListPosition mapping.
        /// </summary>
        public static readonly Dictionary<String, ListPosition> ListPositions = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Inside, ListPosition.Inside },
            { CssKeywords.Outside, ListPosition.Outside },
        };

        /// <summary>
        /// Contains the string-length mapping.
        /// </summary>
        public static readonly Dictionary<String, CssLengthValue> FontSizes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.XxSmall, new CssLengthValue(9.0 / 16.0, CssLengthValue.Unit.Em) },
            { CssKeywords.XSmall, new CssLengthValue(10.0 / 16.0, CssLengthValue.Unit.Em) },
            { CssKeywords.Small, new CssLengthValue(13.0 / 16.0, CssLengthValue.Unit.Em) },
            { CssKeywords.Medium, new CssLengthValue(1.0, CssLengthValue.Unit.Em) },
            { CssKeywords.Large, new CssLengthValue(18.0 / 16.0, CssLengthValue.Unit.Em) },
            { CssKeywords.XLarge, new CssLengthValue(1.5, CssLengthValue.Unit.Em) },
            { CssKeywords.XxLarge, new CssLengthValue(2.0, CssLengthValue.Unit.Em) },
            { CssKeywords.XxxLarge, new CssLengthValue(3.0, CssLengthValue.Unit.Em) },
            { CssKeywords.Larger, new CssLengthValue(120.0, CssLengthValue.Unit.Percent) },
            { CssKeywords.Smaller, new CssLengthValue(80.0, CssLengthValue.Unit.Percent) },
        };

        /// <summary>
        /// Contains the string-TextDecorationStyle mapping.
        /// </summary>
        public static readonly Dictionary<String, TextDecorationStyle> TextDecorationStyles = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Solid, TextDecorationStyle.Solid },
            { CssKeywords.Double, TextDecorationStyle.Double },
            { CssKeywords.Dotted, TextDecorationStyle.Dotted },
            { CssKeywords.Dashed, TextDecorationStyle.Dashed },
            { CssKeywords.Wavy, TextDecorationStyle.Wavy },
        };

        /// <summary>
        /// Contains the string-TextDecorationLine mapping.
        /// </summary>
        public static readonly Dictionary<String, TextDecorationLine> TextDecorationLines = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Underline, TextDecorationLine.Underline },
            { CssKeywords.Overline, TextDecorationLine.Overline },
            { CssKeywords.LineThrough, TextDecorationLine.LineThrough },
            { CssKeywords.Blink, TextDecorationLine.Blink },
        };

        /// <summary>
        /// Contains the string-BorderRepeat mapping.
        /// </summary>
        public static readonly Dictionary<String, BorderRepeat> BorderRepeats = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Stretch, BorderRepeat.Stretch },
            { CssKeywords.Repeat, BorderRepeat.Repeat },
            { CssKeywords.Round, BorderRepeat.Round },
            { CssKeywords.Space, BorderRepeat.Space },
        };

        /// <summary>
        /// Contains the string-border width mapping.
        /// </summary>
        public static readonly Dictionary<String, CssLengthValue> BorderWidths = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Thin, CssLengthValue.Thin },
            { CssKeywords.Medium, CssLengthValue.Medium },
            { CssKeywords.Thick, CssLengthValue.Thick },
        };

        /// <summary>
        /// Contains the string-font family mapping.
        /// </summary>
        public static readonly Dictionary<String, String> FontFamilies = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Serif, "Times New Roman" },
            { CssKeywords.SansSerif, "Arial" },
            { CssKeywords.Monospace, "Consolas" },
            { CssKeywords.Cursive, "Cursive" },
            { CssKeywords.Fantasy, "Comic Sans" },
        };

        /// <summary>
        /// Contains the string-BackgroundAttachment mapping.
        /// </summary>
        public static readonly Dictionary<String, BackgroundAttachment> BackgroundAttachments = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Fixed, BackgroundAttachment.Fixed },
            { CssKeywords.Local, BackgroundAttachment.Local },
            { CssKeywords.Scroll, BackgroundAttachment.Scroll },
        };

        /// <summary>
        /// Contains the string-FontStyle mapping.
        /// </summary>
        public static readonly Dictionary<String, FontStyle> FontStyles = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Normal, FontStyle.Normal },
            { CssKeywords.Italic, FontStyle.Italic },
            { CssKeywords.Oblique, FontStyle.Oblique },
        };

        /// <summary>
        /// Contains the string-FontStretch mapping.
        /// </summary>
        public static readonly Dictionary<String, FontStretch> FontStretches = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Normal, FontStretch.Normal },
            { CssKeywords.UltraCondensed, FontStretch.UltraCondensed },
            { CssKeywords.ExtraCondensed, FontStretch.ExtraCondensed },
            { CssKeywords.Condensed, FontStretch.Condensed },
            { CssKeywords.SemiCondensed, FontStretch.SemiCondensed },
            { CssKeywords.SemiExpanded, FontStretch.SemiExpanded },
            { CssKeywords.Expanded, FontStretch.Expanded },
            { CssKeywords.ExtraExpanded, FontStretch.ExtraExpanded },
            { CssKeywords.UltraExpanded, FontStretch.UltraExpanded },
        };

        /// <summary>
        /// Contains the string-BreakMode (general) mapping.
        /// </summary>
        public static readonly Dictionary<String, BreakMode> BreakModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Auto, BreakMode.Auto },
            { CssKeywords.Always, BreakMode.Always },
            { CssKeywords.Avoid, BreakMode.Avoid },
            { CssKeywords.Left, BreakMode.Left },
            { CssKeywords.Right, BreakMode.Right },
            { CssKeywords.Page, BreakMode.Page },
            { CssKeywords.Column, BreakMode.Column },
            { CssKeywords.AvoidPage, BreakMode.AvoidPage },
            { CssKeywords.AvoidColumn, BreakMode.AvoidColumn },
            { CssKeywords.AvoidRegion, BreakMode.AvoidRegion },
            { CssKeywords.Recto, BreakMode.Recto },
            { CssKeywords.Verso, BreakMode.Verso },
            { CssKeywords.Region, BreakMode.Region },
            { CssKeywords.All, BreakMode.All },
        };

        /// <summary>
        /// Contains the string-BreakMode (page) mapping.
        /// </summary>
        public static readonly Dictionary<String, BreakMode> PageBreakModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Auto, BreakMode.Auto },
            { CssKeywords.Always, BreakMode.Always },
            { CssKeywords.Avoid, BreakMode.Avoid },
            { CssKeywords.Left, BreakMode.Left },
            { CssKeywords.Right, BreakMode.Right },
        };

        /// <summary>
        /// Contains the string-BreakMode (inside) mapping.
        /// </summary>
        public static readonly Dictionary<String, BreakMode> BreakInsideModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Auto, BreakMode.Auto },
            { CssKeywords.Avoid, BreakMode.Avoid },
            { CssKeywords.AvoidPage, BreakMode.AvoidPage },
            { CssKeywords.AvoidColumn, BreakMode.AvoidColumn },
            { CssKeywords.AvoidRegion, BreakMode.AvoidRegion },
        };

        /// <summary>
        /// Contains the string-BreakMode (page/inside) mapping.
        /// </summary>
        public static readonly Dictionary<String, BreakMode> PageBreakInsideModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Auto, BreakMode.Auto },
            { CssKeywords.Avoid, BreakMode.Avoid },
        };

        /// <summary>
        /// Contains the string-horizontal modes mapping.
        /// </summary>
        public static readonly Dictionary<String, Double> HorizontalModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Left, 0.0 },
            { CssKeywords.Center, 0.5 },
            { CssKeywords.Right, 1.0 },
        };

        /// <summary>
        /// Contains the string-vertical modes mapping.
        /// </summary>
        public static readonly Dictionary<String, Double> VerticalModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Top, 0.0 },
            { CssKeywords.Center, 0.5 },
            { CssKeywords.Bottom, 1.0 },
        };

        /// <summary>
        /// Contains the string-UnicodeMode mapping.
        /// </summary>
        public static readonly Dictionary<String, UnicodeMode> UnicodeModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Normal, UnicodeMode.Normal },
            { CssKeywords.Embed, UnicodeMode.Embed },
            { CssKeywords.Isolate, UnicodeMode.Isolate },
            { CssKeywords.IsolateOverride, UnicodeMode.IsolateOverride },
            { CssKeywords.BidiOverride, UnicodeMode.BidiOverride },
            { CssKeywords.Plaintext, UnicodeMode.Plaintext },
        };

        /// <summary>
        /// Contains the string-whitespace mapping.
        /// </summary>
        public static readonly Dictionary<String, SystemCursor> SystemCursors = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Auto, SystemCursor.Auto },
            { CssKeywords.Default, SystemCursor.Default },
            { CssKeywords.None, SystemCursor.None },
            { CssKeywords.ContextMenu, SystemCursor.ContextMenu },
            { CssKeywords.Help, SystemCursor.Help },
            { CssKeywords.Pointer, SystemCursor.Pointer },
            { CssKeywords.Progress, SystemCursor.Progress },
            { CssKeywords.Wait, SystemCursor.Wait },
            { CssKeywords.Cell, SystemCursor.Cell },
            { CssKeywords.Crosshair, SystemCursor.Crosshair },
            { CssKeywords.Text, SystemCursor.Text },
            { CssKeywords.VerticalText, SystemCursor.VerticalText },
            { CssKeywords.Alias, SystemCursor.Alias },
            { CssKeywords.Copy, SystemCursor.Copy },
            { CssKeywords.Move, SystemCursor.Move },
            { CssKeywords.NoDrop, SystemCursor.NoDrop },
            { CssKeywords.NotAllowed, SystemCursor.NotAllowed },
            { CssKeywords.EastResize, SystemCursor.EResize },
            { CssKeywords.NorthResize, SystemCursor.NResize },
            { CssKeywords.NorthEastResize, SystemCursor.NeResize },
            { CssKeywords.NorthWestResize, SystemCursor.NwResize },
            { CssKeywords.SouthResize, SystemCursor.SResize },
            { CssKeywords.SouthEastResize, SystemCursor.SeResize },
            { CssKeywords.SouthWestResize, SystemCursor.WResize },
            { CssKeywords.WestResize, SystemCursor.WResize },
            { CssKeywords.EastWestResize, SystemCursor.EwResize },
            { CssKeywords.NorthSouthResize, SystemCursor.NsResize },
            { CssKeywords.NorthEastSouthWestResize, SystemCursor.NeswResize },
            { CssKeywords.NorthWestSouthEastResize, SystemCursor.NwseResize },
            { CssKeywords.ColResize, SystemCursor.ColResize },
            { CssKeywords.RowResize, SystemCursor.RowResize },
            { CssKeywords.AllScroll, SystemCursor.AllScroll },
            { CssKeywords.ZoomIn, SystemCursor.ZoomIn },
            { CssKeywords.ZoomOut, SystemCursor.ZoomOut },
            { CssKeywords.Grab, SystemCursor.Grab },
            { CssKeywords.Grabbing, SystemCursor.Grabbing },
        };

        /// <summary>
        /// Contains the string-PositionMode mapping.
        /// </summary>
        public static readonly Dictionary<String, PositionMode> PositionModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Static, PositionMode.Static },
            { CssKeywords.Relative, PositionMode.Relative },
            { CssKeywords.Absolute, PositionMode.Absolute },
            { CssKeywords.Sticky, PositionMode.Sticky },
            { CssKeywords.Fixed, PositionMode.Fixed },
        };

        /// <summary>
        /// Contains the string-OverflowMode mapping.
        /// </summary>
        public static readonly Dictionary<String, OverflowMode> OverflowModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Visible, OverflowMode.Visible },
            { CssKeywords.Hidden, OverflowMode.Hidden },
            { CssKeywords.Scroll, OverflowMode.Scroll },
            { CssKeywords.Auto, OverflowMode.Auto },
        };

        /// <summary>
        /// Contains the extended string-OverflowMode mapping.
        /// </summary>
        public static readonly Dictionary<String, OverflowMode> OverflowExtendedModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Visible, OverflowMode.Visible },
            { CssKeywords.Hidden, OverflowMode.Hidden },
            { CssKeywords.Scroll, OverflowMode.Scroll },
            { CssKeywords.Clip, OverflowMode.Clip },
            { CssKeywords.Auto, OverflowMode.Auto },
        };

        /// <summary>
        /// Contains the string-Floating mapping.
        /// </summary>
        public static readonly Dictionary<String, Floating> Floatings = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, Floating.None },
            { CssKeywords.Left, Floating.Left },
            { CssKeywords.Right, Floating.Right },
            { CssKeywords.Footnote, Floating.Footnote },
            { CssKeywords.InlineStart, Floating.InlineStart },
            { CssKeywords.InlineEnd, Floating.InlineEnd },
        };

        /// <summary>
        /// Contains the string-DisplayMode mapping.
        /// </summary>
        public static readonly Dictionary<String, DisplayMode> DisplayModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, DisplayMode.None },
            { CssKeywords.Inline, DisplayMode.Inline },
            { CssKeywords.Block, DisplayMode.Block },
            { CssKeywords.InlineBlock, DisplayMode.InlineBlock },
            { CssKeywords.ListItem, DisplayMode.ListItem },
            { CssKeywords.InlineTable, DisplayMode.InlineTable },
            { CssKeywords.Table, DisplayMode.Table },
            { CssKeywords.TableCaption, DisplayMode.TableCaption },
            { CssKeywords.TableCell, DisplayMode.TableCell },
            { CssKeywords.TableColumn, DisplayMode.TableColumn },
            { CssKeywords.TableColumnGroup, DisplayMode.TableColumnGroup },
            { CssKeywords.TableFooterGroup, DisplayMode.TableFooterGroup },
            { CssKeywords.TableHeaderGroup, DisplayMode.TableHeaderGroup },
            { CssKeywords.TableRow, DisplayMode.TableRow },
            { CssKeywords.TableRowGroup, DisplayMode.TableRowGroup },
            { CssKeywords.Flex, DisplayMode.Flex },
            { CssKeywords.InlineFlex, DisplayMode.InlineFlex },
            { CssKeywords.Grid, DisplayMode.Grid },
            { CssKeywords.InlineGrid, DisplayMode.InlineGrid },
            { CssKeywords.FlowRoot, DisplayMode.FlowRoot },
            { CssKeywords.Contents, DisplayMode.Contents },
            { CssKeywords.Ruby, DisplayMode.Ruby },
        };

        /// <summary>
        /// Contains the string-ClearMode mapping.
        /// </summary>
        public static readonly Dictionary<String, ClearMode> ClearModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, ClearMode.None },
            { CssKeywords.Left, ClearMode.Left },
            { CssKeywords.Right, ClearMode.Right },
            { CssKeywords.Both, ClearMode.Both },
            { CssKeywords.InlineStart, ClearMode.InlineStart },
            { CssKeywords.InlineEnd, ClearMode.InlineEnd },
        };

        /// <summary>
        /// Contains the string-BackgroundRepeat mapping.
        /// </summary>
        public static readonly Dictionary<String, BackgroundRepeat> BackgroundRepeats = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.NoRepeat, BackgroundRepeat.NoRepeat },
            { CssKeywords.Repeat, BackgroundRepeat.Repeat },
            { CssKeywords.Round, BackgroundRepeat.Round },
            { CssKeywords.Space, BackgroundRepeat.Space },
        };

        /// <summary>
        /// Contains the string-BlendMode mapping.
        /// </summary>
        public static readonly Dictionary<String, BlendMode> BlendModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Color, BlendMode.Color },
            { CssKeywords.ColorBurn, BlendMode.ColorBurn },
            { CssKeywords.ColorDodge, BlendMode.ColorDodge },
            { CssKeywords.Darken, BlendMode.Darken },
            { CssKeywords.Difference, BlendMode.Difference },
            { CssKeywords.Exclusion, BlendMode.Exclusion },
            { CssKeywords.HardLight, BlendMode.HardLight },
            { CssKeywords.Hue, BlendMode.Hue },
            { CssKeywords.Lighten, BlendMode.Lighten },
            { CssKeywords.Luminosity, BlendMode.Luminosity },
            { CssKeywords.Multiply, BlendMode.Multiply },
            { CssKeywords.Normal, BlendMode.Normal },
            { CssKeywords.Overlay, BlendMode.Overlay },
            { CssKeywords.Saturation, BlendMode.Saturation },
            { CssKeywords.Screen, BlendMode.Screen },
            { CssKeywords.SoftLight, BlendMode.SoftLight },
        };

        /// <summary>
        /// Contains the string-UpdateFrequency mapping.
        /// </summary>
        public static readonly Dictionary<String, UpdateFrequency> UpdateFrequencies = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, UpdateFrequency.None },
            { CssKeywords.Slow, UpdateFrequency.Slow },
            { CssKeywords.Normal, UpdateFrequency.Normal },
        };

        /// <summary>
        /// Contains the string-ScriptingState mapping.
        /// </summary>
        public static readonly Dictionary<String, ScriptingState> ScriptingStates = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, ScriptingState.None },
            { CssKeywords.InitialOnly, ScriptingState.InitialOnly },
            { CssKeywords.Enabled, ScriptingState.Enabled },
        };

        /// <summary>
        /// Contains the string-PointerAccuracy mapping.
        /// </summary>
        public static readonly Dictionary<String, PointerAccuracy> PointerAccuracies = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, PointerAccuracy.None },
            { CssKeywords.Coarse, PointerAccuracy.Coarse },
            { CssKeywords.Fine, PointerAccuracy.Fine },
        };

        /// <summary>
        /// Contains the string-HoverAbility mapping.
        /// </summary>
        public static readonly Dictionary<String, HoverAbility> HoverAbilities = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, HoverAbility.None },
            { CssKeywords.OnDemand, HoverAbility.OnDemand },
            { CssKeywords.Hover, HoverAbility.Hover },
        };

        /// <summary>
        /// Contains the string-SizeMode mapping.
        /// </summary>
        public static readonly Dictionary<String, CssRadialGradientValue.SizeMode> RadialGradientSizeModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.ClosestSide, CssRadialGradientValue.SizeMode.ClosestSide },
            { CssKeywords.FarthestSide, CssRadialGradientValue.SizeMode.FarthestSide },
            { CssKeywords.ClosestCorner, CssRadialGradientValue.SizeMode.ClosestCorner },
            { CssKeywords.FarthestCorner, CssRadialGradientValue.SizeMode.FarthestCorner },
        };

        /// <summary>
        /// Contains the string-ObjectFitting mapping.
        /// </summary>
        public static readonly Dictionary<String, ObjectFitting> ObjectFittings = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, ObjectFitting.None },
            { CssKeywords.Cover, ObjectFitting.Cover },
            { CssKeywords.Contain, ObjectFitting.Contain },
            { CssKeywords.Fill, ObjectFitting.Fill },
            { CssKeywords.ScaleDown, ObjectFitting.ScaleDown },
        };

        /// <summary>
        /// Contains the string-FontWeight mapping.
        /// </summary>
        public static readonly Dictionary<String, FontWeight> FontWeights = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Normal, FontWeight.Normal },
            { CssKeywords.Bold, FontWeight.Bold },
            { CssKeywords.Bolder, FontWeight.Bolder },
            { CssKeywords.Lighter, FontWeight.Lighter },
        };

        /// <summary>
        /// Contains the string-SystemFont mapping.
        /// </summary>
        public static readonly Dictionary<String, SystemFont> SystemFonts = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Caption, SystemFont.Caption },
            { CssKeywords.Icon, SystemFont.Icon },
            { CssKeywords.Menu, SystemFont.Menu },
            { CssKeywords.MessageBox, SystemFont.MessageBox },
            { CssKeywords.SmallCaption, SystemFont.SmallCaption },
            { CssKeywords.StatusBar, SystemFont.StatusBar },
        };

        /// <summary>
        /// Contains the string-StrokeLinecap mapping.
        /// </summary>
        public static readonly Dictionary<String, StrokeLinecap> StrokeLinecaps = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Butt, StrokeLinecap.Butt },
            { CssKeywords.Round, StrokeLinecap.Round },
            { CssKeywords.Square, StrokeLinecap.Square }
        };

        /// <summary>
        /// Contains the string-StrokeLinejoin mapping.
        /// </summary>
        public static readonly Dictionary<String, StrokeLinejoin> StrokeLinejoins = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Miter, StrokeLinejoin.Miter },
            { CssKeywords.Round, StrokeLinejoin.Round },
            { CssKeywords.Bevel, StrokeLinejoin.Bevel }
        };

        /// <summary>
        /// Contains the string-WordBreak mapping.
        /// </summary>
        public static readonly Dictionary<String, WordBreak> WordBreaks = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Normal, WordBreak.Normal },
            { CssKeywords.BreakAll, WordBreak.BreakAll },
            { CssKeywords.KeepAll, WordBreak.KeepAll }
        };

        /// <summary>
        /// Contains the string-WordBreak mapping.
        /// </summary>
        public static readonly Dictionary<String, OverflowWrap> OverflowWraps = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Normal, OverflowWrap.Normal },
            { CssKeywords.BreakWord, OverflowWrap.BreakWord },
            { CssKeywords.Anywhere, OverflowWrap.Anywhere },
        };

        /// <summary>
        /// Contains the string-TextOverflow mapping.
        /// </summary>
        public static readonly Dictionary<String, TextOverflow> TextOverflows = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Clip, TextOverflow.Clip },
            { CssKeywords.Ellipsis, TextOverflow.Ellipsis },
        };

        /// <summary>
        /// Contains the string-ResizeMode mapping.
        /// </summary>
        public static readonly Dictionary<String, ResizeMode> ResizeModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, ResizeMode.None },
            { CssKeywords.Both, ResizeMode.Both },
            { CssKeywords.Horizontal, ResizeMode.Horizontal },
            { CssKeywords.Vertical, ResizeMode.Vertical },
            { CssKeywords.Block, ResizeMode.Block },
            { CssKeywords.Inline, ResizeMode.Inline },
        };

        /// <summary>
        /// Contains the string-RubyAlignment mapping.
        /// </summary>
        public static readonly Dictionary<String, RubyAlignment> RubyAlignments = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Center, RubyAlignment.Center },
            { CssKeywords.Start, RubyAlignment.Start },
            { CssKeywords.SpaceAround, RubyAlignment.SpaceAround },
            { CssKeywords.SpaceBetween, RubyAlignment.SpaceBetween },
        };

        /// <summary>
        /// Contains the string-RubyPosition mapping.
        /// </summary>
        public static readonly Dictionary<String, RubyPosition> RubyPositions = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.InterCharacter, RubyPosition.InterCharacter },
            { CssKeywords.Over, RubyPosition.Over },
            { CssKeywords.Under, RubyPosition.Under },
        };

        /// <summary>
        /// Contains the string-RubyOverhangMode mapping.
        /// </summary>
        public static readonly Dictionary<String, RubyOverhangMode> RubyOverhangModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Auto, RubyOverhangMode.Auto },
            { CssKeywords.End, RubyOverhangMode.End },
            { CssKeywords.None, RubyOverhangMode.None },
            { CssKeywords.Start, RubyOverhangMode.Start },
        };

        /// <summary>
        /// Contains the string-PointerEvent mapping.
        /// </summary>
        public static readonly Dictionary<String, PointerEvent> PointerEvents = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, PointerEvent.None },
            { CssKeywords.Auto, PointerEvent.Auto },
            { CssKeywords.Visible, PointerEvent.Visible },
            { CssKeywords.VisibleFill, PointerEvent.VisibleFill },
            { CssKeywords.VisiblePainted, PointerEvent.VisiblePainted },
            { CssKeywords.VisibleStroke, PointerEvent.VisibleStroke },
            { CssKeywords.Painted, PointerEvent.Painted },
            { CssKeywords.Fill, PointerEvent.Fill },
            { CssKeywords.Stroke, PointerEvent.Stroke },
            { CssKeywords.All, PointerEvent.All },
        };

        /// <summary>
        /// Contains the string-FlexDirection mapping.
        /// </summary>
        public static readonly Dictionary<String, FlexDirection> FlexDirections = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Column, FlexDirection.Column },
            { CssKeywords.ColumnReverse, FlexDirection.ColumnReverse },
            { CssKeywords.Row, FlexDirection.Row },
            { CssKeywords.RowReverse, FlexDirection.RowReverse },
        };

        /// <summary>
        /// Contains the string-FlexWrapMode mapping.
        /// </summary>
        public static readonly Dictionary<String, FlexWrapMode> FlexWrapModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Nowrap, FlexWrapMode.NoWrap },
            { CssKeywords.Wrap, FlexWrapMode.Wrap },
            { CssKeywords.WrapReverse, FlexWrapMode.WrapReverse },
        };

        /// <summary>
        /// Contains the string-FlexContentMode mapping.
        /// </summary>
        public static readonly Dictionary<String, FlexContentMode> JustifyContentModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.FlexStart, FlexContentMode.Start },
            { CssKeywords.FlexEnd, FlexContentMode.End },
            { CssKeywords.Center, FlexContentMode.Center },
            { CssKeywords.SpaceBetween, FlexContentMode.SpaceBetween },
            { CssKeywords.SpaceAround, FlexContentMode.SpaceAround },
            { CssKeywords.SpaceEvenly, FlexContentMode.SpaceEvenly },
            { CssKeywords.Stretch, FlexContentMode.Stretch },
            { CssKeywords.Normal, FlexContentMode.Stretch },
            { CssKeywords.Start, FlexContentMode.Start },
            { CssKeywords.End, FlexContentMode.End },
            { CssKeywords.Left, FlexContentMode.Start },
            { CssKeywords.Right, FlexContentMode.End },
        };

        /// <summary>
        /// Contains the string-FlexContentMode mapping.
        /// </summary>
        public static readonly Dictionary<String, FlexContentMode> AlignContentModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.FlexStart, FlexContentMode.Start },
            { CssKeywords.FlexEnd, FlexContentMode.End },
            { CssKeywords.Center, FlexContentMode.Center },
            { CssKeywords.SpaceBetween, FlexContentMode.SpaceBetween },
            { CssKeywords.SpaceAround, FlexContentMode.SpaceAround },
            { CssKeywords.Stretch, FlexContentMode.Stretch },
            { CssKeywords.SpaceEvenly, FlexContentMode.SpaceEvenly },
            { CssKeywords.Normal, FlexContentMode.Stretch },
            { CssKeywords.Baseline, FlexContentMode.Baseline },
            { CssKeywords.Start, FlexContentMode.Start },
            { CssKeywords.End, FlexContentMode.End },
        };

        /// <summary>
        /// Contains the string-FlexContentMode mapping.
        /// </summary>
        public static readonly Dictionary<String, FlexContentMode> AlignItemsModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.FlexStart, FlexContentMode.Start },
            { CssKeywords.FlexEnd, FlexContentMode.End },
            { CssKeywords.Center, FlexContentMode.Center },
            { CssKeywords.Baseline, FlexContentMode.Baseline },
            { CssKeywords.Stretch, FlexContentMode.Stretch },
            { CssKeywords.Normal, FlexContentMode.Stretch },
            { CssKeywords.Start, FlexContentMode.Start },
            { CssKeywords.End, FlexContentMode.End },
            { CssKeywords.SelfStart, FlexContentMode.Start },
            { CssKeywords.SelfEnd, FlexContentMode.End },
        };

        /// <summary>
        /// Contains the string-FlexContentMode mapping.
        /// </summary>
        public static readonly Dictionary<String, FlexContentMode> AlignSelfModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Auto, FlexContentMode.Auto },
            { CssKeywords.FlexStart, FlexContentMode.Start },
            { CssKeywords.FlexEnd, FlexContentMode.End },
            { CssKeywords.Center, FlexContentMode.Center },
            { CssKeywords.Baseline, FlexContentMode.Baseline },
            { CssKeywords.Stretch, FlexContentMode.Stretch },
            { CssKeywords.Normal, FlexContentMode.Stretch },
            { CssKeywords.Start, FlexContentMode.Start },
            { CssKeywords.End, FlexContentMode.End },
            { CssKeywords.SelfStart, FlexContentMode.Start },
            { CssKeywords.SelfEnd, FlexContentMode.End },
        };

        /// <summary>
        /// Contains the string-FlexContentMode mapping.
        /// </summary>
        public static readonly Dictionary<String, FlexContentMode> JustifyItemsModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.FlexStart, FlexContentMode.Start },
            { CssKeywords.FlexEnd, FlexContentMode.End },
            { CssKeywords.Center, FlexContentMode.Center },
            { CssKeywords.Baseline, FlexContentMode.Baseline },
            { CssKeywords.Stretch, FlexContentMode.Stretch },
            { CssKeywords.Normal, FlexContentMode.Stretch },
            { CssKeywords.Legacy, FlexContentMode.Auto },
            { CssKeywords.Start, FlexContentMode.Start },
            { CssKeywords.End, FlexContentMode.End },
            { CssKeywords.Left, FlexContentMode.Start },
            { CssKeywords.Right, FlexContentMode.End },
            { CssKeywords.SelfStart, FlexContentMode.Start },
            { CssKeywords.SelfEnd, FlexContentMode.End },
        };

        /// <summary>
        /// Contains the string-FlexContentMode mapping.
        /// </summary>
        public static readonly Dictionary<String, FlexContentMode> JustifySelfModes = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Auto, FlexContentMode.Auto },
            { CssKeywords.FlexStart, FlexContentMode.Start },
            { CssKeywords.FlexEnd, FlexContentMode.End },
            { CssKeywords.Center, FlexContentMode.Center },
            { CssKeywords.Baseline, FlexContentMode.Baseline },
            { CssKeywords.Stretch, FlexContentMode.Stretch },
            { CssKeywords.Normal, FlexContentMode.Stretch },
            { CssKeywords.Start, FlexContentMode.Start },
            { CssKeywords.End, FlexContentMode.End },
            { CssKeywords.Left, FlexContentMode.Start },
            { CssKeywords.Right, FlexContentMode.End },
            { CssKeywords.SelfStart, FlexContentMode.Start },
            { CssKeywords.SelfEnd, FlexContentMode.End },
        };

        /// <summary>
        /// Contains the string-BookmarkState mapping.
        /// </summary>
        public static readonly Dictionary<String, BookmarkState> BookmarkStates = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Open, BookmarkState.Open },
            { CssKeywords.Closed, BookmarkState.Closed },
        };

        /// <summary>
        /// Contains the string-FootnotePolicy mapping.
        /// </summary>
        public static readonly Dictionary<String, FootnotePolicy> FootnotePolicies = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Auto, FootnotePolicy.Auto },
            { CssKeywords.Block, FootnotePolicy.Block },
            { CssKeywords.Line, FootnotePolicy.Line },
        };

        /// <summary>
        /// Contains the string-FootnoteDisplay mapping.
        /// </summary>
        public static readonly Dictionary<String, FootnoteDisplay> FootnoteDisplays = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Block, FootnoteDisplay.Block },
            { CssKeywords.Compact, FootnoteDisplay.Compact },
            { CssKeywords.Inline, FootnoteDisplay.Inline },
        };

        /// <summary>
        /// Contains the string-length mapping.
        /// </summary>
        public static readonly Dictionary<String, Sizing> Sizings = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.FitContent, Sizing.FitContent },
            { CssKeywords.MinContent, Sizing.MinContent},
            { CssKeywords.MaxContent, Sizing.MaxContent },
            { CssKeywords.Stretch, Sizing.Stretch },
        };

        /// <summary>
        /// Contains the string-ContentVisibility mapping.
        /// </summary>
        public static readonly Dictionary<String, Visibility> ContentVisibilities = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Visible, Visibility.Visible },
            { CssKeywords.Hidden, Visibility.Hidden },
            { CssKeywords.Collapse, Visibility.Collapse },
        };

        /// <summary>
        /// Contains the scroll-snap-axis mapping.
        /// </summary>
        public static readonly Dictionary<String, ScrollSnapAxis> ScrollSnapAxises = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.X, ScrollSnapAxis.X },
            { CssKeywords.Y, ScrollSnapAxis.Y },
            { CssKeywords.Block, ScrollSnapAxis.Block },
            { CssKeywords.Inline, ScrollSnapAxis.Inline },
            { CssKeywords.Both, ScrollSnapAxis.Both },
        };

        /// <summary>
        /// Contains the scroll-snap-strictness mapping.
        /// </summary>
        public static readonly Dictionary<String, ScrollSnapStrictness> ScrollSnapStrictnesses = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.Proximity, ScrollSnapStrictness.Proximity},
            { CssKeywords.Mandatory, ScrollSnapStrictness.Mandatory },
        };

        /// <summary>
        /// Contains the scroll-snap-align mapping.
        /// </summary>
        public static readonly Dictionary<String, ScrollSnapAlign> ScrollSnapAlignments = new(StringComparer.OrdinalIgnoreCase)
        {
            { CssKeywords.None, ScrollSnapAlign.None },
            { CssKeywords.Start, ScrollSnapAlign.Start},
            { CssKeywords.End, ScrollSnapAlign.End },
            { CssKeywords.Center, ScrollSnapAlign.Center },
        };
    }
}
