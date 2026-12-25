#nullable enable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Where an element whose key (id, class, or attribute) a selector refers to is, seen from
    /// the subject of the selector: a change of the key on an element hence may change what
    /// matches the element itself, its following siblings, its children, the children of its
    /// following siblings, its descendants, or the descendants of its following siblings.
    /// </summary>
    [Flags]
    enum KeyPositions
    {
        None = 0,
        Self = 1,
        Sibling = 2,
        Parent = 4,
        ParentSibling = 8,
        Ancestor = 16,
        AncestorSibling = 32,
        // e.g. behind a column combinator: anything may be changed
        Unknown = 64,
    }

    /// <summary>
    /// What the rules of a collection depend on, which tells which elements a change of the DOM
    /// may restyle (see RenderStyleCache): the keys the selectors refer to, by where they are,
    /// and the positions of the compounds that depend on the siblings (e.g. :first-child or
    /// a + b) or the children (:empty) of an element. A rule whose selector depends on a state
    /// that changes without the DOM changing (e.g. :hover or :checked), or on more than the
    /// keys tell (e.g. :has() or @scope), is volatile: an element that it may match (i.e. that
    /// has it as a candidate in the index) is matched again for every render.
    /// </summary>
    sealed class StyleDependencies
    {
        #region Fields

        // looked into once the arguments of a pseudo-class have nested this deep; as with the
        // index, deeper selectors give up, i.e., the rule is volatile
        private const Int32 MaxDepth = 8;

        // the pseudo-classes only depending on the position of an element among its siblings
        private static readonly HashSet<String> SiblingPseudoClasses = new(StringComparer.OrdinalIgnoreCase)
        {
            PseudoClassNames.FirstChild,
            PseudoClassNames.LastChild,
            PseudoClassNames.OnlyChild,
            PseudoClassNames.FirstOfType,
            PseudoClassNames.LastOfType,
            "only-of-type",
        };

        // the other pseudo-classes whose matches are followed: by the DOM (:empty, :link by the
        // href), or by the state RenderStyleCache compares (the focus, popovers, and modals)
        private static readonly HashSet<String> FollowedPseudoClasses = new(StringComparer.OrdinalIgnoreCase)
        {
            PseudoClassNames.Empty,
            PseudoClassNames.Root,
            PseudoClassNames.Link,
            PseudoClassNames.Visited,
            "any-link",
            "fullscreen",
            PseudoClassNames.Focus,
            "focus-visible",
            "focus-within",
            "popover-open",
            "modal",
        };

        // the pseudo-classes whose arguments are matched against the element itself
        private static readonly String[] MatchingFunctions = new[]
        {
            PseudoClassNames.Is,
            PseudoClassNames.Where,
            PseudoClassNames.Matches,
            PseudoClassNames.Not,
        };

        private readonly Dictionary<String, KeyPositions> _ids = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<String, KeyPositions> _classes = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<String, KeyPositions> _attributes = new(StringComparer.OrdinalIgnoreCase);
        private readonly Boolean[] _volatile;

        #endregion

        #region ctor

        private StyleDependencies(Int32 count)
        {
            _volatile = new Boolean[count];
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the positions of the compounds depending on the siblings of an element, i.e.,
        /// which are changed for the children of an element whose children change.
        /// </summary>
        public KeyPositions Siblings { get; private set; }

        /// <summary>
        /// Gets the positions of the compounds depending on the children of an element (:empty),
        /// i.e., which are changed for an element whose children change.
        /// </summary>
        public KeyPositions Children { get; private set; }

        /// <summary>
        /// Gets the positions of the compounds depending on the focus (:focus, :focus-visible).
        /// </summary>
        public KeyPositions Focus { get; private set; }

        /// <summary>
        /// Gets the positions of the compounds depending on the focus of a descendant, too.
        /// </summary>
        public KeyPositions FocusWithin { get; private set; }

        /// <summary>
        /// Gets the positions of the compounds depending on a popover being shown.
        /// </summary>
        public KeyPositions PopoverOpen { get; private set; }

        /// <summary>
        /// Gets the positions of the compounds depending on a dialog being shown as a modal.
        /// </summary>
        public KeyPositions Modal { get; private set; }

        /// <summary>
        /// Gets for each rule of the collection (by its index) if it is volatile.
        /// </summary>
        public Boolean[] VolatileRules => _volatile;

        /// <summary>
        /// Gets if any rule is volatile.
        /// </summary>
        public Boolean HasVolatileRules { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// Analyzes the given rules of a collection (see StyleCollection.GetRules).
        /// </summary>
        public static StyleDependencies Create(IReadOnlyList<ICssStyleRule> rules)
        {
            var dependencies = new StyleDependencies(rules.Count);

            for (var i = 0; i < rules.Count; i++)
            {
                var analysis = new Analysis(dependencies, rules[i]);
                analysis.AddRule(rules[i], KeyPositions.Self, 0);
                analysis.AddNested(rules[i].Rules, 0);

                if (analysis.IsVolatile)
                {
                    dependencies._volatile[i] = true;
                    dependencies.HasVolatileRules = true;
                }
            }

            return dependencies;
        }

        public KeyPositions OfId(String? id) => Get(_ids, id);

        public KeyPositions OfClass(String? name) => Get(_classes, name);

        public KeyPositions OfAttribute(String? name) => Get(_attributes, name);

        /// <summary>
        /// Gets if a forced state (see PseudoClassStateStore) of the given pseudo-class changes
        /// matches beyond the volatile rules: the rules of the pseudo-classes whose matches are
        /// followed otherwise (e.g. by the DOM) are not volatile.
        /// </summary>
        public static Boolean IsFollowed(String pseudoClass) =>
            SiblingPseudoClasses.Contains(pseudoClass) || FollowedPseudoClasses.Contains(pseudoClass) ||
            pseudoClass.StartsWith("nth-", StringComparison.OrdinalIgnoreCase);

        #endregion

        #region Helpers

        private static KeyPositions Get(Dictionary<String, KeyPositions> map, String? key) =>
            !String.IsNullOrEmpty(key) && map.TryGetValue(key!, out var positions) ? positions : KeyPositions.None;

        private static void Add(Dictionary<String, KeyPositions> map, String key, KeyPositions position)
        {
            map.TryGetValue(key, out var positions);
            map[key] = positions | position;
        }

        /// <summary>
        /// Where an element is that is at the given position relative to an element at the
        /// outer position (relative to the subject), e.g. the parent of a sibling is the parent.
        /// </summary>
        internal static KeyPositions Compose(KeyPositions outer, KeyPositions inner)
        {
            if (outer == KeyPositions.Self)
            {
                return inner;
            }
            else if (inner == KeyPositions.Self)
            {
                return outer;
            }
            else if (outer == KeyPositions.Unknown || inner == KeyPositions.Unknown)
            {
                return KeyPositions.Unknown;
            }

            // a sibling shares the parent and the ancestors
            if (outer == KeyPositions.Sibling)
            {
                return inner;
            }

            var outerIsParent = outer == KeyPositions.Parent || outer == KeyPositions.ParentSibling;

            return inner switch
            {
                KeyPositions.Sibling => outerIsParent ? KeyPositions.ParentSibling : KeyPositions.AncestorSibling,
                KeyPositions.Parent or KeyPositions.Ancestor => KeyPositions.Ancestor,
                _ => KeyPositions.AncestorSibling,
            };
        }

        private static KeyPositions Step(String combinator)
        {
            if (combinator == CombinatorSymbols.Child)
            {
                return KeyPositions.Parent;
            }
            else if (combinator == CombinatorSymbols.Descendant)
            {
                return KeyPositions.Ancestor;
            }
            else if (combinator == CombinatorSymbols.Adjacent || combinator == CombinatorSymbols.Sibling)
            {
                return KeyPositions.Sibling;
            }

            return KeyPositions.Unknown;
        }

        #endregion

        #region Analysis

        /// <summary>
        /// Collects the dependencies of a rule, its nested rules, and the rules they are nested in.
        /// </summary>
        private sealed class Analysis
        {
            private readonly StyleDependencies _target;
            private readonly ICssSelectorParser? _parser;

            public Analysis(StyleDependencies target, ICssStyleRule rule)
            {
                _target = target;
                _parser = rule.Owner?.Context?.GetService<ICssSelectorParser>();
            }

            public Boolean IsVolatile { get; set; }

            /// <summary>
            /// Adds the selector of the rule at the given position, and the one of the rule it
            /// is nested in: without a reference (&amp;) the parent matches an ancestor.
            /// </summary>
            public void AddRule(ICssStyleRule rule, KeyPositions position, Int32 depth)
            {
                if (depth > MaxDepth)
                {
                    IsVolatile = true;
                    return;
                }

                // the root of a scope, or a container, depends on the elements around
                for (var outer = rule.Parent; outer is not null; outer = outer.Parent)
                {
                    if (outer is ICssScopeRule or ICssContainerRule)
                    {
                        IsVolatile = true;
                        break;
                    }
                }

                if (rule.Selector is { } selector)
                {
                    Add(selector, position, depth);
                }

                if (rule is CssStyleRule { IsNested: false } style && style.GetNestingParent() is { } parent)
                {
                    AddRule(parent, Compose(position, KeyPositions.Ancestor), depth + 1);
                }
            }

            /// <summary>
            /// Adds the rules nested in a style rule, which are matched on their own, also in
            /// conditional group rules (see StyleCollectionExtensions.MapNestedPriorities).
            /// </summary>
            public void AddNested(ICssRuleList rules, Int32 depth)
            {
                if (depth > MaxDepth)
                {
                    IsVolatile = true;
                    return;
                }

                foreach (var rule in rules)
                {
                    switch (rule)
                    {
                        case ICssStyleRule style:
                            AddRule(style, KeyPositions.Self, depth + 1);
                            AddNested(style.Rules, depth + 1);
                            break;
                        case ICssGroupingRule group:
                            AddNested(group.Rules, depth + 1);
                            break;
                    }
                }
            }

            public void Add(ISelector selector, KeyPositions position, Int32 depth)
            {
                if (depth > MaxDepth)
                {
                    IsVolatile = true;
                    return;
                }

                switch (selector)
                {
                    case NestingSelector reference:
                        // & is the rule it is nested in, at the same element (or the root)
                        if (reference.Rule is { } referenced)
                        {
                            AddRule(referenced, position, depth + 1);
                        }

                        break;
                    case NestedDeclarationsSelector declarations:
                        if (declarations.Rule is { } outerRule)
                        {
                            AddRule(outerRule, position, depth + 1);
                        }

                        break;
                    default:
                        selector.Accept(new Visitor(this, position, depth));
                        break;
                }
            }

            public void AddKey(Dictionary<String, KeyPositions> map, String name, KeyPositions position)
            {
                if (!String.IsNullOrEmpty(name))
                {
                    StyleDependencies.Add(map, name, position);
                }
            }

            public StyleDependencies Target => _target;

            public ICssSelectorParser? Parser => _parser;
        }

        private sealed class Visitor : ISelectorVisitor
        {
            private readonly Analysis _analysis;
            private readonly KeyPositions _position;
            private readonly Int32 _depth;

            public Visitor(Analysis analysis, KeyPositions position, Int32 depth)
            {
                _analysis = analysis;
                _position = position;
                _depth = depth;
            }

            void ISelectorVisitor.Id(String value)
            {
                _analysis.AddKey(_analysis.Target._ids, value, _position);
            }

            void ISelectorVisitor.Class(String name)
            {
                _analysis.AddKey(_analysis.Target._classes, name, _position);
            }

            void ISelectorVisitor.Type(String name)
            {
                // the name of an element does not change
            }

            void ISelectorVisitor.Attribute(String name, String op, String? value)
            {
                var local = name.IndexOf('|') is var bar and >= 0 ? name.Substring(bar + 1) : name;

                if (local.Length == 0 || local == "*" || local.IndexOf('\\') >= 0)
                {
                    // any attribute (or one whose name is escaped) may be the one
                    _analysis.IsVolatile = true;
                    return;
                }

                _analysis.AddKey(_analysis.Target._attributes, local, _position);
            }

            void ISelectorVisitor.Child(String name, Int32 step, Int32 offset, ISelector selector)
            {
                _analysis.Target.Siblings |= _position;

                // :nth-child(2n of .a) depends on the keys of the siblings
                if (selector is not null && selector.Text != "*" && selector.Text.Length > 0)
                {
                    _analysis.IsVolatile = true;
                }
            }

            void ISelectorVisitor.PseudoClass(String name)
            {
                var open = name.IndexOf('(');
                var baseName = open < 0 ? name : name.Substring(0, open);

                if (open < 0 && SiblingPseudoClasses.Contains(baseName))
                {
                    _analysis.Target.Siblings |= _position;
                }
                else if (open < 0 && baseName.Isi(PseudoClassNames.Empty))
                {
                    _analysis.Target.Children |= _position;
                }
                else if (open < 0 && baseName.Isi(PseudoClassNames.Root))
                {
                    // the document element stays the document element without a change of the children
                }
                else if (open < 0 && (baseName.Isi(PseudoClassNames.Link) || baseName.Isi(PseudoClassNames.Visited) || baseName.Isi("any-link")))
                {
                    // a link is an element of a kind with an href (nothing is visited)
                    _analysis.AddKey(_analysis.Target._attributes, AttributeNames.Href, _position);
                }
                else if (open < 0 && baseName.Isi("fullscreen"))
                {
                    // nothing is shown in fullscreen, unless forced
                }
                else if (open < 0 && (baseName.Isi(PseudoClassNames.Focus) || baseName.Isi("focus-visible")))
                {
                    _analysis.Target.Focus |= _position;
                }
                else if (open < 0 && baseName.Isi("focus-within"))
                {
                    _analysis.Target.FocusWithin |= _position;
                }
                else if (open < 0 && baseName.Isi("popover-open"))
                {
                    _analysis.Target.PopoverOpen |= _position;
                }
                else if (open < 0 && baseName.Isi("modal"))
                {
                    _analysis.Target.Modal |= _position;
                }
                else if (open > 0 && name[name.Length - 1] == ')' && MatchingFunctions.Any(m => m.Isi(baseName)))
                {
                    var arguments = name.Substring(open + 1, name.Length - open - 2);

                    if (arguments.IndexOf(Symbols.Ampersand) >= 0)
                    {
                        // the text does not tell what the & is
                        _analysis.IsVolatile = true;
                        return;
                    }

                    var selector = _analysis.Parser?.ParseSelector(arguments);

                    if (selector is null)
                    {
                        _analysis.IsVolatile = true;
                    }
                    else
                    {
                        // the arguments are matched against the element at this position
                        _analysis.Add(selector, _position, _depth + 1);
                    }
                }
                else
                {
                    // e.g. :hover, :checked, :focus, :lang(), :has(), or one of a script
                    _analysis.IsVolatile = true;
                }
            }

            void ISelectorVisitor.PseudoElement(String name)
            {
            }

            void ISelectorVisitor.List(IEnumerable<ISelector> selectors)
            {
                foreach (var selector in selectors)
                {
                    _analysis.Add(selector, _position, _depth + 1);
                }
            }

            void ISelectorVisitor.Combinator(IEnumerable<ISelector> selectors, IEnumerable<String> symbols)
            {
                var compounds = selectors.ToList();
                var combinators = symbols.ToList();
                var position = _position;

                for (var i = compounds.Count - 1; i >= 0; i--)
                {
                    _analysis.Add(compounds[i], position, _depth + 1);

                    if (i > 0)
                    {
                        var step = i - 1 < combinators.Count ? Step(combinators[i - 1]) : KeyPositions.Unknown;

                        // the compound right of + or ~ depends on its preceding siblings
                        if (step == KeyPositions.Sibling)
                        {
                            _analysis.Target.Siblings |= position;
                        }

                        position = Compose(position, step);
                    }
                }
            }

            void ISelectorVisitor.Many(IEnumerable<ISelector> selectors)
            {
                foreach (var selector in selectors)
                {
                    _analysis.Add(selector, _position, _depth + 1);
                }
            }
        }

        #endregion
    }
}
