#nullable disable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Declarations;
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using System;
    using System.Diagnostics;
    using System.IO;

    /// <summary>
    /// Represents the @page rule.
    /// </summary>
    [DebuggerDisplay(null, Name = "CssPageRule ({SelectorText})")]
    sealed class CssPageRule : CssGroupingRule, ICssPageRule
    {
        #region Fields

        private readonly CssStyleDeclaration _style;
        private ISelector _selector;

        #endregion

        #region ctor

        internal CssPageRule(ICssStyleSheet owner)
            : base(owner, CssRuleType.Page)
        {
            _style = new CssStyleDeclaration(this);
        }

        #endregion

        #region Properties

        public String SelectorText
        {
            get => _selector?.Text;
            set
            {
                // an invalid selector is ignored, otherwise the rule would apply to all pages
                if (PageSelector.IsEmpty(value))
                {
                    _selector = null;
                }
                else if ((PageSelector.Parse(value) ?? ParseSelector(value)) is { } selector)
                {
                    _selector = selector;
                }
            }
        }

        public ISelector Selector => _selector;

        ICssStyleDeclaration ICssPageRule.Style => _style;

        public CssStyleDeclaration Style => _style;

        #endregion

        #region Methods

        internal void SetInvalidSelector(String selectorText)
        {
            _selector = new InvalidSelector(selectorText);
        }

        protected override void ReplaceWith(ICssRule rule)
        {
            var newRule = (ICssPageRule)rule;
            _selector = newRule.Selector;
            _style.ReplaceDeclarations(newRule.Style);
            base.ReplaceWith(rule);
        }

        internal override DeclarationInfo GetDescriptor(String name) => PageDescriptors.Get(name);

        protected override ICssRule ParseNestedRule(String ruleText) => ParseMarginRule(Parser, Owner, ruleText);

        /// <summary>
        /// Parses the rule of a margin box, which is only known within an @page rule.
        /// </summary>
        internal static ICssRule ParseMarginRule(ICssParser parser, ICssStyleSheet owner, String ruleText)
        {
            var page = parser.ParseRule(owner, String.Concat(RuleNames.Page, " { ", ruleText, " }")) as CssPageRule;
            return page is { Rules.Length: 1, Style.Length: 0 } ? page.Rules[0] : null;
        }

        public override void ToCss(TextWriter writer, IStyleFormatter formatter)
        {
            var rules = NestedBlock.ToCss(formatter, _style, GetFormattableRules());
            writer.Write(formatter.Rule(RuleNames.Page, SelectorText, rules));
        }

        #endregion

        #region Selector

        class InvalidSelector : ISelector
        {
            private readonly String _text;

            public InvalidSelector(String text)
            {
                _text = text;
            }

            public String Text => _text;

            public Priority Specificity => Priority.Zero;

            public void Accept(ISelectorVisitor visitor)
            {
            }

            public Boolean Match(IElement element, IElement scope) => false;
        }

        #endregion
    }
}
