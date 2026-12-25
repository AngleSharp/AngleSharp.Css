namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Values;
    using AngleSharp.Dom;
    using System;
    using System.Collections;
    using System.Collections.Generic;

    /// <summary>
    /// Represents an array like structure containing CSS rules.
    /// </summary>
    sealed class CssRuleList : ICssRuleList
    {
        #region Fields

        private readonly List<ICssRule> _rules;
        // what the list belongs to (see CssStyleVersion): a sheet or a rule
        private readonly ICssStyleSheet? _sheet;
        private readonly ICssRule? _rule;
        // the comments in the list, which are only there for the serialization
        private Int32 _comments;
        // the rules without the comments, created on demand if there are any (see GetVisibleRules)
        private List<ICssRule>? _visible;

        #endregion

        #region ctor

        internal CssRuleList(ICssStyleSheet sheet)
        {
            _rules = new List<ICssRule>();
            _sheet = sheet;
        }

        internal CssRuleList(ICssRule rule)
        {
            _rules = new List<ICssRule>();
            _rule = rule;
        }

        #endregion

        #region Index

        public ICssRule this[Int32 index] => GetRuleAt(index);

        #endregion

        #region Properties

        public Boolean HasDeclarativeRules
        {
            get
            {
                for (var i = 0; i < _rules.Count; i++)
                {
                    if (IsDeclarativeRule(_rules[i]))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public Int32 Length => _rules.Count - _comments;

        #endregion

        #region Methods

        public void Clear()
        {
            _rules.Clear();
            _comments = 0;
            _visible = null;
            Advance();
            CssPropertyRegistryCache.Invalidate();
        }

        public void RemoveAt(Int32 index)
        {
            if (index < 0 || index >= Length)
                throw new DomException(DomError.IndexSizeError);

            var rule = this[index];

            if (rule.Type == CssRuleType.Namespace && HasDeclarativeRules)
                throw new DomException(DomError.InvalidState);

            Remove(rule);
        }

        public void Remove(ICssRule rule)
        {
            if (rule != null)
            {
                var index = _rules.IndexOf(rule);

                if (index >= 0)
                {
                    _rules.RemoveAt(index);
                    Count(rule, -1);
                    Invalidate(rule);
                }
            }
        }

        public void Insert(Int32 index, ICssRule rule)
        {
            if (rule == null)
                throw new DomException(DomError.Syntax);

            if (rule.Type == CssRuleType.Charset)
                throw new DomException(DomError.Syntax);

            if (index > Length || index < 0)
                throw new DomException(DomError.IndexSizeError);

            if (rule.Type == CssRuleType.Namespace && HasDeclarativeRules)
                throw new DomException(DomError.InvalidState);

            var actualIndex = GetActualIndex(index);

            if (actualIndex == _rules.Count)
            {
                _rules.Add(rule);
            }
            else
            {
                _rules.Insert(actualIndex, rule);
            }

            Count(rule, 1);

            Invalidate(rule);
        }

        public void Add(ICssRule rule)
        {
            if (rule != null)
            {
                _rules.Add(rule);
                Count(rule, 1);
                Invalidate(rule);
            }
        }

        public void AddRange(IEnumerable<ICssRule> rules)
        {
            if (rules is null)
            {
                return;
            }

            foreach (var rule in rules)
            {
                _rules.Add(rule);
                Count(rule, 1);
            }

            Advance();
            CssPropertyRegistryCache.Invalidate();
        }

        /// <summary>
        /// Marks the registered custom properties as outdated, unless the rule cannot hold
        /// a @property rule, i.e., is a style rule (whose nested rules are not registered).
        /// </summary>
        private void Advance()
        {
            if (_sheet is not null)
            {
                CssStyleVersion.Advance(_sheet);
            }
            else
            {
                CssStyleVersion.Advance(_rule);
            }
        }

        private void Invalidate(ICssRule rule)
        {
            // e.g. a rule nested in a style rule, which the signature of a collection misses
            Advance();

            if (rule is not ICssStyleRule)
            {
                CssPropertyRegistryCache.Invalidate();
            }
        }

        internal IEnumerable<IStyleFormattable> GetFormattables() => _rules;

        #endregion

        #region Implemented Interface

        public IEnumerator<ICssRule> GetEnumerator()
        {
            for (var i = 0; i < _rules.Count; i++)
            {
                var rule = _rules[i];

                if (!IsCommentRule(rule))
                {
                    yield return rule;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        #endregion

        #region Helper

        private static Boolean IsDeclarativeRule(ICssRule rule)
        {
            var type = rule.Type;
            return type != CssRuleType.Import && type != CssRuleType.Charset && type != CssRuleType.Namespace && type != CssRuleType.Comment;
        }

        private static Boolean IsCommentRule(ICssRule rule) => rule.Type == CssRuleType.Comment;

        private ICssRule GetRuleAt(Int32 index)
        {
            var rules = GetVisibleRules();

            if (index < 0 || index >= rules.Count)
            {
                throw new DomException(DomError.IndexSizeError);
            }

            return rules[index];
        }

        /// <summary>
        /// Gets the rules without the comments. Walking the rules by their index is common (e.g.,
        /// by a script), so this must not look through all rules for each of them.
        /// </summary>
        private List<ICssRule> GetVisibleRules()
        {
            if (_comments == 0)
            {
                return _rules;
            }

            return _visible ??= _rules.FindAll(rule => !IsCommentRule(rule));
        }

        /// <summary>
        /// Follows a rule that was added to (1) or removed from (-1) the list.
        /// </summary>
        private void Count(ICssRule rule, Int32 change)
        {
            _visible = null;

            if (IsCommentRule(rule))
            {
                _comments += change;
            }
        }

        private Int32 GetActualIndex(Int32 visibleIndex)
        {
            if (visibleIndex < 0)
            {
                throw new DomException(DomError.IndexSizeError);
            }

            if (_comments == 0)
            {
                return visibleIndex <= _rules.Count ? visibleIndex : throw new DomException(DomError.IndexSizeError);
            }

            var visible = 0;

            for (var i = 0; i < _rules.Count; i++)
            {
                if (IsCommentRule(_rules[i]))
                {
                    continue;
                }

                if (visible == visibleIndex)
                {
                    return i;
                }

                visible++;
            }

            return visibleIndex == visible ? _rules.Count : throw new DomException(DomError.IndexSizeError);
        }

        #endregion
    }
}
