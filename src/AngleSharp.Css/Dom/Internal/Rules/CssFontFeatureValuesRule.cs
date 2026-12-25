#nullable disable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;

    /// <summary>
    /// Represents the @font-feature-values rule.
    /// </summary>
    [DebuggerDisplay(null, Name = "CssFontFeatureValuesRule ({FamilyName})")]
    sealed class CssFontFeatureValuesRule : CssDescriptorRule, ICssFontFeatureValuesRule
    {
        #region Fields

        private static readonly HashSet<String> FeatureNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "@annotation",
            "@character-variant",
            "@historical-forms",
            "@ornaments",
            "@styleset",
            "@stylistic",
            "@swash",
        };

        private readonly List<FeatureBlock> _features;

        #endregion

        #region ctor

        internal CssFontFeatureValuesRule(ICssStyleSheet owner)
            : base(owner, CssRuleType.FontFeatureValues, RuleNames.FontFeatureValues)
        {
            _features = new List<FeatureBlock>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the family name argument.
        /// </summary>
        public String FamilyName { get; set; }

        String ICssFontFeatureValuesRule.Family
        {
            get => FamilyName;
            set => FamilyName = value;
        }

        protected override String PreludeText => FamilyName;

        /// <summary>
        /// Gets if there is neither a descriptor nor a named value.
        /// </summary>
        internal Boolean IsEmpty => Length == 0 && _features.TrueForAll(m => m.Length == 0);

        #endregion

        #region Methods

        /// <summary>
        /// Checks if the name of an at-rule (with the @) is the one of a block of feature values.
        /// </summary>
        public static Boolean IsFeatureBlock(String ruleName) => FeatureNames.Contains(ruleName);

        /// <summary>
        /// Adds a block of feature values, e.g. @styleset.
        /// </summary>
        public CssDescriptorRule AddFeatures(String ruleName)
        {
            var block = new FeatureBlock(Owner, ruleName.ToLowerInvariant());
            block.SetParent(this);
            _features.Add(block);
            return block;
        }

        protected override Boolean IsValidDescriptor(String name, String value) =>
            name.Equals(PropertyNames.FontDisplay, StringComparison.OrdinalIgnoreCase) || Owner.Context.IsAllowingUnknownDeclarations();

        protected override void ReplaceWith(ICssRule rule)
        {
            var newRule = (CssFontFeatureValuesRule)rule;
            FamilyName = newRule.FamilyName;
            ReplaceWith((ICssProperties)newRule);
            _features.Clear();

            foreach (var block in newRule._features)
            {
                block.SetParent(this);
                _features.Add(block);
            }
        }

        protected override String ToCssBlock(IStyleFormatter formatter) =>
            NestedBlock.ToCss(formatter, base.ToCssBlock(formatter), Length > 0, _features);

        #endregion

        #region Features

        /// <summary>
        /// The named values of a feature, e.g. @styleset { nice-style: 12 }. This is no rule in
        /// the CSSOM, but it is written like one.
        /// </summary>
        private sealed class FeatureBlock : CssDescriptorRule
        {
            public FeatureBlock(ICssStyleSheet owner, String ruleName)
                : base(owner, CssRuleType.Unknown, ruleName)
            {
            }

            protected override String PreludeText => null;

            protected override void ReplaceWith(ICssRule rule) => ReplaceWith((ICssProperties)rule);
        }

        #endregion
    }
}
