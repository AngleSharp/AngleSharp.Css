#nullable disable
namespace AngleSharp.Css.Dom
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Represents the CSSGroupingRule interface.
    /// </summary>
    abstract class CssGroupingRule : CssRule, ICssGroupingRule
    {
        #region Fields

        private readonly CssRuleList _rules;

        #endregion

        #region ctor

        internal CssGroupingRule(ICssStyleSheet owner, CssRuleType type)
            : base(owner, type)
        {
            _rules = new CssRuleList(this);
        }

        #endregion

        #region Properties

        public ICssRuleList Rules => _rules;

        #endregion

        #region Methods

        protected override void ReplaceWith(ICssRule rule)
        {
            var newRule = (ICssGroupingRule)rule;
            ReplaceWith(newRule.Rules);
        }

        protected void ReplaceWith(IEnumerable<ICssRule> rules)
        {
            _rules.Clear();

            foreach (var rule in rules)
            {
                Add(rule);
            }
        }

        public Int32 Insert(String ruleText, Int32 index)
        {
            var rule = ParseNestedRule(ruleText);
            _rules.Insert(index, rule);
            rule.SetParent(this);

            if (rule is CssStyleRule { Selector: not null } style && (style.GetNestingParent() is not null || style.GetScopeRule() is not null))
            {
                // now that the parent is known, e.g. for a rule starting with a combinator
                style.SelectorText = style.SelectorText;
            }

            return index;
        }

        public void RemoveAt(Int32 index)
        {
            if (index >= 0 && index < _rules.Length)
            {
                var rule = _rules[index];
                Remove(rule);
            }
        }

        public void Add(ICssRule rule)
        {
            _rules.Add(rule);
            rule.SetParent(this);
        }

        public void Remove(ICssRule rule)
        {
            _rules.Remove(rule);
            rule.SetParent(null);
        }

        /// <summary>
        /// Parses the text of a rule to insert.
        /// </summary>
        protected virtual ICssRule ParseNestedRule(String ruleText) => Parser.ParseRule(Owner, ruleText);

        protected IEnumerable<IStyleFormattable> GetFormattableRules() => _rules.GetFormattables();

        /// <summary>
        /// Serializes the rules, and the declarations directly in the group rule.
        /// </summary>
        protected String ToCssBlock(IStyleFormatter formatter) => NestedBlock.ToCss(formatter, null, GetFormattableRules());

        #endregion
    }
}
