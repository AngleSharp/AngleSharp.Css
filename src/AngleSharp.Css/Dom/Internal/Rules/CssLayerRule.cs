#nullable disable
namespace AngleSharp.Css.Dom
{
    using System;
    using System.Diagnostics;
    using System.IO;

    /// <summary>
    /// Represents a CSS @layer rule.
    /// </summary>
    [DebuggerDisplay(null, Name = "CssLayerRule ({Name})")]
    sealed class CssLayerRule : CssGroupingRule, ICssLayerRule
    {
        internal CssLayerRule(ICssStyleSheet owner)
            : base(owner, CssRuleType.Layer)
        {
        }

        private String _name;

        public String Name
        {
            get => _name;
            set
            {
                CssStyleVersion.Advance(this);
                _name = value;
            }
        }

        public Boolean IsStatement { get; set; }

        protected override void ReplaceWith(ICssRule rule)
        {
            var newRule = (ICssLayerRule)rule;
            Name = newRule.Name;
            IsStatement = newRule.IsStatement;
            base.ReplaceWith(rule);
        }

        public override void ToCss(TextWriter writer, IStyleFormatter formatter)
        {
            if (IsStatement)
            {
                writer.Write(formatter.Rule(RuleNames.Layer, Name));
                return;
            }

            var rules = ToCssBlock(formatter);
            writer.Write(formatter.Rule(RuleNames.Layer, Name, rules));
        }
    }
}
