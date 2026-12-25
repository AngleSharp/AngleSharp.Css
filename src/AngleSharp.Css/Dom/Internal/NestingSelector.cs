#nullable enable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The nesting selector &amp; (CSS Nesting 1, 4). It is what the style rule it is nested in
    /// matches, including the rules that one is nested in. Without such a rule it is the scope,
    /// i.e., the root of the @scope rule or of the document, with no specificity.
    /// The rule is looked up when matching, as a rule may be moved to another one.
    /// </summary>
    sealed class NestingSelector : ISelector
    {
        private readonly CssRule _holder;
        private readonly Boolean _isScope;
        private Priority? _specificity;

        /// <summary>
        /// Creates the selector for the selector text of the given rule.
        /// </summary>
        /// <param name="holder">The rule whose selector holds the reference.</param>
        /// <param name="isScope">If it is always the scope, as in the limit of a @scope rule.</param>
        public NestingSelector(CssRule holder, Boolean isScope = false)
        {
            _holder = holder;
            _isScope = isScope;
        }

        public String Text => "&";

        /// <summary>
        /// Gets the rule the selector refers to, if any.
        /// </summary>
        public CssStyleRule? Rule => _isScope ? null : _holder.GetNestingParent();

        // asked for on demand, each level would ask all references of the one above again
        public Priority Specificity => _specificity ??= Rule?.ReferenceSpecificity ?? Priority.Zero;

        public void Accept(ISelectorVisitor visitor)
        {
            // Right now we have nothing here.
        }

        public Boolean Match(IElement element, IElement? scope)
        {
            var rule = Rule;

            if (_holder is CssScopeRule && !_isScope)
            {
                // the start of a scope refers to what is outside of it
                scope = null;
            }

            if (rule is not null)
            {
                return rule.TryMatchReference(element, scope, out _);
            }

            var subject = element is PseudoElement pseudo ? pseudo.Host : element;
            return subject == (scope ?? element.Owner?.DocumentElement);
        }

        #region Parsing

        private static readonly Char[] Combinators = new[] { Symbols.GreaterThan, Symbols.Plus, Symbols.Tilde };

        private static readonly ConditionalWeakTable<DefaultAttributeSelectorFactory, Object> Prepared = new();

        // creates what the & is in the selector that is parsed on this thread, if there is one
        [ThreadStatic]
        private static Func<ISelector>? _create;

        /// <summary>
        /// Lets the factory ask for what the &amp; is in the selector parsed right now. This is
        /// only registered once: the factory is shared by everything parsed with a context, also
        /// in parallel, so it must not change for each selector.
        /// </summary>
        public static void Prepare(DefaultAttributeSelectorFactory factory)
        {
            if (Prepared.TryGetValue(factory, out _))
            {
                return;
            }

            lock (Prepared)
            {
                if (!Prepared.TryGetValue(factory, out _))
                {
                    var previous = factory.Unregister("&");
                    // what the factory gives without a registration, e.g. for querySelector("&")
                    var standard = factory.Create("&", String.Empty, String.Empty, null, true);
                    factory.Register("&", (name, value, prefix, mode) =>
                        _create?.Invoke() ?? previous?.Invoke(name, value, prefix, mode) ?? standard);
                    Prepared.Add(factory, factory);
                }
            }
        }

        /// <summary>
        /// Checks if the selector text needs to be parsed by this class.
        /// </summary>
        public static Boolean IsNeeded(String text, Boolean isRelative) =>
            text.IndexOf(Symbols.Ampersand) >= 0 || (isRelative && text.IndexOfAny(Combinators) >= 0);

        /// <summary>
        /// Parses a selector that may refer to the parent of the rule holding it.
        /// </summary>
        /// <param name="context">The context with the services.</param>
        /// <param name="text">The text of the selector.</param>
        /// <param name="isRelative">If it is relative to a parent, e.g., may start with a combinator.</param>
        /// <param name="create">Creates what the &amp; is.</param>
        /// <returns>The selector, or null if it is invalid.</returns>
        public static ISelector? Parse(IBrowsingContext context, String text, Boolean isRelative, Func<ISelector> create)
        {
            var absolute = isRelative ? MakeAbsolute(text) : text;
            var factory = context.GetService<DefaultAttributeSelectorFactory>();
            // The parser of the context keeps the selectors it parsed by their text, but an &
            // refers to the parent of a certain rule.
            var parser = absolute.IndexOf(Symbols.Ampersand) >= 0 ?
                context.OriginalServices.OfType<Func<IBrowsingContext, ICssSelectorParser>>().LastOrDefault()?.Invoke(context) :
                null;

            if (factory is null || parser is null)
            {
                return context.GetService<ICssSelectorParser>()?.ParseSelector(absolute);
            }

            Prepare(factory);
            var previous = _create;
            _create = create;

            try
            {
                return parser.ParseSelector(absolute);
            }
            finally
            {
                _create = previous;
            }
        }

        /// <summary>
        /// Gives the selectors of the list their implied &amp; (CSS Nesting 1, 3): the ones
        /// starting with a combinator, and the ones without an &amp;. The latter is left to the
        /// rule if it is the case for all of them, so that its selector stays as it was written.
        /// </summary>
        private static String MakeAbsolute(String text)
        {
            var starts = new List<Int32>();
            var isImplied = new List<Boolean>();
            var isExplicit = false;
            var hasReference = false;
            var isStart = true;
            var depth = 0;

            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];

                if (c == Symbols.Solidus && i + 1 < text.Length && text[i + 1] == Symbols.Asterisk)
                {
                    var end = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    i = end < 0 ? text.Length : end + 1;
                    continue;
                }

                if (isStart)
                {
                    if (c.IsSpaceCharacter())
                    {
                        continue;
                    }

                    var isCombinator = c is Symbols.GreaterThan or Symbols.Plus or Symbols.Tilde;
                    starts.Add(i);
                    isImplied.Add(true);
                    isExplicit |= isCombinator;
                    hasReference = isCombinator;
                    isStart = false;
                }

                switch (c)
                {
                    case Symbols.ReverseSolidus:
                        i++;
                        break;
                    case Symbols.DoubleQuote:
                    case Symbols.SingleQuote:
                        for (i++; i < text.Length && text[i] != c; i++)
                        {
                            if (text[i] == Symbols.ReverseSolidus)
                            {
                                i++;
                            }
                        }

                        break;
                    case Symbols.RoundBracketOpen:
                    case Symbols.SquareBracketOpen:
                        depth++;
                        break;
                    case Symbols.RoundBracketClose:
                    case Symbols.SquareBracketClose:
                        depth--;
                        break;
                    case Symbols.Comma when depth == 0:
                        isStart = true;
                        break;
                    case Symbols.Ampersand:
                        isExplicit = true;

                        if (!hasReference)
                        {
                            isImplied[isImplied.Count - 1] = false;
                        }

                        break;
                }
            }

            if (!isExplicit)
            {
                return text;
            }

            var result = StringBuilderPool.Obtain();
            var copied = 0;

            for (var i = 0; i < starts.Count; i++)
            {
                if (isImplied[i])
                {
                    result.Append(text, copied, starts[i] - copied).Append("& ");
                    copied = starts[i];
                }
            }

            return result.Append(text, copied, text.Length - copied).ToPool();
        }

        #endregion
    }
}
