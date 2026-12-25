#nullable disable
namespace AngleSharp.Css.Dom
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;

    /// <summary>
    /// Represents the rule of a margin box in an @page rule, e.g. @top-left.
    /// </summary>
    [DebuggerDisplay(null, Name = "CssMarginRule ({Name})")]
    sealed class CssMarginRule : CssRule, ICssMarginRule
    {
        #region Fields

        private static readonly HashSet<String> Names = new(StringComparer.OrdinalIgnoreCase)
        {
            "@top-left-corner",
            "@top-left",
            "@top-center",
            "@top-right",
            "@top-right-corner",
            "@bottom-left-corner",
            "@bottom-left",
            "@bottom-center",
            "@bottom-right",
            "@bottom-right-corner",
            "@left-top",
            "@left-middle",
            "@left-bottom",
            "@right-top",
            "@right-middle",
            "@right-bottom",
        };

        private readonly CssStyleDeclaration _style;
        private String _ruleName;

        #endregion

        #region ctor

        internal CssMarginRule(ICssStyleSheet owner, String ruleName)
            : base(owner, CssRuleType.Margin)
        {
            _style = new CssStyleDeclaration(this);
            _ruleName = ruleName.ToLowerInvariant();
        }

        #endregion

        #region Properties

        // the @ is not part of the name (CSSOM, 6.4.7)
        public String Name => _ruleName.Substring(1);

        ICssStyleDeclaration ICssMarginRule.Style => _style;

        public CssStyleDeclaration Style => _style;

        #endregion

        #region Methods

        /// <summary>
        /// Checks if the name of an at-rule (with the @) is the one of a margin box.
        /// </summary>
        public static Boolean IsMarginBox(String ruleName) => Names.Contains(ruleName);

        protected override ICssRule ParseText(String ruleText) => CssPageRule.ParseMarginRule(Parser, Owner, ruleText);

        protected override void ReplaceWith(ICssRule rule)
        {
            var newRule = (CssMarginRule)rule;
            _ruleName = newRule._ruleName;
            _style.ReplaceDeclarations(newRule.Style);
        }

        public override void ToCss(TextWriter writer, IStyleFormatter formatter)
        {
            var rules = _style.ToCssBlock(formatter);
            writer.Write(formatter.Rule(_ruleName, null, rules));
        }

        #endregion
    }
}
