namespace AngleSharp.Css.RenderTree
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Dom;
    using AngleSharp.Html.Dom;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Keeps the explicit and the computed style of every element of the last render tree of a
    /// document, such that rendering it again only styles what may have changed meanwhile: the
    /// elements a change of the DOM may restyle (see StyleDependencies) are matched again, and
    /// the computed style of an element is computed again only if its explicit style or what it
    /// inherits from its parent changed. A change of the inline style of an element hence styles
    /// just that element, and its subtree only as far as it inherits the changed values.
    ///
    /// Which elements changed is told by a mutation observer of the document. What changes
    /// without the DOM changing is either followed by the rules (e.g. :hover or :checked, whose
    /// rules are volatile, i.e., matched again every time), or outdates all styles: the rules
    /// and declarations (by the signature of the collection and the versions of its sheets and
    /// of the document, see CssStyleVersion), the device,
    /// and the animated values (with which nothing is kept at all).
    /// </summary>
    sealed class RenderStyleCache
    {
        #region Fields

        /// <summary>
        /// The name of the AppContext switch turning off reusing the styles of former renders.
        /// </summary>
        internal const String DisableSwitch = "AngleSharp.Css.DisableStyleReuse";

        // beyond, styling everything again is cheaper than finding out what changed
        private const Int32 MaxRecords = 10000;

        // The inherited properties that computing the style of a child does not look at, i.e.,
        // whose value the child only passes on unless it declares it (see StyleDiff). All others,
        // e.g., the font size, may change what the child computes to. A property only belongs
        // here if no value refers to it (see CssComputeContext and LogicalProperties).
        private static readonly HashSet<String> PassedOn = new(StringComparer.Ordinal)
        {
            PropertyNames.Color,
            PropertyNames.Cursor,
            PropertyNames.FontFamily,
            PropertyNames.FontStyle,
            PropertyNames.LetterSpacing,
            PropertyNames.TextAlign,
            PropertyNames.TextTransform,
            PropertyNames.Visibility,
            PropertyNames.WordSpacing,
        };

        private readonly IDocument _document;
        private readonly Dictionary<IElement, Entry> _entries = new();
        private readonly HashSet<IElement> _dirty = new();
        private readonly List<IMutationRecord> _records = new();
        private MutationObserver? _observer;
        private Boolean _overflow;
        private StyleCollection? _collection;
        private StyleDependencies? _dependencies;
        private VolatileRules? _volatileRules;
        private Int64 _version;
        private Int64 _documentVersion;
        private Int64 _propertyVersion;
        // if styles were kept while the rules changed, i.e., may hold declarations of rules that
        // are not in use any more, whose sheet does not tell when they are changed themselves
        private Boolean _outlivesRules;
        private DeviceState? _device;
        // the states of the last render that the DOM does not tell
        private IElement? _focused;
        private HashSet<IElement> _shown = new();
        // the popovers and dialogs (or null when they need to be collected again)
        private HashSet<IElement>? _candidates;

        #endregion

        #region ctor

        public RenderStyleCache(IDocument document)
        {
            _document = document;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the collection the styles were computed with.
        /// </summary>
        public StyleCollection? Collection => _collection;

        /// <summary>
        /// Gets the volatile rules of the collection.
        /// </summary>
        public VolatileRules? VolatileRules => _collection is null ? null :
            _volatileRules ??= new VolatileRules(GetDependencies()!.VolatileRules, _collection.GetIndex());

        #endregion

        #region Methods

        /// <summary>
        /// Prepares rendering with the given collection: the styles kept are only used if they
        /// are of the same rules, CSSOM, and device, and the elements that changed since they
        /// were computed are marked.
        /// </summary>
        /// <param name="collection">The collection to render with.</param>
        /// <param name="keepCollection">
        /// True if the collection kept may be rendered with instead, if it has the same rules,
        /// which spares indexing them again.
        /// </param>
        /// <returns>The collection to render with, or null if no styles may be kept.</returns>
        public StyleCollection? Prepare(StyleCollection collection, Boolean keepCollection)
        {
            if (AppContext.TryGetSwitch(DisableSwitch, out var isDisabled) && isDisabled)
            {
                // what is kept (and the changes since) stays for when it is turned on again
                return null;
            }
            else if (_document.Context?.GetAnimatedValueProvider() is not null)
            {
                // animated values change with time
                Reset();
                _collection = null;
                return null;
            }

            Observe();
            var documentVersion = CssStyleVersion.Of(_document);
            var propertyVersion = CssStyleVersion.OfProperties;
            var device = new DeviceState(collection.Device);

            if (_documentVersion != documentVersion || !device.Equals(_device) ||
                (_outlivesRules && _propertyVersion != propertyVersion))
            {
                Reset();
                _propertyVersion = propertyVersion;
                _documentVersion = documentVersion;
                _device = device;
            }

            // usually nothing but the DOM changed, which is known without collecting the rules
            if (!keepCollection || _collection?.IsUpToDate(collection) != true)
            {
                UseCollection(collection, keepCollection);
            }

            ProcessRecords();
            CompareStates();
            return _collection;
        }

        private void UseCollection(StyleCollection collection, Boolean keepCollection)
        {
            // if the rules are the same the sum only moves on as one of them changed
            var version = collection.GetSheetVersions();
            var hasSameRules = _collection is not null && collection.HasSameRules(_collection);

            if (hasSameRules && _version == version)
            {
                if (!keepCollection)
                {
                    // the same rules in the same order, i.e., the dependencies stay
                    _collection = collection;
                }

                return;
            }

            var propertyVersion = CssStyleVersion.OfProperties;

            if (_propertyVersion != propertyVersion || _collection is null ||
                _collection.GetRegistrations().Count > 0 || collection.GetRegistrations().Count > 0)
            {
                Reset();
            }
            else
            {
                // all elements are matched again, but most of them still have the same explicit
                // style, i.e., keep their computed one
                _outlivesRules = true;

                foreach (var element in _entries.Keys)
                {
                    _dirty.Add(element);
                }
            }

            _propertyVersion = propertyVersion;

            if (hasSameRules && !collection.HasNestedRules)
            {
                // e.g., only a declaration changed: the index and the dependencies only depend
                // on the selectors
                collection.TakeIndex(_collection!);
            }
            else
            {
                _dependencies = null;
                _volatileRules = null;
            }

            _version = version;
            _collection = collection;
        }

        /// <summary>
        /// Gets what is kept for the element, if anything.
        /// </summary>
        public Entry? Get(IElement element) => _entries.TryGetValue(element, out var entry) ? entry : null;

        /// <summary>
        /// Gets if the element may be matched by other rules than when its style was kept.
        /// </summary>
        public Boolean IsDirty(IElement element) => _dirty.Count > 0 && _dirty.Contains(element);

        /// <summary>
        /// Keeps the styles of the element.
        /// </summary>
        public void Store(IElement element, Entry entry)
        {
            if (!IsDirty(element))
            {
                // the same rules match the pseudo-elements
                var former = Get(element);
                entry.Before = former?.Before;
                entry.After = former?.After;
            }
            else
            {
                _dirty.Remove(element);
            }

            _entries[element] = entry;
        }

        /// <summary>
        /// Gives the kept computed style, but inheriting from the given one of the parent, which
        /// changed in values the element only passes on (see GetEffect).
        /// </summary>
        /// <returns>The style, or null if it has to be computed.</returns>
        public static ICssStyleDeclaration? Relink(Entry entry, ICssStyleDeclaration? parentStyle) =>
            entry.Computed is CssStyleDeclaration computed && parentStyle is CssStyleDeclaration parent ? computed.InheritingFrom(parent) : null;

        /// <summary>
        /// Gives the kept computed style for a node: a copy, which the node may change.
        /// </summary>
        public static ICssStyleDeclaration Reuse(Entry entry) => Freeze(entry.Computed);

        /// <summary>
        /// Gets how the computed style of an element differs from the one it had, as far as
        /// its children are concerned.
        /// </summary>
        /// <param name="former">The computed style the element had.</param>
        /// <param name="current">The computed style the element has.</param>
        /// <param name="parent">How the style of its parent differs, if known.</param>
        public static StyleDiff Compare(ICssStyleDeclaration former, ICssStyleDeclaration current, StyleDiff? parent = null)
        {
            if (former is not CssStyleDeclaration old || current is not CssStyleDeclaration now ||
                old.RootFontSize != now.RootFontSize || old.RootLineHeight != now.RootLineHeight ||
                old.IsRootVertical != now.IsRootVertical)
            {
                return StyleDiff.All;
            }

            var names = default(HashSet<String>);

            if (!old.InheritsLike(now))
            {
                if (parent is null || parent.IsAll || !old.HasInherited || !now.HasInherited)
                {
                    return StyleDiff.All;
                }

                // what is inherited only differs in what the parent does, unless declared here
                foreach (var name in parent.Names ?? Enumerable.Empty<String>())
                {
                    if (!AreSame(old.GetDeclaration(name), now.GetDeclaration(name)))
                    {
                        (names ??= new HashSet<String>(StringComparer.Ordinal)).Add(name);
                    }
                }
            }

            foreach (var declaration in old.GetLocalDeclarations())
            {
                if (!AreSame(declaration, now.GetDeclaration(declaration.Name)))
                {
                    (names ??= new HashSet<String>(StringComparer.Ordinal)).Add(declaration.Name);
                }
            }

            foreach (var declaration in now.GetLocalDeclarations())
            {
                if (names?.Contains(declaration.Name) != true && !AreSame(old.GetDeclaration(declaration.Name), declaration))
                {
                    (names ??= new HashSet<String>(StringComparer.Ordinal)).Add(declaration.Name);
                }
            }

            if (names is null)
            {
                return StyleDiff.Same;
            }

            var inherited = default(HashSet<String>);

            foreach (var name in names)
            {
                if (PassedOn.Contains(name))
                {
                    (inherited ??= new HashSet<String>(StringComparer.Ordinal)).Add(name);
                }
                else if (name.StartsWith("--", StringComparison.Ordinal) ||
                    (now.Context.GetDeclarationInfo(name).Flags & PropertyFlags.Inherited) == PropertyFlags.Inherited)
                {
                    // children read the inherited values, the custom properties, and the font size
                    // of the parent; they read any other one only to inherit it explicitly (the
                    // render tree blockifies an element without looking at the parent's display)
                    return StyleDiff.All;
                }
            }

            return new StyleDiff(names, inherited);
        }

        /// <summary>
        /// Gets if the two explicit styles declare the same, in the same order (which matters for
        /// a logical property and its physical counterpart).
        /// </summary>
        public static Boolean AreSame(ICssStyleDeclaration former, ICssStyleDeclaration current)
        {
            if (ReferenceEquals(former, current))
            {
                return true;
            }

            if (former is not CssStyleDeclaration old || current is not CssStyleDeclaration now || old.Length != now.Length || !old.InheritsLike(now))
            {
                return false;
            }

            // may declare something else in the writing mode and direction of the parent
            if (old.FlowRollback is not null || now.FlowRollback is not null)
            {
                return false;
            }

            using var currents = now.GetLocalDeclarations().GetEnumerator();

            foreach (var declaration in old.GetLocalDeclarations())
            {
                if (!currents.MoveNext() || !AreSame(declaration, currents.Current))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Gets what a change of the computed style of its parent as given means for the computed
        /// style of an element with the given explicit style.
        /// </summary>
        public static ParentEffect GetEffect(StyleDiff parent, ICssStyleDeclaration explicitStyle)
        {
            if (ReferenceEquals(parent, StyleDiff.Same))
            {
                return ParentEffect.None;
            }

            var declarations = explicitStyle as CssStyleDeclaration;

            if (parent.Names is null || declarations is null || declarations.FlowRollback is not null)
            {
                return ParentEffect.Computed;
            }

            // only a value the element declares (e.g. width: inherit) is taken from the parent
            foreach (var name in parent.Names)
            {
                if (declarations.GetDeclaration(name) is not null)
                {
                    return ParentEffect.Computed;
                }

                var info = declarations.Context.GetDeclarationInfo(name);

                if (info.Shorthands.Any(m => declarations.GetDeclaration(m) is not null) ||
                    info.Longhands.Any(m => declarations.GetDeclaration(m) is not null))
                {
                    return ParentEffect.Computed;
                }
            }

            return parent.Inherited is null ? ParentEffect.None : ParentEffect.Inherited;
        }

        #endregion

        #region Changes

        private StyleDependencies? GetDependencies() =>
            _collection is null ? null : _dependencies ??= StyleDependencies.Create(_collection.GetRules());

        private void Observe()
        {
            if (_observer is null)
            {
                _observer = new MutationObserver((records, _) =>
                {
                    lock (_records)
                    {
                        if (_records.Count + records.Length > MaxRecords)
                        {
                            _overflow = true;
                            _records.Clear();
                        }
                        else if (!_overflow)
                        {
                            _records.AddRange(records);
                        }
                    }
                });
                _observer.Connect(_document, childList: true, subtree: true, attributes: true, characterData: true, attributeOldValue: true);
                // nothing that changed before is known
                Reset();
            }
        }

        /// <summary>
        /// Marks the elements whose focus, popover, or modal changed since the last render.
        /// </summary>
        private void CompareStates()
        {
            var dependencies = GetDependencies()!;
            var focused = _document.ActiveElement;
            var shown = dependencies.PopoverOpen != KeyPositions.None || dependencies.Modal != KeyPositions.None
                ? GetShown()
                : new HashSet<IElement>();
            var marked = true;

            if (_entries.Count > 0 && !ReferenceEquals(focused, _focused))
            {
                marked = MarkFocus(_focused, dependencies) && MarkFocus(focused, dependencies);
            }

            if (marked && _entries.Count > 0 && !shown.SetEquals(_shown))
            {
                foreach (var element in shown.Union(_shown).Where(m => !shown.Contains(m) || !_shown.Contains(m)))
                {
                    if (!Mark(element, dependencies.PopoverOpen) || !Mark(element, dependencies.Modal))
                    {
                        marked = false;
                        break;
                    }
                }
            }

            if (!marked)
            {
                Reset();
            }

            _focused = focused;
            _shown = shown;
        }

        private Boolean MarkFocus(IElement? element, StyleDependencies dependencies)
        {
            if (element is null || !Mark(element, dependencies.Focus))
            {
                return element is null;
            }

            for (var ancestor = element; ancestor is not null; ancestor = ancestor.ParentElement)
            {
                if (!Mark(ancestor, dependencies.FocusWithin))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Gets the popovers and modal dialogs that are shown.
        /// </summary>
        private HashSet<IElement> GetShown()
        {
            var shown = new HashSet<IElement>();

            if (_candidates is null)
            {
                _candidates = new HashSet<IElement>();

                if (_document.DocumentElement is { } root)
                {
                    AddCandidates(root);
                }
            }

            foreach (var element in _candidates)
            {
                if ((element is IHtmlElement html && html.HasAttribute("popover") && html.IsPopoverOpen()) ||
                    (element is IHtmlDialogElement dialog && dialog.Open && dialog.GetIsModal()))
                {
                    shown.Add(element);
                }
            }

            return shown;
        }

        private void AddCandidates(IElement root)
        {
            foreach (var element in root.DescendantsAndSelf<IElement>())
            {
                if (element is IHtmlDialogElement || element.HasAttribute("popover"))
                {
                    _candidates!.Add(element);
                }
            }
        }

        /// <summary>
        /// Follows the popovers and dialogs inserted and removed, and the elements becoming (or
        /// ceasing to be) a popover, such that the removed ones are not held.
        /// </summary>
        private void FollowCandidates(IMutationRecord record)
        {
            if (_candidates is null)
            {
                return;
            }
            else if (record.Type == "attributes" && record.Target is IElement element &&
                "popover".Equals(record.AttributeName, StringComparison.OrdinalIgnoreCase))
            {
                if (element is IHtmlDialogElement || element.HasAttribute("popover"))
                {
                    _candidates.Add(element);
                }
                else
                {
                    _candidates.Remove(element);
                }
            }
            else if (record.Type == "childList")
            {
                // a node moved is removed first, and then added
                foreach (var node in record.Removed ?? Enumerable.Empty<INode>())
                {
                    if (node is IElement root)
                    {
                        foreach (var removed in root.DescendantsAndSelf<IElement>())
                        {
                            _candidates.Remove(removed);
                        }
                    }
                }

                foreach (var node in record.Added ?? Enumerable.Empty<INode>())
                {
                    if (node is IElement root)
                    {
                        AddCandidates(root);
                    }
                }
            }
        }

        /// <summary>
        /// Gets how many popovers and dialogs are followed.
        /// </summary>
        internal Int32 CandidateCount => _candidates?.Count ?? 0;

        private void ProcessRecords()
        {
            IMutationRecord[] records;
            Boolean overflow;

            lock (_records)
            {
                records = _records.ToArray();
                overflow = _overflow;
                _records.Clear();
                _overflow = false;
            }

            if (overflow)
            {
                Reset();
                _candidates = null;
                return;
            }

            foreach (var record in records)
            {
                FollowCandidates(record);
            }

            if (records.Length == 0 || _entries.Count == 0)
            {
                return;
            }

            var dependencies = GetDependencies()!;

            foreach (var record in records)
            {
                if (!Process(record, dependencies))
                {
                    Reset();
                    return;
                }
            }
        }

        /// <returns>False if everything may have changed.</returns>
        private Boolean Process(IMutationRecord record, StyleDependencies dependencies)
        {
            switch (record.Type)
            {
                case "attributes" when record.Target is IElement element:
                    return ProcessAttribute(element, record.AttributeName ?? String.Empty, record.PreviousValue, dependencies);
                case "characterData":
                    // e.g., text becoming empty
                    return record.Target.ParentElement is not { } parent || Mark(parent, dependencies.Children);
                case "childList" when record.Target is IElement target:
                    Forget(record.Removed);
                    Forget(record.Added);

                    if (!Mark(target, dependencies.Children))
                    {
                        return false;
                    }

                    // e.g., :first-child or a + b
                    if (dependencies.Siblings != KeyPositions.None)
                    {
                        foreach (var child in target.Children)
                        {
                            if (!Mark(child, dependencies.Siblings))
                            {
                                return false;
                            }
                        }
                    }

                    return true;
                case "childList":
                    // e.g., the document element was replaced
                    return false;
                default:
                    return true;
            }
        }

        private Boolean ProcessAttribute(IElement element, String name, String? previous, StyleDependencies dependencies)
        {
            // e.g., the presentational hints or a value of attr()
            Mark(element, KeyPositions.Self);

            // the cells of a table take its border and cellpadding (see PresentationalHints)
            if (element.LocalName.Equals(TagNames.Table, StringComparison.OrdinalIgnoreCase))
            {
                Mark(element, KeyPositions.Ancestor);
            }

            if (!Mark(element, dependencies.OfAttribute(name)))
            {
                return false;
            }

            if (name.Equals(AttributeNames.Class, StringComparison.OrdinalIgnoreCase))
            {
                var former = Split(previous);
                var current = Split(element.GetAttribute(AttributeNames.Class));

                foreach (var token in former.Union(current).Where(m => !former.Contains(m) || !current.Contains(m)))
                {
                    if (!Mark(element, dependencies.OfClass(token)))
                    {
                        return false;
                    }
                }
            }
            else if (name.Equals(AttributeNames.Id, StringComparison.OrdinalIgnoreCase))
            {
                return Mark(element, dependencies.OfId(previous)) && Mark(element, dependencies.OfId(element.Id));
            }

            return true;
        }

        private static HashSet<String> Split(String? classes) => classes is null
            ? new HashSet<String>()
            : new HashSet<String>(classes.Split(new[] { ' ', '\t', '\n', '\r', '\f' }, StringSplitOptions.RemoveEmptyEntries), StringComparer.Ordinal);

        /// <summary>
        /// Marks the elements that may be matched by other rules, as an element at the given
        /// positions changed (see KeyPositions), or as given by the rules using a key it got or lost.
        /// </summary>
        /// <returns>False if any element may be.</returns>
        private Boolean Mark(IElement element, StyleDependencies.KeyDependency? dependency) =>
            dependency is null || Mark(element, dependency.Positions, dependency);

        private Boolean Mark(IElement element, KeyPositions positions, StyleDependencies.KeyDependency? dependency = null)
        {
            if (positions == KeyPositions.None)
            {
                return true;
            }
            else if ((positions & KeyPositions.Unknown) != 0)
            {
                return false;
            }

            if ((positions & KeyPositions.Self) != 0)
            {
                MarkOne(element);
            }

            if ((positions & KeyPositions.Parent) != 0)
            {
                MarkChildren(element, dependency);
            }

            if ((positions & KeyPositions.Ancestor) != 0)
            {
                MarkDescendants(element, dependency);
            }

            if ((positions & (KeyPositions.Sibling | KeyPositions.ParentSibling | KeyPositions.AncestorSibling)) != 0)
            {
                for (var sibling = element.NextElementSibling; sibling is not null; sibling = sibling.NextElementSibling)
                {
                    if ((positions & KeyPositions.Sibling) != 0)
                    {
                        MarkOne(sibling, dependency);
                    }

                    if ((positions & KeyPositions.ParentSibling) != 0)
                    {
                        MarkChildren(sibling, dependency);
                    }

                    if ((positions & KeyPositions.AncestorSibling) != 0)
                    {
                        MarkDescendants(sibling, dependency);
                    }
                }
            }

            return true;
        }

        private void MarkOne(IElement element, StyleDependencies.KeyDependency? dependency = null)
        {
            if (_entries.ContainsKey(element) && (dependency is null || dependency.MayConcern(element)))
            {
                _dirty.Add(element);
            }
        }

        private void MarkChildren(IElement element, StyleDependencies.KeyDependency? dependency)
        {
            foreach (var child in element.Children)
            {
                MarkOne(child, dependency);
            }
        }

        private void MarkDescendants(IElement element, StyleDependencies.KeyDependency? dependency)
        {
            foreach (var descendant in element.GetDescendants().OfType<IElement>())
            {
                MarkOne(descendant, dependency);
            }
        }

        /// <summary>
        /// Forgets the styles of the elements of inserted or removed subtrees, which now are
        /// somewhere else (or nowhere).
        /// </summary>
        private void Forget(INodeList? nodes)
        {
            if (nodes is null)
            {
                return;
            }

            foreach (var node in nodes)
            {
                if (node is IElement element)
                {
                    foreach (var removed in element.DescendantsAndSelf<IElement>())
                    {
                        _entries.Remove(removed);
                        _dirty.Remove(removed);
                    }
                }
            }
        }

        private void Reset()
        {
            _outlivesRules = false;
            _entries.Clear();
            _dirty.Clear();
        }

        private static ICssStyleDeclaration Freeze(ICssStyleDeclaration style) => style is CssStyleDeclaration declaration ? declaration.Freeze() : style;

        private static Boolean AreSame(ICssProperty? former, ICssProperty? current)
        {
            if (ReferenceEquals(former, current))
            {
                return true;
            }
            else if (former is null || current is null || former.IsImportant != current.IsImportant || !former.Name.Equals(current.Name, StringComparison.Ordinal))
            {
                return false;
            }

            var a = former.RawValue;
            var b = current.RawValue;

            // equality is only a quick check: the serialization tells
            return ReferenceEquals(a, b) || (a is not null && b is not null && a.Equals(b) && a.CssText.Equals(b.CssText, StringComparison.Ordinal));
        }

        #endregion

        #region Nested Types

        /// <summary>
        /// The styles kept for an element.
        /// </summary>
        internal sealed class Entry
        {
            public Entry(ICssStyleDeclaration explicitStyle, ICssStyleDeclaration computed, VolatileMatches? volatileMatches, Boolean hasReadContainer, Object? generation, Object? parentGeneration)
            {
                ParentGeneration = parentGeneration;
                Explicit = explicitStyle;
                Computed = Freeze(computed);
                Generation = generation ?? Computed;
                VolatileMatches = volatileMatches;
                HasReadContainer = hasReadContainer;
            }

            public ICssStyleDeclaration Explicit { get; }

            /// <summary>
            /// Gets a copy of the computed style of the element, which nobody else has.
            /// </summary>
            public ICssStyleDeclaration Computed { get; }

            /// <summary>
            /// Gets the matches of the volatile rules that may match the element, which are
            /// matched every time, or null if there are none.
            /// </summary>
            public VolatileMatches? VolatileMatches { get; }

            /// <summary>
            /// Gets if the style has container units, i.e., it is computed every time.
            /// </summary>
            public Boolean HasReadContainer { get; }

            /// <summary>
            /// Gets what stands for the computed style: it is another object once the style
            /// changed in a way that the children may see (see StyleChange).
            /// </summary>
            public Object Generation { get; }

            /// <summary>
            /// Gets or sets the generation of the parent's style that this one belongs to.
            /// </summary>
            public Object? ParentGeneration { get; set; }

            /// <summary>
            /// Gets or sets what is kept for the ::before of the element.
            /// </summary>
            public PseudoEntry? Before { get; set; }

            /// <summary>
            /// Gets or sets what is kept for the ::after of the element.
            /// </summary>
            public PseudoEntry? After { get; set; }
        }

        /// <summary>
        /// The styles kept for a pseudo-element, which are the ones of the same rules as long as
        /// its element is not marked.
        /// </summary>
        internal sealed class PseudoEntry
        {
            /// <summary>
            /// No rule may declare the content, i.e., there is no box.
            /// </summary>
            public static readonly PseudoEntry None = new(null, null);

            public PseudoEntry(ICssStyleDeclaration? explicitStyle, VolatileMatches? volatileMatches)
            {
                Explicit = explicitStyle;
                VolatileMatches = volatileMatches;
            }

            public ICssStyleDeclaration? Explicit { get; }

            public VolatileMatches? VolatileMatches { get; }

            /// <summary>
            /// Gets or sets the kept computed style, if there is content.
            /// </summary>
            public Entry? Styles { get; set; }
        }

        /// <summary>
        /// What a render device tells the cascade and the computation.
        /// </summary>
        private sealed class DeviceState : IEquatable<DeviceState>
        {
            private readonly IRenderDevice _device;
            private readonly Object[] _values;

            public DeviceState(IRenderDevice device)
            {
                _device = device;
                var values = new List<Object>
                {
                    device.ViewPortWidth, device.ViewPortHeight, device.DeviceWidth, device.DeviceHeight,
                    device.IsInterlaced, device.IsScripting, device.IsGrid, device.Resolution,
                    device.Frequency, device.ColorBits, device.MonochromeBits, device.Category,
                };

                if (device is IRenderDimensions dimensions)
                {
                    values.Add(dimensions.RenderWidth);
                    values.Add(dimensions.RenderHeight);
                    values.Add(dimensions.FontSize);
                }

                if (device is IRenderDevicePreferences { Preferences: { } preferences })
                {
                    foreach (var preference in preferences.OrderBy(m => m.Key, StringComparer.Ordinal))
                    {
                        values.Add(preference.Key);
                        values.Add(preference.Value ?? String.Empty);
                    }
                }

                _values = values.ToArray();
            }

            public Boolean Equals(DeviceState? other) =>
                other is not null && ReferenceEquals(_device, other._device) && _values.SequenceEqual(other._values);

            public override Boolean Equals(Object? obj) => Equals(obj as DeviceState);

            public override Int32 GetHashCode() => _device.GetHashCode();
        }

        #endregion
    }

    /// <summary>
    /// What a change of the computed style of the parent means for the one of an element.
    /// </summary>
    enum ParentEffect
    {
        /// <summary>
        /// The computed style stays the same.
        /// </summary>
        None,

        /// <summary>
        /// Only what is inherited changes, i.e., the declared values are still computed the same.
        /// </summary>
        Inherited,

        /// <summary>
        /// The style has to be computed again.
        /// </summary>
        Computed,
    }

    /// <summary>
    /// How the computed style of a parent changed, and since when: the styles kept for a child
    /// may be of an earlier render, e.g. if the child was in a closed details element meanwhile.
    /// </summary>
    readonly struct StyleChange
    {
        private readonly StyleDiff _diff;
        private readonly Object? _former;

        public StyleChange(StyleDiff diff, Object? former, Object current)
        {
            _diff = diff;
            _former = former;
            Current = current;
        }

        // the document element has no parent, which hence never changes
        public static readonly StyleChange Root = new(StyleDiff.Same, null, new Object());

        /// <summary>
        /// Gets the generation of the style of the parent as it is now.
        /// </summary>
        public Object Current { get; }

        /// <summary>
        /// Gets how the parent changed since the given styles of a child were kept.
        /// </summary>
        public StyleDiff Since(RenderStyleCache.Entry child) =>
            ReferenceEquals(child.ParentGeneration, Current) ? StyleDiff.Same :
            _former is not null && ReferenceEquals(child.ParentGeneration, _former) ? _diff :
            StyleDiff.All;
    }

    /// <summary>
    /// How the computed style of an element changed, as far as its children are concerned:
    /// not at all, in the given properties only (which children do not inherit, or just pass
    /// on), or in a way that may change the computed style of every child.
    /// </summary>
    sealed class StyleDiff
    {
        public static readonly StyleDiff Same = new(null, null, false);

        public static readonly StyleDiff All = new(null, null, true);

        public StyleDiff(HashSet<String> names, HashSet<String>? inherited)
            : this(names, inherited, false)
        {
            // for a child passing them on nothing else changed
            ForChildren = inherited is null ? Same : inherited.Count == names.Count ? this : new StyleDiff(inherited, inherited);
        }

        private StyleDiff(HashSet<String>? names, HashSet<String>? inherited, Boolean isAll)
        {
            Names = names;
            Inherited = inherited;
            IsAll = isAll;
            ForChildren = this;
        }

        public HashSet<String>? Names { get; }

        /// <summary>
        /// Gets the ones of the names children inherit, if any.
        /// </summary>
        public HashSet<String>? Inherited { get; }

        /// <summary>
        /// Gets how the style of a child changed that only passes on what it inherits.
        /// </summary>
        public StyleDiff ForChildren { get; }

        public Boolean IsAll { get; }
    }
}
