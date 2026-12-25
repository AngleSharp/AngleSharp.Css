#nullable enable annotations
#nullable disable warnings
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css;
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;

    /// <summary>
    /// Represents a CSS style rule.
    /// </summary>
    [DebuggerDisplay(null, Name = "CssStyleRule ({SelectorText})")]
    sealed class CssStyleRule : CssRule, ICssStyleRule, ISelectorVisitor
    {
        #region Fields

        private readonly CssStyleDeclaration _style;
        private readonly CssRuleList _rules;
        private ISelector _selector;
        private ISelector[] _selectorList;
        private Boolean[] _selectorListTargetsPseudo;
        private Boolean _selectorTargetsPseudo;
        private Boolean _nested;
        private StyleRuleIndex.SelectorInfo _indexInfo;

        #endregion

        #region ctor

        internal CssStyleRule(ICssStyleSheet owner)
            : base(owner, CssRuleType.Style)
        {
            _style = new CssStyleDeclaration(this);
            _rules = new CssRuleList(this);
            _selectorList = null;
        }

        #endregion

        #region Properties

        public Boolean IsNested
        {
            get => _nested;
            set => _nested = value;
        }

        public ISelector Selector
        {
            get => _selector;
            private set => ChangeSelector(value);
        }

        public String SelectorText
        {
            get => _selector?.Text;
            set => ChangeSelector(ParseSelector(value));
        }

        /// <summary>
        /// Sets the selector of a nested rule. The parser of the context keeps the selectors it
        /// parsed by their text, but an &amp; refers to the parent of this very rule.
        /// </summary>
        internal void SetNestedSelectorText(String selectorText)
        {
            var context = Owner.Context;
            var creator = selectorText.IndexOf(Symbols.Ampersand) >= 0 ?
                context.OriginalServices.OfType<Func<IBrowsingContext, ICssSelectorParser>>().LastOrDefault() :
                null;
            ChangeSelector(creator is not null ? creator.Invoke(context).ParseSelector(selectorText) : ParseSelector(selectorText));
        }

        ICssStyleDeclaration ICssStyleRule.Style => _style;

        public CssStyleDeclaration Style => _style;

        public ICssRuleList Rules => _rules;

        internal StyleRuleIndex.SelectorInfo IndexInfo
        {
            get => _indexInfo;
            set => _indexInfo = value;
        }

        #endregion

        #region Methods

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

        internal void SetInvalidSelector(String selectorText)
        {
            _selector = new InvalidSelector(selectorText);
        }

        protected override void ReplaceWith(ICssRule rule)
        {
            var newRule = (ICssStyleRule)rule;
            ChangeSelector(newRule.Selector);
            _style.SetDeclarations(newRule.Style);
        }

        public Boolean TryMatch(IElement element, IElement? scope, out Priority specificity)
        {
            specificity = Priority.Zero;
            scope ??= element?.Owner!.DocumentElement;
            // A pseudo-element only gets the rules whose selector targets a pseudo-element;
            // a rule matching the host itself must not apply to its pseudo-elements.
            var isPseudo = element is IPseudoElement;

            // a rule in @scope applies to the elements in a scope, which is what :scope means
            if (Parent is CssScopeRule scopeRule)
            {
                var subject = element is PseudoElement pseudo ? pseudo.Host : element;

                if (subject is null || !scopeRule.TryGetScopeRoot(subject, out var root))
                {
                    return false;
                }

                scope = root;
            }

            if (!_nested && Parent is CssStyleRule parent)
            {
                using (NestedMatches.Begin())
                {
                    var pe = element;

                    do
                    {
                        if (pe == scope)
                        {
                            return false;
                        }

                        pe = pe.ParentElement;

                        if (pe is null)
                        {
                            return false;
                        }
                    }
                    while (!parent.TryMatchAsParent(pe, scope, out specificity));
                }
            }

            if (_selectorList is not null)
            {
                // Already ordered by descending specificity when the selector was
                // assigned - sorting here would repeat the work for every single
                // element the rule is matched against.
                for (var i = 0; i < _selectorList.Length; i++)
                {
                    var selector = _selectorList[i];

                    if ((!isPseudo || _selectorListTargetsPseudo[i]) && selector.Match(element, scope))
                    {
                        specificity += selector.Specificity;
                        return true;
                    }
                }

                // The list as a whole matches exactly if one of its items does.
                return false;
            }

            if (_selector is not null && (!isPseudo || _selectorTargetsPseudo) && _selector.Match(element, scope))
            {
                specificity += _selector.Specificity;
                return true;
            }

            return false;
        }

        private Boolean TryMatchAsParent(IElement element, IElement? scope, out Priority specificity)
        {
            if (!NestedMatches.TryGet(this, element, scope, out var matches, out specificity))
            {
                matches = TryMatch(element, scope, out specificity);
                NestedMatches.Set(this, element, scope, matches, specificity);
            }

            return matches;
        }

        /// <summary>
        /// Matches the rule of a shadow tree against its host. The host is featureless
        /// there, i.e. only a selector whose subject is a :host compound matches it.
        /// </summary>
        internal Boolean TryMatchHost(IElement host, out Priority specificity)
        {
            specificity = Priority.Zero;

            if (_nested || Parent is CssStyleRule)
            {
                return false;
            }

            var selectors = _selectorList ?? (_selector is not null ? new[] { _selector } : Array.Empty<ISelector>());

            foreach (var selector in selectors)
            {
                if (selector.Text.StartsWith(":host", StringComparison.OrdinalIgnoreCase) && selector.Match(host, host))
                {
                    specificity = selector.Specificity;
                    return true;
                }
            }

            return false;
        }

        public override void ToCss(TextWriter writer, IStyleFormatter formatter)
        {
            var block = _style.ToCssBlock(formatter);
            writer.Write(formatter.Rule(SelectorText, null, block));
        }

        #endregion

        #region Selector

        internal void ChangeSelector(ISelector value)
        {
            // the selectors of nested rules are not in the signature of a collection
            CssStyleVersion.Advance(this);
            _selectorList = null;
            _selectorListTargetsPseudo = null;
            _indexInfo = null;
            _selector = value;
            _selectorTargetsPseudo = PseudoElementSubjectVisitor.TargetsPseudoElement(value);
            value?.Accept(this);
        }

        void ISelectorVisitor.Attribute(string name, string op, string value)
        {
        }

        void ISelectorVisitor.Type(string name)
        {
        }

        void ISelectorVisitor.Id(string value)
        {
        }

        void ISelectorVisitor.Child(string name, int step, int offset, ISelector selector)
        {
        }

        void ISelectorVisitor.Class(string name)
        {
        }

        void ISelectorVisitor.PseudoClass(string name)
        {
        }

        void ISelectorVisitor.PseudoElement(string name)
        {
        }

        void ISelectorVisitor.List(IEnumerable<ISelector> selectors)
        {
            // OrderByDescending is stable, so selectors of equal specificity keep
            // their declared order - same as when this ran per match attempt.
            _selectorList = selectors.OrderByDescending(m => m.Specificity).ToArray();
            _selectorListTargetsPseudo = _selectorList.Select(PseudoElementSubjectVisitor.TargetsPseudoElement).ToArray();
        }

        void ISelectorVisitor.Combinator(IEnumerable<ISelector> selectors, IEnumerable<string> symbols)
        {
        }

        void ISelectorVisitor.Many(IEnumerable<ISelector> selectors)
        {
        }

        /// <summary>
        /// Matches nothing, i.e., what &amp; refers to in a rule without a (valid) selector.
        /// </summary>
        internal static readonly ISelector NoSelector = new InvalidSelector(String.Empty);

        sealed class InvalidSelector : ISelector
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
