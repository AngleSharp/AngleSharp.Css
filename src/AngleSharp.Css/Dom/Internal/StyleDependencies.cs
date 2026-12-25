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

        private readonly Dictionary<String, KeyDependency> _ids = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<String, KeyDependency> _classes = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<String, KeyDependency> _attributes = new(StringComparer.OrdinalIgnoreCase);
        // the rules whose keys are not in the maps yet: these are only needed once an attribute
        // changes, which never happens to a document that is just rendered once
        private List<RuleInfo>? _pending = new();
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
                if (dependencies.Merge(RuleInfo.Get(rules[i])) || IsConditional(rules[i]))
                {
                    dependencies._volatile[i] = true;
                    dependencies.HasVolatileRules = true;
                }
            }

            return dependencies;
        }

        public KeyDependency? OfId(String? id) => Get(StyleRuleIndex.SubjectKeyKind.Id, id);

        public KeyDependency? OfClass(String? name) => Get(StyleRuleIndex.SubjectKeyKind.Class, name);

        public KeyDependency? OfAttribute(String? name) => Get(StyleRuleIndex.SubjectKeyKind.Attribute, name);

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

        private Dictionary<String, KeyDependency> GetMap(StyleRuleIndex.SubjectKeyKind kind) => kind switch
        {
            StyleRuleIndex.SubjectKeyKind.Id => _ids,
            StyleRuleIndex.SubjectKeyKind.Class => _classes,
            _ => _attributes,
        };

        private KeyDependency? Get(StyleRuleIndex.SubjectKeyKind kind, String? name)
        {
            if (_pending is { } infos)
            {
                _pending = null;

                foreach (var info in infos)
                {
                    foreach (var key in info.Keys)
                    {
                        var map = GetMap(key.Kind);

                        if (!map.TryGetValue(key.Name, out var added))
                        {
                            added = new KeyDependency();
                            map.Add(key.Name, added);
                        }

                        added.Add(key.Position, info.Subjects);
                    }
                }
            }

            return !String.IsNullOrEmpty(name) && GetMap(kind).TryGetValue(name!, out var dependency) ? dependency : null;
        }

        /// <summary>
        /// Adds what a rule depends on.
        /// </summary>
        /// <returns>True if the rule is volatile.</returns>
        private Boolean Merge(RuleInfo info)
        {
            _pending!.Add(info);
            Siblings |= info.Siblings;
            Children |= info.Children;
            Focus |= info.Focus;
            FocusWithin |= info.FocusWithin;
            PopoverOpen |= info.PopoverOpen;
            Modal |= info.Modal;
            return info.IsVolatile;
        }

        /// <summary>
        /// Gets if the rule is in a @scope or @container rule, whose root (or container) depends
        /// on the elements around.
        /// </summary>
        private static Boolean IsConditional(ICssStyleRule rule)
        {
            for (var outer = rule.Parent; outer is not null; outer = outer.Parent)
            {
                if (outer is ICssScopeRule or ICssContainerRule)
                {
                    return true;
                }
            }

            return false;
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

        #region Dependencies

        /// <summary>
        /// Where a key is used, and which elements the rules using it for another element than
        /// their subject may match: .dark .card only concerns the elements with the class card
        /// when an ancestor becomes dark, not all of its descendants.
        /// </summary>
        internal sealed class KeyDependency
        {
            // most keys are only used for the subject itself
            private HashSet<StyleRuleIndex.SubjectKey>? _subjects;
            private Boolean _isAny;
            private Boolean _hasIds;
            private Boolean _hasClasses;
            private Boolean _hasAttributes;

            public KeyPositions Positions { get; private set; }

            public void Add(KeyPositions position, StyleRuleIndex.SubjectKey[]? subjects)
            {
                Positions |= position;

                if (position == KeyPositions.Self || _isAny)
                {
                    return;
                }
                else if (subjects is null)
                {
                    _isAny = true;
                    _subjects = null;
                    return;
                }

                _subjects ??= new HashSet<StyleRuleIndex.SubjectKey>(SubjectComparer.Instance);

                foreach (var subject in subjects)
                {
                    _subjects.Add(subject);
                    _hasIds |= subject.Kind == StyleRuleIndex.SubjectKeyKind.Id;
                    _hasClasses |= subject.Kind == StyleRuleIndex.SubjectKeyKind.Class;
                    _hasAttributes |= subject.Kind == StyleRuleIndex.SubjectKeyKind.Attribute;
                }
            }

            /// <summary>
            /// Gets if the element may be the subject of one of the rules. An element that had
            /// another id, class, or attribute before is marked for this change itself.
            /// </summary>
            public Boolean MayConcern(IElement element)
            {
                if (_isAny)
                {
                    return true;
                }
                else if (_subjects is null)
                {
                    return false;
                }
                else if (_subjects.Contains(new(StyleRuleIndex.SubjectKeyKind.Tag, element.LocalName)))
                {
                    return true;
                }

                if (_hasIds && element.Id is { Length: > 0 } id && _subjects.Contains(new(StyleRuleIndex.SubjectKeyKind.Id, id)))
                {
                    return true;
                }

                if (_hasClasses && element.HasAttribute(AttributeNames.Class))
                {
                    var classes = element.ClassList;

                    for (var i = 0; i < classes.Length; i++)
                    {
                        if (classes[i] is { } name && _subjects.Contains(new(StyleRuleIndex.SubjectKeyKind.Class, name)))
                        {
                            return true;
                        }
                    }
                }

                if (_hasAttributes)
                {
                    foreach (var attribute in element.Attributes)
                    {
                        if (_subjects.Contains(new(StyleRuleIndex.SubjectKeyKind.Attribute, attribute.Name)))
                        {
                            return true;
                        }
                    }
                }

                return false;
            }

            // as the index, which only has to find at least the matching elements
            private sealed class SubjectComparer : IEqualityComparer<StyleRuleIndex.SubjectKey>
            {
                public static readonly SubjectComparer Instance = new();

                public Boolean Equals(StyleRuleIndex.SubjectKey x, StyleRuleIndex.SubjectKey y) =>
                    x.Kind == y.Kind && x.Name.Equals(y.Name, StringComparison.OrdinalIgnoreCase);

                public Int32 GetHashCode(StyleRuleIndex.SubjectKey key) =>
                    unchecked(StringComparer.OrdinalIgnoreCase.GetHashCode(key.Name) * 31 + (Int32)key.Kind);
            }
        }

        /// <summary>
        /// A key a rule refers to, and where the element with it is.
        /// </summary>
        internal readonly struct RuleKey
        {
            public RuleKey(StyleRuleIndex.SubjectKeyKind kind, String name, KeyPositions position)
            {
                Kind = kind;
                Name = name;
                Position = position;
            }

            public StyleRuleIndex.SubjectKeyKind Kind { get; }

            public String Name { get; }

            public KeyPositions Position { get; }
        }

        /// <summary>
        /// What a single rule depends on. As the information for the index this is kept with the
        /// rule: the dependencies are collected again whenever a rule is inserted somewhere.
        /// </summary>
        internal sealed class RuleInfo
        {
            private List<RuleKey>? _keys;

            private RuleInfo(ICssStyleRule rule)
            {
                var analysis = new Analysis(this, rule);
                analysis.AddRule(rule, KeyPositions.Self, 0);
                analysis.AddNested(rule.Rules, 0);

                // a nested rule may have any other subject
                Subjects = rule.Rules.Length == 0 && StyleRuleIndex.SelectorInfo.Get(rule).Keys is { } keys &&
                    Array.TrueForAll(keys, m => m.Relation == StyleRuleIndex.KeyRelation.Self && m.Kind != StyleRuleIndex.SubjectKeyKind.Root) ? keys : null;

                if (IsVolatile)
                {
                    // the analysis may have given up early, but which elements have the rule as a
                    // candidate must be known: only these match it again (see VolatileMatches)
                    AddCandidateKeys(rule);
                }
            }

            /// <summary>
            /// Gets the information, which is only kept if nothing but the selector of the rule
            /// decides about it.
            /// </summary>
            public static RuleInfo Get(ICssStyleRule rule)
            {
                if (rule is CssStyleRule styleRule && rule.Rules.Length == 0 && styleRule.GetNestingParent() is null)
                {
                    return styleRule.DependencyInfo ??= new RuleInfo(rule);
                }

                return new RuleInfo(rule);
            }

            public IReadOnlyList<RuleKey> Keys => (IReadOnlyList<RuleKey>?)_keys ?? Array.Empty<RuleKey>();

            /// <summary>
            /// Gets the keys of which a matching element has at least one, or null if any
            /// element may match.
            /// </summary>
            public StyleRuleIndex.SubjectKey[]? Subjects { get; }

            public Boolean IsVolatile { get; set; }

            public KeyPositions Siblings { get; set; }

            public KeyPositions Children { get; set; }

            public KeyPositions Focus { get; set; }

            public KeyPositions FocusWithin { get; set; }

            public KeyPositions PopoverOpen { get; set; }

            public KeyPositions Modal { get; set; }

            public void AddKey(StyleRuleIndex.SubjectKeyKind kind, String name, KeyPositions position)
            {
                if (!String.IsNullOrEmpty(name))
                {
                    (_keys ??= new List<RuleKey>(2)).Add(new RuleKey(kind, name, position));
                }
            }

            /// <summary>
            /// Adds the keys an element needs to have the rule as a candidate in the index.
            /// </summary>
            private void AddCandidateKeys(ICssStyleRule rule)
            {
                if (rule.Rules.Length > 0 || StyleRuleIndex.SelectorInfo.Get(rule).Keys is not { } keys)
                {
                    // a candidate for every element
                    return;
                }

                foreach (var key in keys)
                {
                    if (key.Kind is StyleRuleIndex.SubjectKeyKind.Id or StyleRuleIndex.SubjectKeyKind.Class or StyleRuleIndex.SubjectKeyKind.Attribute)
                    {
                        AddKey(key.Kind, key.Name, key.Relation switch
                        {
                            StyleRuleIndex.KeyRelation.Parent => KeyPositions.Parent,
                            StyleRuleIndex.KeyRelation.Ancestor => KeyPositions.Ancestor,
                            _ => KeyPositions.Self,
                        });
                    }
                }
            }
        }

        #endregion

        #region Analysis

        /// <summary>
        /// Collects the dependencies of a rule, its nested rules, and the rules they are nested in.
        /// </summary>
        private sealed class Analysis
        {
            private readonly RuleInfo _target;
            private readonly ICssStyleRule _rule;

            public Analysis(RuleInfo target, ICssStyleRule rule)
            {
                _target = target;
                _rule = rule;
            }

            public Boolean IsVolatile
            {
                get => _target.IsVolatile;
                set => _target.IsVolatile = value;
            }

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

                if (rule != _rule && IsConditional(rule))
                {
                    IsVolatile = true;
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

            public RuleInfo Target => _target;

            // looked up on demand, as most selectors have no arguments to look into
            public ICssSelectorParser? Parser => _rule.Owner?.Context?.GetService<ICssSelectorParser>();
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
                _analysis.Target.AddKey(StyleRuleIndex.SubjectKeyKind.Id, value, _position);
            }

            void ISelectorVisitor.Class(String name)
            {
                _analysis.Target.AddKey(StyleRuleIndex.SubjectKeyKind.Class, name, _position);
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

                _analysis.Target.AddKey(StyleRuleIndex.SubjectKeyKind.Attribute, local, _position);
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
                    _analysis.Target.AddKey(StyleRuleIndex.SubjectKeyKind.Attribute, AttributeNames.Href, _position);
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
