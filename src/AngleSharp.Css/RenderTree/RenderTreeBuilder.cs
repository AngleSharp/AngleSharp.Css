namespace AngleSharp.Css.RenderTree
{
    using AngleSharp.Css;
    using AngleSharp.Css.Declarations;
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Values;
    using AngleSharp.Dom;
    using AngleSharp.Html.Dom;
    using AngleSharp.Text;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Threading.Tasks;

    sealed class RenderTreeBuilder
    {
        // below, computing the styles on several threads costs more than it saves
        private const Int32 MinElementsComputedInParallel = 200;

        /// <summary>
        /// The name of the AppContext switch turning off computing styles on several threads.
        /// </summary>
        internal const String DisableParallelismSwitch = "AngleSharp.Css.DisableParallelism";

        private static readonly ConditionalWeakTable<IWindow, RenderTreeBuilder> _windowRenderTrees = new();

        private readonly IBrowsingContext _context;
        private readonly IWindow _window;
        private readonly List<ICssStyleSheet> _defaultSheets;
        private readonly Dictionary<IElement, ICssStyleDeclaration> _cascadedStyles = new();
        private readonly Dictionary<IElement, ElementRenderNode> _renderedNodes = new();
        // the styles of the last complete render, which unchanged elements keep
        private readonly RenderStyleCache _styleCache;
        // the explicit styles computed up front for RenderDocument (see ComputeExplicitStyles)
        private Dictionary<IElement, ExplicitStyle>? _explicitStyles;
        private StyleCollection? _explicitStylesCollection;

        private RenderTreeBuilder(IWindow window)
        {
            var ctx = window.Document.Context;
            var defaultStyleSheetProvider = ctx.GetServices<ICssDefaultStyleSheetProvider>();
            _context = ctx;
            _defaultSheets = defaultStyleSheetProvider.Select(m => m.Default).ToList();
            _window = window;
            _styleCache = new RenderStyleCache(window.Document);
        }

        /// <summary>
        /// Gets how many explicit styles the last complete rendering computed, i.e., for how
        /// many elements it matched the rules, instead of keeping them.
        /// </summary>
        internal Int32 ElementsMatched => _elementsMatched;

        /// <summary>
        /// Gets how many computed styles the last complete rendering computed, instead of
        /// keeping them.
        /// </summary>
        internal Int32 StylesComputed { get; private set; }

        private Int32 _elementsMatched;

        private ConcurrentDictionary<ElementRenderNode, ContainerScope>? _containerScopes;

        internal RenderStyleCache StyleCache => _styleCache;

        public IRenderDevice DefaultDevice => _context.GetService<IRenderDevice>() ?? new DefaultRenderDevice();

        public static RenderTreeBuilder GetInstance(IWindow window) => _windowRenderTrees.GetValue(window, (IWindow w) => new RenderTreeBuilder(w));

        public ElementRenderNode RenderDocument(IRenderDevice? device = null) =>
            RenderDocument(CreateStyleCollection(device ?? DefaultDevice), true);

        /// <summary>
        /// Renders the document with the given styles, which are gathered anew if they are not a
        /// collection of this window's.
        /// </summary>
        public ElementRenderNode RenderDocument(IStyleCollection styles) =>
            styles is StyleCollection collection ? RenderDocument(collection, false) : RenderDocument(CreateStyleCollection(styles.Device), true);

        /// <summary>
        /// Renders the document, keeping the styles of the elements that did not change since
        /// the last render (see RenderStyleCache).
        /// </summary>
        private ElementRenderNode RenderDocument(StyleCollection styles, Boolean ownsStyles)
        {
            var document = _window.Document;
            var root = document.DocumentElement ?? throw new InvalidOperationException("The document does not have a root element.");
            // the collection kept serves as well if it has the same rules, and is indexed already
            var cachedCollection = _styleCache.Prepare(styles, ownsStyles);
            var cache = cachedCollection is not null ? _styleCache : null;
            var collection = cachedCollection ?? styles;

            _cascadedStyles.Clear();
            _renderedNodes.Clear();
            _containerScopes = new ConcurrentDictionary<ElementRenderNode, ContainerScope>();
            _elementsMatched = 0;
            StylesComputed = 0;
            // the DOM does not change while the tree is built
            var index = collection.GetIndex();
            var contentRules = collection.GetContentRules();
            index.RememberAncestors(true);
            contentRules.RememberAncestors(true);

            try
            {
                _explicitStyles = ComputeExplicitStyles(this, root, collection, cache);
                _explicitStylesCollection = collection;
                return RenderElement(root, collection, null, null, null, parentChange: StyleChange.Root, cache: cache);
            }
            finally
            {
                index.RememberAncestors(false);
                contentRules.RememberAncestors(false);
                _explicitStyles = null;
                _explicitStylesCollection = null;
                _containerScopes = null;
            }
        }

        /// <summary>
        /// Matching the selectors and running the cascade of an element is independent of all other
        /// elements, and makes up most of the time to build the render tree of a page, so it is done
        /// for all elements of the document on all cores first. Only the inheritance needs the
        /// parent's computed style, and is done while the tree is built. The DOM is just read.
        /// </summary>
        private static Dictionary<IElement, ExplicitStyle>? ComputeExplicitStyles(RenderTreeBuilder builder, IElement root, StyleCollection collection, RenderStyleCache? cache)
        {
            var elements = new List<IElement>();

            // shadow hosts (and the shadow trees) are styled by more than the document's rules,
            // and the elements that did not change keep their explicit styles
            foreach (var element in root.DescendantsAndSelf<IElement>())
            {
                if (element.ShadowRoot is null && (cache is null || !CanKeepExplicitStyle(cache, element)))
                {
                    elements.Add(element);
                }
            }

            if (elements.Count < MinElementsComputedInParallel || Environment.ProcessorCount < 2 ||
                (AppContext.TryGetSwitch(DisableParallelismSwitch, out var isDisabled) && isDisabled))
            {
                return null;
            }

            // built once, before the threads read them
            collection.GetIndex();
            collection.GetDefaultRuleCount();
            var volatileRules = cache?.VolatileRules;

            var styles = new ICssStyleDeclaration?[elements.Count];
            var volatiles = new VolatileMatches?[elements.Count];
            var matched = 0;
            var hasConditions = collection.HasConditions;

            Parallel.For(0, elements.Count, i =>
            {
                try
                {
                    // what depends on a container has to wait for the computed styles of the ancestors
                    var conditions = hasConditions ? new RuleConditions(elements[i], collection) { IsDeferring = true } : null;

                    if (cache is not null && !cache.IsDirty(elements[i]) && cache.Get(elements[i]) is { VolatileMatches: { } former } entry)
                    {
                        var isSame = collection.HasSameVolatileMatches(elements[i], volatileRules!, former, conditions);

                        if (conditions is { WasDeferred: true })
                        {
                            return;
                        }
                        else if (isSame)
                        {
                            styles[i] = entry.Explicit;
                            volatiles[i] = former;
                            return;
                        }
                    }

                    var style = collection.ComputeExplicitStyle(elements[i], volatileRules, out volatiles[i], conditions);

                    if (conditions is not { WasDeferred: true })
                    {
                        styles[i] = style;
                        Interlocked.Increment(ref matched);
                    }
                }
                catch
                {
                    // computed (and thrown) once more in order, as without computing it up front
                }
            });

            builder._elementsMatched += matched;
            var result = new Dictionary<IElement, ExplicitStyle>(elements.Count);

            for (var i = 0; i < elements.Count; i++)
            {
                if (styles[i] is { } style)
                {
                    result[elements[i]] = new ExplicitStyle(style, volatiles[i]);
                }
            }

            return result;
        }

        /// <summary>
        /// Gets if the element is matched by the same rules as when its styles were kept, no
        /// matter which state it is in.
        /// </summary>
        private static Boolean CanKeepExplicitStyle(RenderStyleCache cache, IElement element) =>
            cache.Get(element) is { VolatileMatches: null } && !cache.IsDirty(element);

        private readonly struct ExplicitStyle
        {
            public ExplicitStyle(ICssStyleDeclaration style, VolatileMatches? volatileMatches)
            {
                Style = style;
                VolatileMatches = volatileMatches;
            }

            public ICssStyleDeclaration Style { get; }

            public VolatileMatches? VolatileMatches { get; }
        }

        public ICssStyleDeclaration GetElementStyle(IElement element, IRenderDevice? device = null)
        {
            if (_renderedNodes.TryGetValue(element, out var node))
            {
                return node.SpecifiedStyle;
            }

            if (_cascadedStyles.TryGetValue(element, out var cascadedStyle))
            {
                return cascadedStyle;
            }

            var collection = CreateStyleCollection(device ?? DefaultDevice);
            cascadedStyle = collection.GetDeclarations(element);
            _cascadedStyles[element] = cascadedStyle;
            return cascadedStyle;
        }

        public ElementRenderNode RenderElement(IElement element, IRenderDevice device)
        {
            var collection = CreateStyleCollection(device);
            var parent = element.ParentElement;
            var parentSpecifiedStyle = parent is not null ? (CssStyleDeclaration)collection.GetDeclarations(parent) : null;
            var parentComputedStyle = parent is not null ? collection.ComputeDeclarations(parent) : null;

            _cascadedStyles.Clear();
            _renderedNodes.Clear();

            return RenderElement(element, collection, null, parentSpecifiedStyle, parentComputedStyle);
        }

        public ElementRenderNode RenderElement(IElement element, ElementRenderNode parent, IRenderDevice device)
        {
            var fresh = CreateStyleCollection(device);
            var cachedCollection = _styleCache.Prepare(fresh, true);
            var cache = cachedCollection is not null ? _styleCache : null;
            var collection = cachedCollection ?? fresh;
            // the specified style of the parent as it is now, also if modified since
            var parentSpecifiedStyle = parent.SpecifiedStyle is CssStyleDeclaration style ? style.Freeze() : Copy(parent.SpecifiedStyle);
            _elementsMatched = 0;
            StylesComputed = 0;
            // the styles kept for the subtree were computed with the parent's style kept
            var parentChange = default(StyleChange?);

            if (cache?.Get(parent.Ref) is { } entry && parent.Ref is not IPseudoElement)
            {
                var diff = RenderStyleCache.Compare(entry.Computed, parent.ComputedStyle);
                parentChange = new StyleChange(diff, entry.Generation, ReferenceEquals(diff, StyleDiff.Same) ? entry.Generation : new Object());
            }

            return RenderElement(element, collection, parent, parentSpecifiedStyle, parent.ComputedStyle, parentChange: parentChange, cache: cache);
        }

        /// <summary>
        /// Renders the element below the given node of its parent into a partial render tree (see
        /// RenderPartial below) with the given styles, which are gathered anew if they are not a
        /// collection of this window's.
        /// </summary>
        public ElementRenderNode RenderPartial(IElement element, ElementRenderNode parent, IStyleCollection styles)
        {
            var collection = styles as StyleCollection ?? CreateStyleCollection(styles.Device);
            // the specified style of the parent as it is now, also if modified since
            var parentSpecifiedStyle = parent.SpecifiedStyle is CssStyleDeclaration style ? style.Freeze() : Copy(parent.SpecifiedStyle);
            return RenderElement(element, collection, parent, parentSpecifiedStyle, parent.ComputedStyle, partial: true);
        }

        /// <summary>
        /// Renders the element into a partial render tree: the children of a node are only
        /// built when they are read, so e.g. the content of a hidden element is never styled.
        /// The parts are built from the DOM and style sheets of the moment they are read, and
        /// the tree is not remembered (as GetElementStyle does for complete ones).
        /// </summary>
        public ElementRenderNode RenderPartial(IElement element, IRenderDevice device)
        {
            var collection = CreateStyleCollection(device);
            var parent = element.ParentElement;
            var parentComputedStyle = parent is not null ? collection.ComputeDeclarations(parent) : null;
            var getInheritedStyle = parent is not null ? () => collection.GetDeclarations(parent) : default(Func<ICssStyleDeclaration?>);
            return RenderElement(element, collection, null, null, parentComputedStyle, getInheritedStyle: getInheritedStyle, partial: true);
        }

        /// <summary>
        /// Renders the document into a partial render tree (see above) with the given styles,
        /// which are gathered anew if they are not a collection of this window's. The given
        /// action gets the children of each node once they are built, before they are read.
        /// </summary>
        public ElementRenderNode RenderPartial(IStyleCollection styles, Action<ElementRenderNode, IList<IRenderNode>>? childrenBuilt)
        {
            var root = _window.Document.DocumentElement ?? throw new InvalidOperationException("The document does not have a root element.");
            var collection = styles as StyleCollection ?? CreateStyleCollection(styles.Device);
            return RenderElement(root, collection, null, null, null, partial: true, childrenBuilt: childrenBuilt);
        }

        private CssStyleDeclaration Copy(ICssStyleDeclaration style)
        {
            var copy = new CssStyleDeclaration(_context);
            copy.SetDeclarations(style);
            return copy;
        }

        private StyleCollection CreateStyleCollection(IRenderDevice device)
        {
            var document = _window.Document;
            var currentSheets = document.GetEffectiveStyleSheets();
            return new StyleCollection(_defaultSheets, currentSheets.ToList(), device, document: document);
        }

        private ElementRenderNode RenderElement(
            IElement element,
            StyleCollection collection,
            ElementRenderNode? parent,
            CssStyleDeclaration? inheritedStyle,
            ICssStyleDeclaration? parentComputedStyle,
            ICssStyleDeclaration? explicitStyle = null,
            StyleCollection? slottedCollection = null,
            Func<ICssStyleDeclaration?>? getInheritedStyle = null,
            Boolean partial = false,
            Action<ElementRenderNode, IList<IRenderNode>>? childrenBuilt = null,
            StyleChange? parentChange = null,
            RenderStyleCache? cache = null,
            RenderStyleCache.PseudoEntry? pseudoEntry = null)
        {
            var shadowCollection = CreateShadowCollection(element, collection);
            // the styles kept are the ones of the elements of the document's tree only
            var cacheable = cache is not null && explicitStyle is null && shadowCollection is null && slottedCollection is null &&
                !partial && element is not IPseudoElement && ReferenceEquals(collection, cache.Collection);
            var entry = cacheable ? cache!.Get(element) : pseudoEntry?.Styles;
            var volatileMatches = default(VolatileMatches);

            if (explicitStyle is null && entry is not null && entry.VolatileMatches is null && !cache!.IsDirty(element))
            {
                explicitStyle = entry.Explicit;
            }
            else if (explicitStyle is null && shadowCollection is null && _explicitStyles is not null &&
                ReferenceEquals(collection, _explicitStylesCollection) && _explicitStyles.TryGetValue(element, out var precomputed))
            {
                explicitStyle = precomputed.Style;
                volatileMatches = precomputed.VolatileMatches;
            }
            else if (explicitStyle is null && entry is { VolatileMatches: { } former } && !cache!.IsDirty(element) &&
                collection.HasSameVolatileMatches(element, cache.VolatileRules!, former, CreateConditions(element, collection, parent)))
            {
                explicitStyle = entry.Explicit;
            }

            if (explicitStyle is null)
            {
                _elementsMatched++;
                var conditions = CreateConditions(element, collection, parent);
                explicitStyle = shadowCollection is not null
                    ? collection.ComputeHostStyle(shadowCollection, element, conditions)
                    : collection.ComputeExplicitStyle(element, cacheable ? cache!.VolatileRules : null, out volatileMatches, conditions);
            }

            var keptExplicit = entry is not null && ReferenceEquals(explicitStyle, entry.Explicit);

            var computedStyle = default(ICssStyleDeclaration);
            var hasReadContainer = false;
            var parentDiff = entry is not null ? parentChange?.Since(entry) : null;
            // how the computed style changed since it was kept, which tells the children
            var diff = StyleDiff.All;

            // the size of a container may change without a change of the parent's style
            if (entry is { HasReadContainer: false } && parentDiff is not null && RenderStyleCache.AreSame(entry.Explicit, explicitStyle))
            {
                switch (RenderStyleCache.GetEffect(parentDiff, explicitStyle))
                {
                    case ParentEffect.None:
                        computedStyle = RenderStyleCache.Reuse(entry);
                        diff = StyleDiff.Same;
                        break;
                    case ParentEffect.Inherited when RenderStyleCache.Relink(entry, parentComputedStyle) is { } relinked:
                        computedStyle = relinked;
                        diff = parentDiff.ForChildren;
                        break;
                }
            }

            if (computedStyle is null)
            {
                StylesComputed++;
                var computeContext = CreateComputeContext(element, collection, parent, explicitStyle, parentComputedStyle);
                computedStyle = explicitStyle.PrepareComputedDeclarations(parentComputedStyle!, computeContext).Compute(computeContext).Blockify(element);
                diff = entry is not null ? RenderStyleCache.Compare(entry.Computed, computedStyle, parentDiff) : StyleDiff.All;
                hasReadContainer = computeContext.HasReadContainer;
            }

            // a style that is not the same gets a generation of its own
            var generation = ReferenceEquals(diff, StyleDiff.Same) ? entry!.Generation : null;

            if (keptExplicit && generation is not null && !entry!.HasReadContainer)
            {
                entry.ParentGeneration = parentChange?.Current;
            }
            else if (cacheable || pseudoEntry is not null)
            {
                var stored = new RenderStyleCache.Entry(explicitStyle, computedStyle, keptExplicit ? entry!.VolatileMatches : volatileMatches, hasReadContainer, generation, parentChange?.Current);
                generation = stored.Generation;

                if (cacheable)
                {
                    cache!.Store(element, stored);
                }
                else
                {
                    pseudoEntry!.Styles = stored;
                }
            }

            var pending = partial ? new PendingChildren(this, collection, shadowCollection, slottedCollection, getInheritedStyle, childrenBuilt) : null;
            var children = partial ? null : new List<IRenderNode>();
            // inherits the specified style of the parent node, unless another one is given
            var node = new ElementRenderNode(element, parent, children, explicitStyle, inheritedStyle, computedStyle, _context, pending);

            if (children is not null)
            {
                _renderedNodes[element] = node;
                AddChildren(node, children, collection, shadowCollection, slottedCollection, false, cacheable ? cache : null, cacheable ? new StyleChange(diff, entry?.Generation, generation!) : null);
            }

            return node;
        }

        /// <summary>
        /// Gets the conditions of the @container rules for an element below the given node, whose
        /// computed style (and the ones of the nodes above) they are evaluated against.
        /// </summary>
        private RuleConditions? CreateConditions(IElement element, StyleCollection collection, ElementRenderNode? parent) =>
            collection.HasConditions ? new RuleConditions(element, collection, parent is not null ? () => GetScope(parent, collection) : null) : null;

        /// <summary>
        /// Creates the context to compute the style of an element below the given node in.
        /// </summary>
        private CssComputeContext CreateComputeContext(IElement element, StyleCollection collection, ElementRenderNode? parent, ICssStyleDeclaration explicitStyle, ICssStyleDeclaration? parentStyle) =>
            new(collection.Device, _context, explicitStyle, parentStyle, collection.GetRegistrations(), () => parent is not null ?
                GetScope(parent, collection) :
                StyleCollectionExtensions.ComputeParentScope(element, collection));

        private ContainerScope GetScope(ElementRenderNode node, StyleCollection collection)
        {
            // shared while a complete tree is built
            var scopes = _containerScopes;

            if (scopes is null || !scopes.TryGetValue(node, out var scope))
            {
                scope = new ContainerScope(node.Ref, node.ComputedStyle, collection, () => node.Parent is { } parent ?
                    GetScope(parent, collection) :
                    StyleCollectionExtensions.ComputeParentScope(node.Ref, collection));

                if (scopes is not null)
                {
                    scopes[node] = scope;
                }
            }

            return scope;
        }

        private void AddChildren(ElementRenderNode node, List<IRenderNode> children, StyleCollection collection, StyleCollection? shadowCollection, StyleCollection? slottedCollection, Boolean partial, RenderStyleCache? cache = null, StyleChange? change = null)
        {
            var element = node.Ref;
            var beforeNode = element is IPseudoElement ? null : RenderPseudoElement(element, "before", collection, node, node.ComputedStyle, partial, cache: cache, change: change);

            if (beforeNode is not null)
            {
                children.Add(beforeNode);
            }

            AddContent(node, children, collection, shadowCollection, slottedCollection, partial, cache: cache, change: change);

            var afterNode = element is IPseudoElement ? null : RenderPseudoElement(element, "after", collection, node, node.ComputedStyle, partial, cache: cache, change: change);

            if (afterNode is not null)
            {
                children.Add(afterNode);
            }
        }

        /// <summary>
        /// Adds the children of the node without its ::before and ::after.
        /// </summary>
        private void AddContent(ElementRenderNode node, List<IRenderNode> children, StyleCollection collection, StyleCollection? shadowCollection, StyleCollection? slottedCollection, Boolean partial, Action<ElementRenderNode, IList<IRenderNode>>? childrenBuilt = null, RenderStyleCache? cache = null, StyleChange? change = null)
        {
            var element = node.Ref;
            var computedStyle = node.ComputedStyle;

            if (element is IPseudoElement)
            {
                // A ::before/::after pseudo-element has no DOM children of its own - IElement.ChildNodes
                // on the wrapper aliases its host's real children, which the generic walk below would
                // otherwise duplicate into the render tree under the pseudo. Its only "child" is the
                // text its own computed `content` generates (attr()/literal strings resolved against
                // this same element, since a pseudo-element has no attributes of its own to differ from
                // its host's).
                children.Add(new TextRenderNode(_window.Document.CreateTextNode(ContentDeclaration.Stringify(computedStyle, element)), node));
                return;
            }

            foreach (var child in GetFlatChildren(node, collection, shadowCollection, slottedCollection))
            {
                if (child.Node is IElement childElement)
                {
                    children.Add(RenderElement(childElement, child.Collection, node, null, computedStyle, slottedCollection: child.SlottedCollection, partial: partial, childrenBuilt: childrenBuilt, parentChange: change, cache: cache));
                }
                else if (child.Node is IText childText)
                {
                    children.Add(new TextRenderNode(childText, node));
                }
            }
        }

        /// <summary>
        /// What is needed to build the children of a node of a partial tree later on, and what
        /// only such a node needs.
        /// </summary>
        internal sealed class PendingChildren
        {
            private readonly RenderTreeBuilder _builder;
            private readonly StyleCollection _collection;
            private readonly StyleCollection? _shadowCollection;
            private readonly StyleCollection? _slottedCollection;
            private readonly Action<ElementRenderNode, IList<IRenderNode>>? _childrenBuilt;
            private List<IRenderNode>? _content;
            private List<IRenderNode>? _children;

            public PendingChildren(RenderTreeBuilder builder, StyleCollection collection, StyleCollection? shadowCollection, StyleCollection? slottedCollection, Func<ICssStyleDeclaration?>? getInheritedStyle, Action<ElementRenderNode, IList<IRenderNode>>? childrenBuilt = null)
            {
                _childrenBuilt = childrenBuilt;
                _builder = builder;
                _collection = collection;
                _shadowCollection = shadowCollection;
                _slottedCollection = slottedCollection;
                GetInheritedStyle = getInheritedStyle;
            }

            /// <summary>
            /// Gets the specified style to inherit from for the root of the partial tree, if
            /// it has a parent element.
            /// </summary>
            public Func<ICssStyleDeclaration?>? GetInheritedStyle { get; }

            /// <summary>
            /// Gets the children of the node without its ::before and ::after, which are built
            /// on first read.
            /// </summary>
            public List<IRenderNode> GetContent(ElementRenderNode node)
            {
                var content = Volatile.Read(ref _content);

                if (content is null)
                {
                    content = new List<IRenderNode>();
                    _builder.AddContent(node, content, _collection, _shadowCollection, _slottedCollection, true, _childrenBuilt);
                    // another thread may have been faster: then its children are the ones of the node
                    content = Interlocked.CompareExchange(ref _content, content, null) ?? content;
                }

                return content;
            }

            /// <summary>
            /// Forgets the children without the ::before and ::after.
            /// </summary>
            public void ReleaseContent() => Volatile.Write(ref _content, null);

            /// <summary>
            /// Gets all children of the node, which are built on first read.
            /// </summary>
            public IEnumerable<IRenderNode> GetChildren(ElementRenderNode node)
            {
                var children = Volatile.Read(ref _children);

                if (children is null)
                {
                    var before = BuildPseudoElement(node, "before");
                    var content = GetContent(node);
                    var after = BuildPseudoElement(node, "after");
                    children = new List<IRenderNode>(content.Count + 2);

                    if (before is not null)
                    {
                        children.Add(before);
                    }

                    children.AddRange(content);

                    if (after is not null)
                    {
                        children.Add(after);
                    }

                    _childrenBuilt?.Invoke(node, children);

                    // another thread may have been faster: then its children are the ones of the node
                    children = Interlocked.CompareExchange(ref _children, children, null) ?? children;
                }

                return children;
            }

            /// <summary>
            /// Builds the ::before or ::after of the node, if it has one.
            /// </summary>
            public ElementRenderNode? BuildPseudoElement(ElementRenderNode node, String name) => node.Ref is IPseudoElement ?
                null :
                _builder.RenderPseudoElement(node.Ref, name, _collection, node, node.ComputedStyle, true, _childrenBuilt);
        }

        /// <summary>
        /// The children of the element in the flat tree: a shadow host shows its shadow tree, which
        /// is styled by the shadow root's own style sheets, and a slot in there shows the light
        /// nodes assigned to it (styled as part of the host's tree) or else its own children.
        /// </summary>
        private IEnumerable<FlatChild> GetFlatChildren(
            ElementRenderNode node,
            StyleCollection collection,
            StyleCollection? shadowCollection,
            StyleCollection? slottedCollection)
        {
            var element = node.Ref;

            if (shadowCollection is not null)
            {
                return ExpandSlots(node, element.ShadowRoot!.ChildNodes, shadowCollection, collection);
            }

            if (IsClosedDetails(element))
            {
                return ExpandSlots(node, GetSummary(element), collection, slottedCollection);
            }

            return ExpandSlots(node, element.ChildNodes, collection, slottedCollection);
        }

        /// <summary>
        /// A closed details element only shows its summary: the rest of its content is in a slot
        /// of its shadow tree that is not rendered then (HTML 15.5.15).
        /// </summary>
        private static Boolean IsClosedDetails(IElement element) =>
            element is not IPseudoElement && element.LocalName.Is(TagNames.Details) &&
            element.NamespaceUri.Is(NamespaceNames.HtmlUri) && !element.HasAttribute(AttributeNames.Open);

        private static IEnumerable<INode> GetSummary(IElement details)
        {
            foreach (var child in details.Children)
            {
                if (child.LocalName.Is(TagNames.Summary) && child.NamespaceUri.Is(NamespaceNames.HtmlUri))
                {
                    yield return child;
                    yield break;
                }
            }
        }

        /// <summary>
        /// Creates the styles of the shadow tree of a shadow host, i.e. the ones from the shadow
        /// root's own style sheets, which also style the host via :host.
        /// </summary>
        private StyleCollection? CreateShadowCollection(IElement element, StyleCollection collection)
        {
            if (element is IPseudoElement || element.ShadowRoot is not IShadowRoot shadowRoot)
            {
                return null;
            }

            var shadowSheets = shadowRoot.GetEffectiveStyleSheets().ToList();
            return new StyleCollection(_defaultSheets, shadowSheets, collection.Device, element) { OuterProvider = () => collection };
        }

        private IEnumerable<FlatChild> ExpandSlots(
            ElementRenderNode parent,
            IEnumerable<INode> nodes,
            StyleCollection collection,
            StyleCollection? slottedCollection)
        {
            foreach (var node in nodes)
            {
                if (slottedCollection is not null && node is IHtmlSlotElement slot)
                {
                    // a hidden slot hides what it shows, e.g. :host(:not([open])) slot { display: none }
                    if (collection.ComputeExplicitStyle(slot, null, out _, CreateConditions(slot, collection, parent)).GetPropertyValue(PropertyNames.Display).Is(CssKeywords.None))
                    {
                        continue;
                    }

                    var assigned = slot.GetDistributedNodes().ToList();

                    if (assigned.Count > 0)
                    {
                        foreach (var assignedNode in assigned)
                        {
                            yield return new FlatChild(assignedNode, slottedCollection, null);
                        }
                    }
                    else
                    {
                        foreach (var fallback in ExpandSlots(parent, slot.ChildNodes, collection, slottedCollection))
                        {
                            yield return fallback;
                        }
                    }
                }
                else
                {
                    yield return new FlatChild(node, collection, slottedCollection);
                }
            }
        }

        private readonly struct FlatChild
        {
            public FlatChild(INode node, StyleCollection collection, StyleCollection? slottedCollection)
            {
                Node = node;
                Collection = collection;
                SlottedCollection = slottedCollection;
            }

            public INode Node { get; }
            public StyleCollection Collection { get; }
            public StyleCollection? SlottedCollection { get; }
        }

        private ElementRenderNode? RenderPseudoElement(
            IElement element,
            String name,
            StyleCollection collection,
            ElementRenderNode parent,
            ICssStyleDeclaration parentComputedStyle,
            Boolean partial,
            Action<ElementRenderNode, IList<IRenderNode>>? childrenBuilt = null,
            RenderStyleCache? cache = null,
            StyleChange? change = null)
        {
            // the element is not marked any more, i.e., only has what is kept for the same rules
            var host = cache?.Get(element);
            var isBefore = name.Is("before");
            var kept = isBefore ? host?.Before : host?.After;

            if (ReferenceEquals(kept, RenderStyleCache.PseudoEntry.None))
            {
                return null;
            }

            var pseudo = element.Pseudo(name);

            // Only a rule can declare `content`: without one that may match the pseudo-element
            // (most elements have none) it has no box, and its style is not computed at all.
            if (pseudo is null || !collection.GetContentRules().MayDeclareContent(pseudo))
            {
                Keep(RenderStyleCache.PseudoEntry.None);
                return null;
            }

            if (kept is null || (kept.VolatileMatches is { } former &&
                !collection.HasSameVolatileMatches(pseudo, cache!.VolatileRules!, former, CreateConditions(pseudo, collection, parent))))
            {
                var computed = collection.ComputeExplicitStyle(pseudo, cache?.VolatileRules, out var volatileMatches, CreateConditions(pseudo, collection, parent));
                var fresh = new RenderStyleCache.PseudoEntry(computed, volatileMatches) { Styles = kept?.Styles };
                Keep(fresh);
                kept = fresh;
            }

            var explicitStyle = kept.Explicit!;

            // Without a declaration `content` keeps its initial value `normal` (it is not inherited),
            // so no box is generated and the (expensive) computation of the full style can be skipped.
            if (!explicitStyle.Any(m => PropertyNames.Content.Equals(m.Name, StringComparison.OrdinalIgnoreCase)))
            {
                return null;
            }

            var node = RenderElement(pseudo, collection, parent, null, parentComputedStyle, explicitStyle, partial: partial, childrenBuilt: childrenBuilt, parentChange: change, pseudoEntry: host is not null ? kept : null);

            // Per spec, `content: none` (and the initial/unset `normal`, equivalent for these two
            // pseudo-elements specifically) means no box is generated at all - not merely an empty
            // one - so a content-less ::before/::after is simply left out of the tree entirely.
            return ContentDeclaration.HasContent(node.ComputedStyle) ? node : null;

            void Keep(RenderStyleCache.PseudoEntry value)
            {
                if (host is null)
                {
                    return;
                }
                else if (isBefore)
                {
                    host.Before = value;
                }
                else
                {
                    host.After = value;
                }
            }
        }
    }
}
