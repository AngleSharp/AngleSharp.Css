namespace AngleSharp.Css.Dom
{
    using AngleSharp.Attributes;

    /// <summary>
    /// The set of possible CSS rules.
    /// </summary>
    [DomName("CSSRule")]
    public enum CssRuleType : byte
    {
        /// <summary>
        /// The rule is not known and cannot be used.
        /// </summary>
        Unknown = 0,
        /// <summary>
        /// A standard style rule.
        /// </summary>
        [DomName("STYLE_RULE")]
        Style = 1,
        /// <summary>
        /// Defines a @charset rule.
        /// </summary>
        [DomName("CHARSET_RULE")]
        Charset = 2,
        /// <summary>
        /// The @import rule.
        /// </summary>
        [DomName("IMPORT_RULE")]
        Import = 3,
        /// <summary>
        /// An @media rule.
        /// </summary>
        [DomName("MEDIA_RULE")]
        Media = 4,
        /// <summary>
        /// This is for defining @font-face rule.
        /// </summary>
        [DomName("FONT_FACE_RULE")]
        FontFace = 5,
        /// <summary>
        /// In printing we require the @page rule.
        /// </summary>
        [DomName("PAGE_RULE")]
        Page = 6,
        /// <summary>
        /// For animations @keyframes is very important.
        /// </summary>
        [DomName("KEYFRAMES_RULE")]
        Keyframes = 7,
        /// <summary>
        /// Keyframes require one or more @keyframe rule(s) to be used.
        /// </summary>
        [DomName("KEYFRAME_RULE")]
        Keyframe = 8,
        /// <summary>
        /// The rule of a margin box in an @page rule, e.g. @top-left.
        /// </summary>
        [DomName("MARGIN_RULE")]
        Margin = 9,
        /// <summary>
        /// Declaring namespaces is possible @namespace.
        /// </summary>
        [DomName("NAMESPACE_RULE")]
        Namespace = 10,
        /// <summary>
        /// The @counter-style rule for styling counters.
        /// </summary>
        [DomName("COUNTER_STYLE_RULE")]
        CounterStyle = 11,
        /// <summary>
        /// Checking for CSS support using @support.
        /// </summary>
        [DomName("SUPPORTS_RULE")]
        Supports = 12,
        /// <summary>
        /// Changing document (location) specific rules with @document.
        /// </summary>
        [DomName("DOCUMENT_RULE")]
        Document = 13,
        /// <summary>
        /// This @font-feature-values is still very complicated.
        /// </summary>
        [DomName("FONT_FEATURE_VALUES_RULE")]
        FontFeatureValues = 14,
        /// <summary>
        /// Defines the @viewport rule for responsive design.
        /// </summary>
        [DomName("VIEWPORT_RULE")]
        Viewport = 15,
        /// <summary>
        /// Creating a CSS region with @region.
        /// </summary>
        [DomName("REGION_STYLE_RULE")]
        RegionStyle = 16,
        /// <summary>
        /// Represents a @container rule.
        /// </summary>
        [DomName("CONTAINER_RULE")]
        Container = 17,
        /// <summary>
        /// Represents a @layer rule.
        /// </summary>
        [DomName("LAYER_RULE")]
        Layer = 18,
        /// <summary>
        /// Represents a @scope rule.
        /// </summary>
        [DomName("SCOPE_RULE")]
        Scope = 19,
        /// <summary>
        /// Represents a @property rule.
        /// </summary>
        [DomName("PROPERTY_RULE")]
        Property = 20,
        /// <summary>
        /// Represents a @starting-style rule.
        /// </summary>
        [DomName("STARTING_STYLE_RULE")]
        StartingStyle = 21,
        /// <summary>
        /// Represents a @view-transition rule.
        /// </summary>
        [DomName("VIEW_TRANSITION_RULE")]
        ViewTransition = 22,
        /// <summary>
        /// Represents a @position-try rule.
        /// </summary>
        [DomName("POSITION_TRY_RULE")]
        PositionTry = 23,
        /// <summary>
        /// Represents a @font-palette-values rule.
        /// </summary>
        [DomName("FONT_PALETTE_VALUES_RULE")]
        FontPaletteValues = 24,
        /// <summary>
        /// Represents a @color-profile rule.
        /// </summary>
        [DomName("COLOR_PROFILE_RULE")]
        ColorProfile = 25,
        /// <summary>
        /// Represents a CSS comment node rule.
        /// </summary>
        [DomName("COMMENT_RULE")]
        Comment = 64,
    }
}
