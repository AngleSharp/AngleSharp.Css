#nullable disable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using System;
    using System.IO;

    /// <summary>
    /// Represents a CSS rule.
    /// </summary>
    abstract class CssRule : ICssRule
    {
        #region Fields
        
        private readonly CssRuleType _type;

        private ICssStyleSheet _owner;
        private ICssRule _parent;

        #endregion

        #region ctor

        internal CssRule(ICssStyleSheet owner, CssRuleType type)
        {
            _owner = owner;
            _type = type;
        }

        #endregion

        #region Properties

        public String CssText
        {
            get => this.ToCss();
            set
            {
                var rule = ParseText(value);

                if (rule == null)
                    throw new DomException(DomError.Syntax);

                if (rule.Type != _type)
                    throw new DomException(DomError.InvalidModification);

                ReplaceWith(rule);
            }
        }

        public ICssRule Parent
        {
            get => _parent;
            set
            {
                _parent = value;

                if (value != null)
                {
                    _owner = _parent.Owner;
                }
            }
        }

        public ICssStyleSheet Owner
        {
            get
            {
                // a rule nested in another one moves with it, e.g., to the sheet of replaceSync
                var rule = this;

                while (rule._parent is CssRule parent)
                {
                    rule = parent;
                }

                return rule._owner;
            }
            set => _owner = value;
        }

        public CssRuleType Type => _type;

        public ICssParser Parser => Owner.Context.GetService<ICssParser>();

        #endregion

        #region Methods

        /// <summary>
        /// Gets the descriptor that is only known in this rule, or null if there is none.
        /// </summary>
        internal virtual DeclarationInfo GetDescriptor(String name) => null;

        public void SetParent(ICssRule rule)
        {
            _parent = rule;
            _owner = rule?.Owner;
        }

        public void SetOwner(ICssStyleSheet sheet)
        {
            _parent = null;
            _owner = sheet;
        }

        public abstract void ToCss(TextWriter writer, IStyleFormatter formatter);

        #endregion

        #region Nesting

        /// <summary>
        /// Gets the closest style rule this rule is nested in, which its selector is relative to.
        /// Group rules in between do not matter, except for @scope, whose rules are relative to
        /// the scope.
        /// </summary>
        internal CssStyleRule GetNestingParent()
        {
            var parent = Parent;

            while (parent is CssGroupingRule and not CssScopeRule)
            {
                parent = parent.Parent;
            }

            return parent as CssStyleRule;
        }

        /// <summary>
        /// Gets the closest @scope rule this rule is in.
        /// </summary>
        internal CssScopeRule GetScopeRule()
        {
            var parent = Parent;

            while (parent is not null and not CssScopeRule)
            {
                parent = parent.Parent;
            }

            return parent as CssScopeRule;
        }

        #endregion

        #region Helpers

        protected abstract void ReplaceWith(ICssRule rule);

        /// <summary>
        /// Parses the text of a rule of this kind.
        /// </summary>
        protected virtual ICssRule ParseText(String ruleText) => Parser.ParseRule(Owner, ruleText);

        protected ISelector ParseSelector(String selectorText)
        {
            var parser = Owner.Context.GetService<ICssSelectorParser>();
            return parser.ParseSelector(selectorText);
        }

        #endregion
    }
}
