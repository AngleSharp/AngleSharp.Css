#nullable disable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using AngleSharp.Text;
    using System;
    using System.Diagnostics;
    using System.IO;

    /// <summary>
    /// Represents a CSS @container rule.
    /// </summary>
    [DebuggerDisplay(null, Name = "CssContainerRule ({ConditionText})")]
    sealed class CssContainerRule : CssConditionRule, ICssContainerRule
    {
        #region Fields

        private String _containerName;
        private String _containerQuery;
        private ContainerCondition _condition;

        #endregion

        #region ctor

        internal CssContainerRule(ICssStyleSheet owner)
            : base(owner, CssRuleType.Container)
        {
        }

        #endregion

        #region Properties

        public String ConditionText
        {
            get
            {
                if (String.IsNullOrEmpty(_containerName))
                {
                    return _containerQuery ?? String.Empty;
                }

                if (String.IsNullOrEmpty(_containerQuery))
                {
                    return _containerName;
                }

                return String.Concat(_containerName, " ", _containerQuery);
            }
            set => SetConditionText(value, throwOnError: true);
        }

        public String ContainerName => _containerName ?? String.Empty;

        public String ContainerQuery => _containerQuery ?? String.Empty;

        /// <summary>
        /// Gets the parsed query, or null if there is none or it is invalid.
        /// </summary>
        internal ContainerCondition Condition => _condition;

        #endregion

        #region Methods

        public Boolean SetConditionText(String value, Boolean throwOnError)
        {
            CssStyleVersion.Advance(this);
            if (!TryParseCondition(value, out var name, out var query))
            {
                if (throwOnError)
                {
                    throw new DomException(DomError.Syntax);
                }

                return false;
            }

            _containerName = name;
            _containerQuery = query;
            _condition = ContainerConditionParser.Parse(query);
            return true;
        }

        protected override void ReplaceWith(ICssRule rule)
        {
            base.ReplaceWith(rule);
            var newRule = (CssContainerRule)rule;
            _containerName = newRule._containerName;
            _containerQuery = newRule._containerQuery;
            _condition = newRule._condition;
        }

        public override void ToCss(TextWriter writer, IStyleFormatter formatter)
        {
            var rules = ToCssBlock(formatter);
            writer.Write(formatter.Rule(RuleNames.Container, ConditionText, rules));
        }

        private static Boolean TryParseCondition(String value, out String name, out String query)
        {
            name = String.Empty;
            query = String.Empty;
            var text = value?.Trim() ?? String.Empty;

            if (text.Length == 0)
            {
                return false;
            }

            var source = new StringSource(text);
            var candidateName = source.ParseCustomIdent();

            // a function, e.g. style(--x), or a keyword starts the query
            if (candidateName is not null && source.Current != Symbols.RoundBracketOpen && !candidateName.Isi(CssKeywords.None) &&
                !candidateName.Isi(CssKeywords.Not) && !candidateName.Isi(CssKeywords.And) && !candidateName.Isi(CssKeywords.Or))
            {
                source.SkipSpacesAndComments();
                name = candidateName;
                query = text.Substring(source.Index).Trim();
                return true;
            }

            query = text;
            return true;
        }

        #endregion
    }
}
