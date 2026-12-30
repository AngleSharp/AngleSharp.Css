#nullable enable
namespace AngleSharp.Css
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.RenderTree;
    using AngleSharp.Css.Values;
    using AngleSharp.Dom;
    using AngleSharp.Html.Dom;
    using AngleSharp.Svg.Dom;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// A set of useful extension methods for the StyleCollection class.
    /// </summary>
    public static class StyleCollectionExtensions
    {
        #region Methods

        /// <summary>
        /// Generates the style collection for the given window object.
        /// </summary>
        /// <param name="window">The window to host the style collection.</param>
        /// <param name="renderDevice">The device to get the style collection for.</param>
        /// <returns>The device-bound style collection.</returns>
        public static IStyleCollection GetStyleCollection(this IWindow window, IRenderDevice renderDevice)
        {
            var document = window.Document;
            var ctx = document.Context;
            var defaultStyleSheetProvider = ctx.GetServices<ICssDefaultStyleSheetProvider>();
            var defaultSheets = defaultStyleSheetProvider.Select(m => m.Default).Where(m => m != null);
            var currentSheets = document.GetEffectiveStyleSheets();
            return new StyleCollection(defaultSheets, currentSheets, renderDevice, document: document);
        }

        /// <summary>
        /// Generates the style collection for the tree of the given shadow root: its elements are
        /// styled by the rules of its own style sheets (and the user agent's), scoped to its host,
        /// like the render tree styles them.
        /// </summary>
        /// <param name="shadowRoot">The shadow root whose elements are styled.</param>
        /// <param name="renderDevice">The device to get the style collection for.</param>
        /// <returns>The device-bound style collection.</returns>
        public static IStyleCollection GetStyleCollection(this IShadowRoot shadowRoot, IRenderDevice renderDevice)
        {
            var host = shadowRoot.Host;
            var ctx = host.Owner?.Context ?? throw new InvalidOperationException("The shadow root must be associated with a browsing context.");
            var defaultStyleSheetProvider = ctx.GetServices<ICssDefaultStyleSheetProvider>();
            var defaultSheets = defaultStyleSheetProvider.Select(m => m.Default).Where(m => m != null).ToList();
            var shadowSheets = shadowRoot.GetEffectiveStyleSheets().ToList();
            return new StyleCollection(defaultSheets, shadowSheets, renderDevice, host)
            {
                OuterProvider = () => (host.GetRoot() is IShadowRoot outerRoot ? outerRoot.GetStyleCollection(renderDevice) :
                    host.Owner?.DefaultView?.GetStyleCollection(renderDevice)) as StyleCollection,
            };
        }

        /// <summary>
        /// Computes the declarations for the given element in the context of
        /// the specified styling rules.
        /// </summary>
        /// <param name="styles">The styles to use.</param>
        /// <param name="element">The element that is questioned.</param>
        /// <param name="pseudoSelector">The optional pseudo selector to use.</param>
        /// <returns>The style declaration containing all the declarations.</returns>
        public static ICssStyleDeclaration ComputeDeclarations(this IStyleCollection styles, IElement element, String? pseudoSelector = null)
            => GetComputedDeclarations(styles, element, pseudoSelector);

        /// <summary>
        /// Gets the declarations for the given element in the context of
        /// the specified styling rules.
        /// </summary>
        /// <param name="styles">The styles to use.</param>
        /// <param name="element">The element that is questioned.</param>
        /// <param name="pseudoSelector">The optional pseudo selector to use.</param>
        /// <returns>The style declaration containing all the declarations.</returns>
        public static ICssStyleDeclaration GetDeclarations(this IStyleCollection styles, IElement element, String? pseudoSelector = null)
        {
            var ctx = element.Owner?.Context;
            var declarations = new CssStyleDeclaration(ctx);
            var ancestors = element.GetAncestors().OfType<IElement>();
            var conditional = styles is StyleCollection { HasConditions: true } collection ? collection : null;
            // the ancestors are computed once for all of them, not for each of them again
            var scope = conditional is not null ? ComputeScope(element, conditional) : null;

            if (!String.IsNullOrEmpty(pseudoSelector))
            {
                element = element.Pseudo(pseudoSelector!.TrimStart(':')) ?? element;
            }

            declarations.SetDeclarations(ComputeExplicit(element, element is IPseudoElement ? scope : scope?.Parent));

            foreach (var ancestor in ancestors)
            {
                scope = scope?.Parent;
                declarations.UpdateDeclarations(ComputeExplicit(ancestor, scope?.Parent));
            }

            return declarations;

            ICssStyleDeclaration ComputeExplicit(IElement node, ContainerScope? parent) =>
                styles.ComputeExplicitStyle(node, null, out _, conditional is not null ? new RuleConditions(node, conditional, () => parent) : null);
        }

        private static ICssStyleDeclaration GetComputedDeclarations(IStyleCollection styles, IElement element, String? pseudoSelector)
        {
            var ctx = element.Owner?.Context;
            ICssStyleDeclaration? parent = null;
            var nodes = new Stack<IElement>();

            if (!String.IsNullOrEmpty(pseudoSelector))
            {
                var pseudoElement = element.Pseudo(pseudoSelector!.TrimStart(':'));

                if (pseudoElement is not null)
                {
                    nodes.Push(pseudoElement);
                }
            }

            nodes.Push(element);

            foreach (var ancestor in element.GetAncestors().OfType<IElement>())
            {
                nodes.Push(ancestor);
            }

            var collection = styles as StyleCollection;
            var scope = default(ContainerScope);

            while (nodes.Count > 0)
            {
                var node = nodes.Pop();
                // the root of a shadow tree finds its host on its own
                var parentScope = scope;
                var getParent = parentScope is not null ? () => parentScope : default(Func<ContainerScope?>);
                var conditions = collection is { HasConditions: true } ? new RuleConditions(node, collection, getParent) : null;
                parent = ComputeStyle(styles, node, parent, conditions, getParent);

                if (collection is not null)
                {
                    scope = CreateScope(node, parent, collection, parentScope);
                }
            }

            return parent!;
        }

        /// <summary>
        /// Computes the style of an element from its explicit style and the one of its parent.
        /// </summary>
        private static ICssStyleDeclaration ComputeStyle(IStyleCollection styles, IElement node, ICssStyleDeclaration? parent, RuleConditions? conditions, Func<ContainerScope?>? getParent = null)
        {
            // a shadow host is also styled by the :host rules of its shadow tree
            var explicitStyle = node is not IPseudoElement && node.ShadowRoot is { } shadowRoot && styles is StyleCollection &&
                shadowRoot.GetStyleCollection(styles.Device) is StyleCollection shadowStyles
                ? styles.ComputeHostStyle(shadowStyles, node, conditions)
                : styles.ComputeExplicitStyle(node, null, out _, conditions);
            return ComputeStyle(styles, node, parent, explicitStyle, getParent);
        }

        private static ICssStyleDeclaration ComputeStyle(IStyleCollection styles, IElement node, ICssStyleDeclaration? parent, ICssStyleDeclaration explicitStyle, Func<ContainerScope?>? getParent)
        {
            if (getParent is null && styles is StyleCollection collection)
            {
                getParent = () => ComputeParentScope(node, collection);
            }

            var context = new CssComputeContext(styles.Device, node.Owner?.Context, explicitStyle, parent, (styles as StyleCollection)?.GetRegistrations(), getParent);
            return explicitStyle.PrepareComputedDeclarations(parent!, context).Compute(context).Blockify(node, parent);
        }

        private static ContainerScope CreateScope(IElement element, ICssStyleDeclaration style, StyleCollection styles, ContainerScope? parent) =>
            new(element, style, styles, () => parent ?? ComputeParentScope(element, styles));

        /// <summary>
        /// Computes the parent of the element (for the root of a shadow tree its host, for a
        /// pseudo-element the originating element) and its ancestors, which the conditions of
        /// @container rules and the container units refer to.
        /// </summary>
        internal static ContainerScope? ComputeParentScope(IElement element, StyleCollection styles)
        {
            if (element is IPseudoElement pseudo)
            {
                return pseudo.GetHost() is { } origin ? ComputeScope(origin, styles) : null;
            }
            else if (element.ParentElement is { } parent)
            {
                return ComputeScope(parent, styles);
            }

            return element.Parent is IShadowRoot { Host: { } host } && styles.Outer is { } outer ? ComputeScope(host, outer) : null;
        }

        private static ContainerScope ComputeScope(IElement element, StyleCollection styles)
        {
            var nodes = new Stack<IElement>();
            var scope = default(ContainerScope);

            for (var node = element; node is not null; node = node.ParentElement)
            {
                nodes.Push(node);
            }

            while (nodes.Count > 0)
            {
                var node = nodes.Pop();
                var parentScope = scope ?? ComputeParentScope(node, styles);
                var conditions = styles.HasConditions ? new RuleConditions(node, styles, () => parentScope) : null;
                scope = CreateScope(node, ComputeStyle(styles, node, parentScope?.Style, conditions, () => parentScope), styles, parentScope);
            }

            return scope!;
        }

        /// <summary>
        /// Computes the cascaded style, i.e. merges the explicit style of the element with
        /// the style from the parent.
        /// </summary>
        /// <param name="styles">The style rules to apply.</param>
        /// <param name="element">The element to compute the cascade for.</param>
        /// <param name="parent">The potential parent for the cascade.</param>
        /// <returns>Returns the cascaded read-only style declaration.</returns>
        public static ICssStyleDeclaration ComputeCascadedStyle(this IStyleCollection styles, IElement element, ICssStyleDeclaration parent)
        {
            var declarations = (CssStyleDeclaration)styles.ComputeExplicitStyle(element);
            declarations.UpdateDeclarations(parent);
            return declarations;
        }

        /// <summary>
        /// Computes the explicit style, i.e., orders the rules after specificity.
        /// Two rules with the same specificity are ordered according to their appearance. The more
        /// recent declaration wins. Inheritance is not taken into account.
        /// </summary>
        /// <param name="styles">The style rules to apply.</param>
        /// <param name="element">The element to compute the cascade for.</param>
        /// <returns>Returns the explicit read-only style declaration.</returns>
        public static ICssStyleDeclaration ComputeExplicitStyle(this IStyleCollection styles, IElement element) =>
            ComputeExplicitStyle(styles, element, null, out _);

        /// <summary>
        /// Computes the explicit style like ComputeExplicitStyle, and gives the matches of the
        /// rules that may match the element (its candidates) and are volatile (see
        /// StyleDependencies), or null if none of them is.
        /// </summary>
        internal static ICssStyleDeclaration ComputeExplicitStyle(this IStyleCollection styles, IElement element, VolatileRules? volatileRules, out VolatileMatches? volatileMatches, RuleConditions? conditions = null)
        {
            var ctx = element.Owner?.Context ?? throw new InvalidOperationException("The element must be associated with a browsing context.");
            var matches = styles.SortBySpecificity(element, volatileRules, out volatileMatches, conditions);
            var computedStyle = new CssStyleDeclaration(ctx, CountDeclarations(matches));
            var cascade = StyleCascade.Take();
            var authorRules = AddDefaultRules(cascade, styles, matches);
            cascade.AddHints(GetPresentationalHints(element));
            AddRules(cascade, styles, matches, authorRules);
            AddImportantLayerOrder(cascade, styles, matches);
            ReturnMatches(matches);
            AddPartRules(cascade, styles, element);

            if (element is IHtmlElement || element is ISvgElement)
            {
                cascade.AddInline(element.GetStyleIfDeclared());
            }

            cascade.Apply(computedStyle, ctx);
            cascade.Return();

            if (conditions is not { IsStarting: true })
            {
                ApplyAnimatedValues(computedStyle, element, ctx);
            }

            computedStyle.TrimExcess();
            return computedStyle;
        }

        /// <summary>
        /// Gives the declarations the animated values of the element, which win over all but the
        /// important ones (the animation origin, CSS Cascade 5, 6.2).
        /// </summary>
        private static void ApplyAnimatedValues(CssStyleDeclaration style, IElement element, IBrowsingContext context)
        {
            var values = context.GetAnimatedValueProvider()?.GetAnimatedValues(element, style);

            if (values is null || values.Count == 0)
            {
                return;
            }

            var animated = new CssStyleDeclaration(context);

            foreach (var value in values)
            {
                animated.SetProperty(value.Key, value.Value);
            }

            // an important declaration stays, and there is no cascade to roll back for the values
            var applied = animated.Where(m => m.RawValue is not CssRevertValue).ToArray();
            style.SetDeclarations(applied);
            style.FlowRollback = style.FlowRollback?.Then(m => m.SetDeclarations(applied));
        }

        /// <summary>
        /// Computes the declarations for the given element using a pre-computed
        /// parent style for inheritance, avoiding the O(depth) ancestor walk of
        /// <see cref="ComputeDeclarations"/>, e.g., with the computed style of a
        /// node of a render tree. For a pseudo-element (see
        /// <see cref="AngleSharp.Dom.ElementExtensions.Pseudo"/>) the parent is the element
        /// it belongs to.
        /// </summary>
        /// <param name="styles">The styles to use.</param>
        /// <param name="element">The element that is questioned.</param>
        /// <param name="parentComputedStyle">The parent's already-computed style.</param>
        /// <returns>The style declaration containing all the declarations.</returns>
        public static ICssStyleDeclaration ComputeDeclarationsWithParent(this IStyleCollection styles, IElement element, ICssStyleDeclaration parentComputedStyle)
        {
            var parent = default(ContainerScope);
            return styles.ComputeDeclarationsWithParent(element, parentComputedStyle, ref parent);
        }

        /// <summary>
        /// Computes the declarations like ComputeDeclarationsWithParent, also with the parent as a
        /// container if it is known, which becomes the element for its children.
        /// </summary>
        internal static ICssStyleDeclaration ComputeDeclarationsWithParent(this IStyleCollection styles, IElement element, ICssStyleDeclaration parentComputedStyle, ref ContainerScope? scope)
        {
            var collection = styles as StyleCollection;
            var parentScope = scope;
            var getParent = parentScope is not null ? () => parentScope : default(Func<ContainerScope?>);
            var conditions = collection is { HasConditions: true } ? new RuleConditions(element, collection, getParent) : null;
            var style = ComputeStyle(styles, element, parentComputedStyle, styles.ComputeExplicitStyle(element, null, out _, conditions), getParent);
            scope = collection is not null ? CreateScope(element, style, collection, parentScope) : null;
            return style;
        }

        /// <summary>
        /// Computes the declarations for the given element including the rules in @starting-style,
        /// i.e., the values its transitions start from when it is shown for the first time (CSS
        /// Transitions 2, 3.3). These rules are not part of any other computed style.
        /// </summary>
        /// <param name="styles">The styles to use.</param>
        /// <param name="element">The element (or pseudo-element) that is questioned.</param>
        /// <param name="parentComputedStyle">The computed style of its parent, if any.</param>
        /// <returns>The style declaration, or null if no rule in @starting-style applies.</returns>
        public static ICssStyleDeclaration? ComputeStartingDeclarations(this IStyleCollection styles, IElement element, ICssStyleDeclaration? parentComputedStyle)
        {
            if (styles is not StyleCollection collection)
            {
                return null;
            }

            var conditions = new RuleConditions(element, collection) { IsStarting = true };
            var style = ComputeStyle(styles, element, parentComputedStyle, conditions);
            return conditions.HasStarting ? style : null;
        }

        /// <summary>
        /// Computes the explicit style of a shadow host: the :host rules of its shadow tree come
        /// after the user agent's rules, but lose against the author rules of the host's own tree,
        /// unless they are important (CSS Cascade 5, 6.1).
        /// </summary>
        /// <param name="styles">The styles of the host's own tree.</param>
        /// <param name="shadowStyles">The styles of the shadow tree, scoped to the host.</param>
        /// <param name="host">The shadow host.</param>
        /// <param name="conditions">The conditions of the @container and @starting-style rules, if any.</param>
        /// <returns>Returns the explicit read-only style declaration.</returns>
        internal static ICssStyleDeclaration ComputeHostStyle(this IStyleCollection styles, StyleCollection shadowStyles, IElement host, RuleConditions? conditions = null)
        {
            var shadowConditions = !shadowStyles.HasConditions ? null : conditions?.For(shadowStyles) ??
                new RuleConditions(host, shadowStyles, () => styles is StyleCollection own ? ComputeParentScope(host, own) : null);
            var shadowMatches = MatchHost(shadowStyles, host, shadowConditions);

            if (conditions is not null && shadowConditions is { HasStarting: true })
            {
                conditions.HasStarting = true;
            }


            if (shadowMatches.Count == 0)
            {
                return styles.ComputeExplicitStyle(host, null, out _, conditions);
            }

            var ctx = host.Owner?.Context ?? throw new InvalidOperationException("The element must be associated with a browsing context.");
            var computedStyle = new CssStyleDeclaration(ctx);
            var matches = styles.SortBySpecificity(host, null, out _, conditions);
            var cascade = StyleCascade.Take();
            var authorRules = AddDefaultRules(cascade, styles, matches);
            cascade.AddHints(GetPresentationalHints(host));
            AddRules(cascade, shadowStyles, shadowMatches, 0);
            AddRules(cascade, styles, matches, authorRules);
            AddImportantLayerOrder(cascade, styles, matches);
            ReturnMatches(matches);
            cascade.AddInline(host.GetStyleIfDeclared());
            // the important declarations of the shadow tree win over the ones of the outer tree
            AddRules(cascade, shadowStyles, shadowMatches, 0, onlyImportant: true);
            AddImportantLayerOrder(cascade, shadowStyles, shadowMatches);
            cascade.Apply(computedStyle, ctx);
            cascade.Return();

            if (conditions is not { IsStarting: true })
            {
                ApplyAnimatedValues(computedStyle, host, ctx);
            }

            return computedStyle;
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Adds the rules of the user agent, which are the first ones.
        /// </summary>
        /// <returns>The index of the first rule of the author.</returns>
        private static Int32 AddDefaultRules(StyleCascade cascade, IStyleCollection styles, List<RuleMatch> matches)
        {
            var i = 0;

            for (; i < matches.Count && matches[i].IsDefault; i++)
            {
                cascade.AddRule(matches[i].Rule.Style, styles, true, matches[i].LayerRank);
            }

            return i;
        }

        private static void AddRules(StyleCascade cascade, IStyleCollection styles, List<RuleMatch> matches, Int32 start, Boolean onlyImportant = false)
        {
            for (var i = start; i < matches.Count; i++)
            {
                cascade.AddRule(matches[i].Rule.Style, styles, false, matches[i].LayerRank, onlyImportant);
            }
        }

        /// <summary>
        /// Gets the presentational hints of the element (e.g. the width attribute of an img),
        /// which come after the user agent rules and before all other author rules (CSS Cascade 5, 6.1).
        /// </summary>
        private static CssStyleDeclaration? GetPresentationalHints(IElement element)
        {
            var hints = PresentationalHints.GetDeclarations(element);

            if (hints is null)
            {
                return null;
            }

            var declarations = new CssStyleDeclaration(element.Owner?.Context);
            declarations.Update(hints);
            return declarations;
        }

        /// <summary>
        /// For important declarations the order of the cascade layers is reversed:
        /// an earlier layer wins against a later one and against unlayered rules
        /// (CSS Cascade 5, 6.4). The matches are sorted for normal declarations, so
        /// the important ones of the author are added once more in that order.
        /// </summary>
        private static void AddImportantLayerOrder(StyleCascade cascade, IStyleCollection styles, List<RuleMatch> matches)
        {
            List<RuleMatch>? important = null;
            var layered = false;

            foreach (var match in matches)
            {
                if (!match.IsDefault && HasImportant(match.Rule.Style))
                {
                    important ??= new List<RuleMatch>();
                    layered = layered || (important.Count > 0 && important[0].LayerRank != match.LayerRank);
                    important.Add(match);
                }
            }

            if (layered)
            {
                important!.Sort((x, y) => x.LayerRank != y.LayerRank ? y.LayerRank.CompareTo(x.LayerRank) : RuleMatchComparer.Instance.Compare(x, y));

                AddRules(cascade, styles, important, 0, onlyImportant: true);
            }
        }

        private static Boolean HasImportant(ICssStyleDeclaration style) => style is CssStyleDeclaration declaration ?
            declaration.HasImportantDeclarations() :
            style.Any(m => m.IsImportant);

        private static List<RuleMatch> MatchHost(StyleCollection shadowStyles, IElement host, RuleConditions? conditions)
        {
            var rules = shadowStyles.GetRules();
            var matches = new List<RuleMatch>();

            for (var i = shadowStyles.GetDefaultRuleCount(); i < rules.Count; i++)
            {
                if (rules[i] is CssStyleRule rule && rule.TryMatchHost(host, out var specificity) && Applies(shadowStyles.GetCondition(i), conditions))
                {
                    var rank = shadowStyles.GetLayerRank(i);
                    matches.Add(new RuleMatch(rule, false, rank, specificity, matches.Count));
                    AddHostDeclarations(rule.Rules, shadowStyles, rank, specificity, matches, conditions);
                }
            }

            FindStarting(matches, conditions);
            matches.Sort(RuleMatchComparer.Instance);
            return matches;
        }

        /// <summary>
        /// Adds the declarations nested in a matching :host rule: the ones after a nested rule,
        /// and the ones in group rules.
        /// </summary>
        private static void AddHostDeclarations(ICssRuleList rules, StyleCollection styles, Int32 layerRank, Priority specificity, List<RuleMatch> matches, RuleConditions? conditions)
        {
            foreach (var rule in rules)
            {
                if (rule is CssStyleRule { Selector: NestedDeclarationsSelector } declarations)
                {
                    matches.Add(new RuleMatch(declarations, false, layerRank, specificity, matches.Count));
                }
                else if (rule is not ICssStyleRule && rule is not ICssScopeRule && GetNestedRules(rule, styles, layerRank, conditions, out var nestedRank) is { } nested)
                {
                    AddHostDeclarations(nested, styles, nestedRank, specificity, matches, conditions);
                }
            }
        }

        private static Boolean Applies(RuleCondition? condition, RuleConditions? conditions) =>
            condition is null || (conditions is not null && condition.Applies(conditions));

        /// <summary>
        /// Remembers if one of the matching rules is in @starting-style.
        /// </summary>
        private static void FindStarting(List<RuleMatch> matches, RuleConditions? conditions)
        {
            if (conditions is not { IsStarting: true })
            {
                return;
            }

            foreach (var match in matches)
            {
                for (var rule = match.Rule.Parent; rule is not null && !conditions.HasStarting; rule = rule.Parent)
                {
                    conditions.HasStarting = rule is ICssStartingStyleRule;
                }
            }
        }

        private static List<RuleMatch> SortBySpecificity(this IStyleCollection styles, IElement element) =>
            SortBySpecificity(styles, element, null, out _);

        /// <summary>
        /// Gets if the volatile rules match the element as they did when its explicit style was
        /// computed, i.e., the style is still the same.
        /// </summary>
        internal static Boolean HasSameVolatileMatches(this StyleCollection styles, IElement element, VolatileRules volatileRules, VolatileMatches volatileMatches, RuleConditions? conditions)
        {
            var scope = styles.Scope ?? element.Owner?.DocumentElement;
            var matches = TakeMatches();

            foreach (var i in volatileMatches.GetCandidates(volatileRules, element is IPseudoElement))
            {
                MatchCandidate(styles, i, element, scope, matches, ref conditions);
            }

            var isSame = volatileMatches.IsSame(matches);
            ReturnMatches(matches);
            return isSame;
        }

        private static List<RuleMatch> SortBySpecificity(this IStyleCollection styles, IElement element, VolatileRules? volatileRules, out VolatileMatches? volatileMatches, RuleConditions? conditions = null)
        {
            volatileMatches = null;
            // Resolving the scope once is equivalent to letting every TryMatch call
            // fall back to it, but avoids re-reading DocumentElement per rule.
            var scope = (styles as StyleCollection)?.Scope ?? element.Owner?.DocumentElement;
            List<RuleMatch> matches;

            if (styles is StyleCollection collection)
            {
                var candidates = collection.GetIndex().GetCandidates(element).GetEnumerator();
                var recorder = default(VolatileMatches.Recorder);

                // not sized for the candidates: the unkeyed rules (e.g., [data-theme] or :root)
                // are candidates for every element, but only a few of them match; the list
                // is reused from element to element instead
                matches = TakeMatches();

                // the candidates keep the order of the rules, as required by the cascade
                while (candidates.MoveNext())
                {
                    var i = candidates.Current;
                    var start = matches.Count;
                    MatchCandidate(collection, i, element, scope, matches, ref conditions);

                    if (volatileRules is not null && volatileRules[i])
                    {
                        recorder.Add(i, candidates.IsGrouped, matches, start);
                    }
                }

                volatileMatches = recorder.Create();
            }
            else
            {
                matches = new List<RuleMatch>();

                foreach (var rule in styles)
                {
                    MapPriority(rule, element, scope, styles, false, 0, matches, null);
                }
            }

            FindStarting(matches, conditions);
            // OrderBy is a stable sort; the index tie-break reproduces that for
            // rules that share the same specificity.
            matches.Sort(RuleMatchComparer.Instance);
            return matches;
        }

        /// <summary>
        /// Adds the matches of the rule at the given index of the collection.
        /// </summary>
        private static void MatchCandidate(StyleCollection collection, Int32 index, IElement element, IElement? scope, List<RuleMatch> matches, ref RuleConditions? conditions)
        {
            var rule = collection.GetRules()[index];

            if (conditions is null && collection.HasConditions)
            {
                conditions = new RuleConditions(element, collection);
            }

            // most rules do not match, which is known without looking for a container
            if (collection.GetCondition(index) is { } condition &&
                ((rule.Rules.Length == 0 && !rule.TryMatch(element, scope, out _)) || !Applies(condition, conditions)))
            {
                return;
            }

            MapPriority(rule, element, scope, collection, index < collection.GetDefaultRuleCount(), collection.GetLayerRank(index), matches, conditions);
        }

        /// <summary>
        /// Takes the list for the rules matching an element, which is reused from element to
        /// element on a thread instead of growing a new one each time. Computing the style of
        /// another element meanwhile (e.g. of a container) gets a new one.
        /// </summary>
        private static List<RuleMatch> TakeMatches()
        {
            var matches = _matches ?? new List<RuleMatch>();
            _matches = null;
            return matches;
        }

        /// <summary>
        /// Gives back the list from TakeMatches once the element's style is computed.
        /// </summary>
        private static void ReturnMatches(List<RuleMatch> matches)
        {
            matches.Clear();
            _matches = matches;
        }

        [ThreadStatic]
        private static List<RuleMatch>? _matches;

        /// <summary>
        /// Counts the declarations of the matching rules: the cascade keeps at most
        /// these, so the explicit style does not grow while they are applied.
        /// </summary>
        private static Int32 CountDeclarations(List<RuleMatch> matches)
        {
            var count = 0;

            foreach (var match in matches)
            {
                count += match.Rule.Style.Length;
            }

            return count;
        }

        /// <summary>
        /// An element of a shadow tree with a part attribute is also styled by the ::part() rules
        /// of the tree its host is in, which win over the ones of its own tree (CSS Shadow Parts 1).
        /// </summary>
        private static void AddPartRules(StyleCascade cascade, IStyleCollection styles, IElement element)
        {
            if (styles is not StyleCollection { Scope: { } host } collection || element is IPseudoElement ||
                element.GetAttribute("part") is not { Length: > 0 } part || element.GetRoot() is not IShadowRoot root ||
                root.Host != host || collection.Outer is not { } outer)
            {
                return;
            }

            var names = part.Split(new[] { ' ', '\t', '\n', '\r', '\f' }, StringSplitOptions.RemoveEmptyEntries);

            if (names.Length == 0)
            {
                return;
            }

            var partElement = new PseudoElement(host, "part(" + String.Join(" ", names) + ")");
            var matches = outer.SortBySpecificity(partElement);

            foreach (var match in matches)
            {
                if (!match.IsDefault)
                {
                    cascade.AddRule(match.Rule.Style, outer, false, match.LayerRank);
                }
            }

            ReturnMatches(matches);
        }

        private static void MapPriority(ICssStyleRule rule, IElement element, IElement? scope, IStyleCollection styles, Boolean isDefault, Int32 layerRank, List<RuleMatch> matches, RuleConditions? conditions)
        {
            if (rule.TryMatch(element, scope, out var specificity))
            {
                matches.Add(new RuleMatch(rule, isDefault, layerRank, specificity, matches.Count));
            }

            if (rule.Rules.Length > 0)
            {
                // the nested rules ask for the same matches of the rules they are nested in
                using (NestedMatches.Begin())
                {
                    MapNestedPriorities(rule.Rules, element, scope, styles, isDefault, layerRank, matches, conditions);
                }
            }
        }

        private static void MapNestedPriorities(ICssRuleList subRules, IElement element, IElement? scope, IStyleCollection styles, Boolean isDefault, Int32 layerRank, List<RuleMatch> matches, RuleConditions? conditions)
        {
            for (var i = 0; i < subRules.Length; i++)
            {
                if (subRules[i] is ICssStyleRule style)
                {
                    MapPriority(style, element, scope, styles, isDefault, layerRank, matches, conditions);
                }
                else if (GetNestedRules(subRules[i], styles, layerRank, conditions, out var nestedRank) is { } nested)
                {
                    MapNestedPriorities(nested, element, scope, styles, isDefault, nestedRank, matches, conditions);
                }
            }
        }

        /// <summary>
        /// Gets the rules of a group rule nested in a style rule, e.g. .a { @media (...) { ... } },
        /// if they apply.
        /// </summary>
        private static ICssRuleList? GetNestedRules(ICssRule rule, IStyleCollection styles, Int32 layerRank, RuleConditions? conditions, out Int32 nestedRank)
        {
            var device = styles.Device;
            nestedRank = layerRank;

            switch (rule)
            {
                case ICssMediaRule media when device is null || media.IsValid(device):
                    return media.Rules;
                case ICssSupportsRule supports when device is null || supports.IsValid(device):
                    return supports.Rules;
                case ICssScopeRule scope:
                    return scope.Rules;
                case ICssLayerRule { IsStatement: false } layer:
                    nestedRank = (styles as StyleCollection)?.GetNestedLayerRank(layer) ?? layerRank;
                    return layer.Rules;
                case ICssContainerRule or ICssStartingStyleRule when conditions is not null && conditions.Applies((ICssGroupingRule)rule):
                    return ((ICssGroupingRule)rule).Rules;
                default:
                    return null;
            }
        }

        internal readonly struct RuleMatch
        {
            public RuleMatch(ICssStyleRule rule, Boolean isDefault, Int32 layerRank, Priority priority, Int32 index)
            {
                Rule = rule;
                IsDefault = isDefault;
                LayerRank = layerRank;
                Priority = priority;
                Index = index;
            }

            public ICssStyleRule Rule { get; }

            public Boolean IsDefault { get; }

            public Int32 LayerRank { get; }

            public Priority Priority { get; }

            public Int32 Index { get; }
        }

        private sealed class RuleMatchComparer : IComparer<RuleMatch>
        {
            public static readonly RuleMatchComparer Instance = new RuleMatchComparer();

            public Int32 Compare(RuleMatch x, RuleMatch y)
            {
                // Rules of the default (user agent) stylesheets always precede author
                // rules, i.e., an author rule wins independent of its specificity.
                if (x.IsDefault != y.IsDefault)
                {
                    return x.IsDefault ? -1 : 1;
                }

                // Cascade layers precede specificity: a later layer wins (CSS Cascade 5, 6.4).
                if (x.LayerRank != y.LayerRank)
                {
                    return x.LayerRank.CompareTo(y.LayerRank);
                }

                var result = Comparer<Priority>.Default.Compare(x.Priority, y.Priority);
                return result != 0 ? result : x.Index.CompareTo(y.Index);
            }
        }

        #endregion
    }
}
