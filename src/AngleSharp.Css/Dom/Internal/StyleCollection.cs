namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Values;
    using AngleSharp.Dom;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;

    sealed class StyleCollection : IStyleCollection
    {
        #region Fields

        private IEnumerable<ICssStyleSheet> _defaultSheets;
        private IEnumerable<ICssStyleSheet> _sheets;
        private readonly IRenderDevice _device;
        private readonly IDocument? _document;
        private List<ICssStyleRule>? _rules;
        private List<Int32>? _layerRanks;
        private Dictionary<Int32, RuleCondition>? _conditions;
        private StyleRuleIndex? _index;
        private StyleRuleIndex.ContentRules? _contentRules;
        private Boolean _hasNestedRules;
        private Dictionary<ICssLayerRule, Layer>? _nestedLayers;
        private Int32 _defaultRuleCount;
        private CssPropertyRegistry? _registry;
        private List<Object>? _signature;
        // what the rules were collected from (see IsUpToDate)
        private Source[]? _sources;
        private Int32 _defaultSourceCount;
        private CssPropertyRegistry? _scripted;
        private readonly List<Gate> _gates = new();
        private readonly List<ICssStyleSheet> _effectiveSheets = new();

        // separates the rules of the default sheets from the author's in the signature
        private static readonly Object AuthorSheets = new();

        #endregion

        #region ctor

        public StyleCollection(IEnumerable<ICssStyleSheet> sheets, IRenderDevice device)
            : this(Enumerable.Empty<ICssStyleSheet>(), sheets, device)
        {
        }

        public StyleCollection(IEnumerable<ICssStyleSheet> defaultSheets, IEnumerable<ICssStyleSheet> sheets, IRenderDevice device, IElement? scope = null, IDocument? document = null)
        {
            _defaultSheets = defaultSheets;
            _sheets = sheets;
            _device = device;
            _document = document ?? scope?.Owner;
            Scope = scope;
        }

        #endregion

        #region Properties

        public IRenderDevice Device => _device;

        /// <summary>
        /// Gets the element the rules are scoped to, e.g. the host of a shadow tree whose style
        /// sheets these are (matched by :host), otherwise the document element.
        /// </summary>
        internal IElement? Scope { get; }

        /// <summary>
        /// Gets the styles of the tree the host of a shadow tree is in, whose ::part() rules
        /// style the parts of the shadow tree (CSS Shadow Parts 1), if these are of a shadow tree.
        /// </summary>
        internal StyleCollection? Outer => _outer ??= OuterProvider?.Invoke();

        internal Func<StyleCollection?>? OuterProvider { get; set; }

        private StyleCollection? _outer;

        #endregion

        #region Methods

        /// <summary>
        /// Gets the rules that apply independent of the element, i.e., without the ones
        /// in @container and @starting-style.
        /// </summary>
        public IEnumerator<ICssStyleRule> GetEnumerator() => (HasConditions ?
            GetRules().Where((_, index) => GetCondition(index) is null) :
            GetRules()).GetEnumerator();

        /// <summary>
        /// Gets the flattened list of style rules that apply to the current
        /// device. The supplied sheet sequence is usually a lazy query over the
        /// document, so it is walked exactly once and the result is reused for
        /// the lifetime of the collection - which spans a single cascade or
        /// render pass. Without this the whole DOM would be re-walked for every
        /// element, and for every one of its ancestors.
        /// </summary>
        internal List<ICssStyleRule> GetRules() => _rules ??= CollectRules();

        /// <summary>
        /// Gets if there are rules in @container or @starting-style, also nested in style rules.
        /// </summary>
        internal Boolean HasConditions
        {
            get
            {
                GetRules();
                return _hasConditions;
            }
        }

        private Boolean _hasConditions;

        /// <summary>
        /// Gets the condition of the rule at the given index of GetRules, if any.
        /// </summary>
        internal RuleCondition? GetCondition(Int32 index)
        {
            GetRules();
            return _conditions is not null && _conditions.TryGetValue(index, out var condition) ? condition : null;
        }

        /// <summary>
        /// Gets the index of the rules from GetRules, which narrows down the
        /// rules that need to be matched against an element.
        /// </summary>
        internal StyleRuleIndex GetIndex() => _index ??= new StyleRuleIndex(GetRules());

        /// <summary>
        /// Gets the rules that may declare the content of a pseudo-element.
        /// </summary>
        internal StyleRuleIndex.ContentRules GetContentRules() => _contentRules ??= new StyleRuleIndex.ContentRules(GetIndex(), GetRules());

        /// <summary>
        /// Gets if there are rules nested in style rules, which the signature does not tell.
        /// </summary>
        internal Boolean HasNestedRules
        {
            get
            {
                GetRules();
                return _hasNestedRules;
            }
        }

        /// <summary>
        /// Takes over the index of another collection that has the same rules (see HasSameRules).
        /// The declarations of the rules may be different, but not the rules nested in them.
        /// </summary>
        internal void TakeIndex(StyleCollection other) => _index ??= other._index;

        /// <summary>
        /// Gets the rank of the cascade layer of the rule at the given index of
        /// GetRules: rules of a lower rank lose against rules of a higher rank
        /// (of the same origin). Unlayered rules have the highest rank.
        /// </summary>
        internal Int32 GetLayerRank(Int32 index)
        {
            GetRules();
            return _layerRanks![index];
        }

        /// <summary>
        /// Gets the rank of the cascade layer of a @layer rule nested in a style rule.
        /// </summary>
        internal Int32? GetNestedLayerRank(ICssLayerRule rule)
        {
            GetRules();
            return _nestedLayers is not null && _nestedLayers.TryGetValue(rule, out var layer) ? layer.Rank : null;
        }

        /// <summary>
        /// Gets the number of rules at the beginning of the list from GetRules
        /// that stem from the default (user agent) stylesheets. These rules
        /// precede all author rules in the cascade, independent of specificity.
        /// </summary>
        internal Int32 GetDefaultRuleCount()
        {
            GetRules();
            return _defaultRuleCount;
        }

        /// <summary>
        /// Gets the custom properties registered by the valid @property rules of the style
        /// sheets, which are collected with the rules: the last registration of a name wins.
        /// The registrations of script (CSS.registerProperty) of the document win over them.
        /// </summary>
        internal CssPropertyRegistry GetRegistrations()
        {
            GetRules();
            return _registry!;
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Gets if the other collection is made of the same rules as this one (the same
        /// objects, with the same selectors, in the same order, valid for the same device and
        /// registrations), so this one's index serves it as well.
        /// </summary>
        internal Boolean HasSameRules(StyleCollection other)
        {
            if (!ReferenceEquals(_device, other._device) || !ReferenceEquals(Scope, other.Scope))
            {
                return false;
            }

            GetRules();
            other.GetRules();
            var mine = _signature!;
            var theirs = other._signature!;

            if (mine.Count != theirs.Count)
            {
                return false;
            }

            for (var i = 0; i < mine.Count; i++)
            {
                if (!ReferenceEquals(mine[i], theirs[i]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Gets the sum of the versions of the style sheets in effect (see CssStyleVersion),
        /// which only moves on as long as these are the same (see HasSameRules).
        /// </summary>
        internal Int64 GetSheetVersions()
        {
            GetRules();
            var version = 0L;

            foreach (var sheet in _effectiveSheets)
            {
                version += CssStyleVersion.Of(sheet);
            }

            return version;
        }

        /// <summary>
        /// Gets if the other (just created) collection would have exactly the rules of this one,
        /// and none of them changed since this one collected them. In contrast to HasSameRules
        /// this is known without collecting the rules of the other one, which takes a walk over
        /// all rules of all sheets for every style computed or tree rendered: any change of a
        /// sheet advances its version (see CssStyleVersion), so only the sheets are compared, and
        /// the conditions depending on the device are evaluated again.
        /// </summary>
        internal Boolean IsUpToDate(StyleCollection other)
        {
            var sources = _sources;

            if (_rules is null || sources is null || !ReferenceEquals(_device, other._device) ||
                !ReferenceEquals(Scope, other.Scope) || !ReferenceEquals(_document, other._document) ||
                !ReferenceEquals(_scripted, other.GetScriptedRegistrations()))
            {
                return false;
            }

            var defaults = Materialize(ref other._defaultSheets);
            var authors = Materialize(ref other._sheets);

            if (sources.Length != defaults.Count + authors.Count || _defaultSourceCount != defaults.Count)
            {
                return false;
            }

            for (var i = 0; i < sources.Length; i++)
            {
                if (!sources[i].IsUnchanged(i < defaults.Count ? defaults[i] : authors[i - defaults.Count], _device))
                {
                    return false;
                }
            }

            foreach (var gate in _gates)
            {
                if (!gate.IsUnchanged(_device))
                {
                    return false;
                }
            }

            return true;
        }

        private static IReadOnlyList<ICssStyleSheet> Materialize(ref IEnumerable<ICssStyleSheet> sheets)
        {
            if (sheets is IReadOnlyList<ICssStyleSheet> list)
            {
                return list;
            }

            // usually a lazy query over the document
            var result = sheets.ToList();
            sheets = result;
            return result;
        }

        private CssPropertyRegistry? GetScriptedRegistrations() =>
            _document is not null ? CssScriptPropertyRegistrations.Get(_document) : null;

        private List<ICssStyleRule> CollectRules()
        {
            var rules = new List<ICssStyleRule>();
            var layers = new List<Layer>();
            _registry = new CssPropertyRegistry();
            _signature = new List<Object>();
            var defaults = Materialize(ref _defaultSheets);
            var authors = Materialize(ref _sheets);
            var scripted = _scripted = GetScriptedRegistrations();
            // taken before collecting: a change made meanwhile outdates the collection
            _defaultSourceCount = defaults.Count;
            _sources = defaults.Concat(authors).Select(sheet => new Source(sheet, _device)).ToArray();
            AddRules(rules, layers, defaults);
            _defaultRuleCount = rules.Count;
            _signature.Add(AuthorSheets);
            AddRules(rules, layers, WithoutEarlierDuplicates(authors));

            if (scripted is not null)
            {
                _signature.Add(scripted);
                _registry.RegisterAll(scripted);
            }
            _layerRanks = layers.ConvertAll(m => m.Rank);
            return rules;
        }

        private void AddRules(List<ICssStyleRule> rules, List<Layer> layers, IEnumerable<ICssStyleSheet> sheets)
        {
            // each origin has its own layers
            var root = new Layer();

            foreach (var sheet in sheets)
            {
                if (!sheet.IsDisabled && sheet.Media.Validate(_device))
                {
                    _signature!.Add(sheet);
                    _effectiveSheets.Add(sheet);
                    AddRules(rules, layers, sheet.Rules, root, null);
                }
            }

            root.AssignRanks();
        }

        /// <summary>
        /// Leaves out a style sheet linked again later on (e.g. a page linking its style sheets
        /// twice). The later copy wins every tie the earlier one could, so the cascade stays the
        /// same, but every element would be matched against both. Sheets with cascade layers
        /// are kept, as layers are ordered by their first appearance.
        /// </summary>
        private static IEnumerable<ICssStyleSheet> WithoutEarlierDuplicates(IReadOnlyList<ICssStyleSheet> list)
        {
            var duplicates = default(HashSet<Int32>);
            var seen = default(Dictionary<String, Int32>);

            for (var i = list.Count - 1; i >= 0; i--)
            {
                var sheet = list[i];
                var href = sheet.Href;

                if (String.IsNullOrEmpty(href) || HasLayers(sheet.Rules))
                {
                    continue;
                }

                var key = String.Concat(href, "\n", sheet.Media.MediaText, "\n", sheet.IsDisabled ? "1" : "0", "\n", sheet.Rules.Length.ToString());
                seen ??= new Dictionary<String, Int32>(StringComparer.Ordinal);

                if (seen.ContainsKey(key))
                {
                    (duplicates ??= new HashSet<Int32>()).Add(i);
                }
                else
                {
                    seen.Add(key, i);
                }
            }

            if (duplicates is null)
            {
                return list;
            }

            return list.Where((_, index) => !duplicates.Contains(index));
        }

        private static Boolean HasLayers(ICssRuleList rules)
        {
            foreach (var rule in rules)
            {
                if (rule is ICssLayerRule || (rule is ICssGroupingRule group && HasLayers(group.Rules)) || (rule is ICssStyleRule { Rules: { Length: > 0 } nested } && HasLayers(nested)))
                {
                    return true;
                }
            }

            return false;
        }

        private void AddRules(List<ICssStyleRule> rules, List<Layer> layers, ICssRuleList list, Layer layer, RuleCondition? condition)
        {
            foreach (var rule in list)
            {
                _signature!.Add(rule);

                switch (rule)
                {
                    case ICssStyleRule style:
                        // a rule given another selector text gets another selector
                        _signature.Add(style.Selector);

                        if (condition is not null)
                        {
                            (_conditions ??= new Dictionary<Int32, RuleCondition>())[rules.Count] = condition;
                        }

                        rules.Add(style);
                        layers.Add(layer);

                        if (style.Rules.Length > 0)
                        {
                            _hasNestedRules = true;
                            AddNestedLayers(style.Rules, layer);
                        }

                        break;
                    case CssPropertyRule property:
                        var registration = property.CreateRegistration();

                        if (registration is not null)
                        {
                            _registry!.Register(registration);
                        }

                        break;
                    case ICssMediaRule media when IsValid(media):
                        _signature.Add(media.Rules);
                        AddRules(rules, layers, media.Rules, layer, condition);
                        break;
                    case ICssSupportsRule supports when IsValid(supports):
                        _signature.Add(supports.Rules);
                        AddRules(rules, layers, supports.Rules, layer, condition);
                        break;
                    case ICssScopeRule scope:
                        _signature.Add(scope.Rules);
                        AddRules(rules, layers, scope.Rules, layer, condition);
                        break;
                    case ICssLayerRule { IsStatement: true } statement:
                        // only declares the order of the layers, e.g. @layer reset, base;
                        foreach (var name in statement.Name.Split(','))
                        {
                            layer.Resolve(name);
                        }

                        break;
                    case ICssLayerRule block:
                        AddRules(rules, layers, block.Rules, GetLayer(block, layer), condition);
                        break;
                    case ICssContainerRule or ICssStartingStyleRule:
                        // these depend on the element, but a layer or a registration does not
                        var group = (ICssGroupingRule)rule;
                        _hasConditions = true;
                        _signature.Add(group.Rules);
                        AddRules(rules, layers, group.Rules, layer, new RuleCondition(group, condition));
                        break;
                }
            }
        }

        /// <summary>
        /// Finds the layers nested in a style rule, which take part in the order of the layers.
        /// </summary>
        private void AddNestedLayers(ICssRuleList list, Layer layer)
        {
            foreach (var rule in list)
            {
                switch (rule)
                {
                    case ICssStyleRule style:
                        AddNestedLayers(style.Rules, layer);
                        break;
                    case ICssMediaRule media when IsValid(media):
                        AddNestedLayers(media.Rules, layer);
                        break;
                    case ICssSupportsRule supports when IsValid(supports):
                        AddNestedLayers(supports.Rules, layer);
                        break;
                    case ICssScopeRule scope:
                        AddNestedLayers(scope.Rules, layer);
                        break;
                    case ICssLayerRule { IsStatement: false } block:
                        var nested = GetLayer(block, layer);
                        (_nestedLayers ??= new Dictionary<ICssLayerRule, Layer>())[block] = nested;
                        AddNestedLayers(block.Rules, nested);
                        break;
                    case ICssContainerRule or ICssStartingStyleRule:
                        _hasConditions = true;
                        AddNestedLayers(((ICssGroupingRule)rule).Rules, layer);
                        break;
                }
            }
        }

        private static Layer GetLayer(ICssLayerRule rule, Layer parent) =>
            String.IsNullOrWhiteSpace(rule.Name) ? parent.AddAnonymous() : parent.Resolve(rule.Name);

        /// <summary>
        /// Evaluates the condition of the @media or @supports rule, which is remembered to find
        /// out if it still is the same (see IsUpToDate).
        /// </summary>
        private Boolean IsValid(ICssGroupingRule rule)
        {
            var gate = new Gate(rule, _device);
            _gates.Add(gate);
            return gate.IsValid;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        #endregion

        #region Sources

        /// <summary>
        /// The condition of a rule with its result for the device.
        /// </summary>
        private readonly struct Gate
        {
            private readonly ICssGroupingRule _rule;

            public Gate(ICssGroupingRule rule, IRenderDevice device)
            {
                _rule = rule;
                IsValid = Evaluate(rule, device);
            }

            public Boolean IsValid { get; }

            public Boolean IsUnchanged(IRenderDevice device) => Evaluate(_rule, device) == IsValid;

            private static Boolean Evaluate(ICssGroupingRule rule, IRenderDevice device) =>
                rule is ICssMediaRule media ? media.IsValid(device) : ((ICssSupportsRule)rule).IsValid(device);
        }

        /// <summary>
        /// What of a style sheet decides about its rules in the collection.
        /// </summary>
        private readonly struct Source
        {
            private readonly ICssStyleSheet _sheet;
            private readonly Int64 _version;
            private readonly Boolean _isDisabled;
            private readonly Boolean _isValid;
            private readonly String? _href;

            public Source(ICssStyleSheet sheet, IRenderDevice device)
            {
                _sheet = sheet;
                _version = CssStyleVersion.Of(sheet);
                _isDisabled = sheet.IsDisabled;
                _isValid = !_isDisabled && sheet.Media.Validate(device);
                _href = sheet.Href;
            }

            // the changes of another implementation are not known
            public Boolean IsUnchanged(ICssStyleSheet sheet, IRenderDevice device) =>
                ReferenceEquals(sheet, _sheet) && sheet is CssStyleSheet && CssStyleVersion.Of(sheet) == _version &&
                sheet.IsDisabled == _isDisabled && String.Equals(sheet.Href, _href, StringComparison.Ordinal) &&
                (!_isDisabled && sheet.Media.Validate(device)) == _isValid;
        }

        #endregion

        #region Layer

        /// <summary>
        /// A cascade layer (CSS Cascade 5, 6.4). Layers are ordered by their
        /// first appearance; the rules of a layer itself come after the ones of
        /// its sub-layers, and the unlayered rules after all layers.
        /// </summary>
        private sealed class Layer
        {
            private readonly Dictionary<String, Layer> _named = new(StringComparer.Ordinal);
            private readonly List<Layer> _children = new();

            public Int32 Rank { get; private set; }

            public Layer Resolve(String name)
            {
                var layer = this;

                // a.b is the sub-layer b of the layer a
                foreach (var part in name.Split('.'))
                {
                    var key = part.Trim();

                    if (!layer._named.TryGetValue(key, out var child))
                    {
                        child = new Layer();
                        layer._named.Add(key, child);
                        layer._children.Add(child);
                    }

                    layer = child;
                }

                return layer;
            }

            public Layer AddAnonymous()
            {
                var layer = new Layer();
                _children.Add(layer);
                return layer;
            }

            /// <summary>
            /// Ranks the layers below this one, each after its own sub-layers, and this one last.
            /// A name such as a.b.c nests once per part, i.e., this must not recurse.
            /// </summary>
            public void AssignRanks()
            {
                var next = 0;
                var open = new Stack<KeyValuePair<Layer, Int32>>();
                open.Push(new KeyValuePair<Layer, Int32>(this, 0));

                while (open.Count > 0)
                {
                    var current = open.Pop();
                    var layer = current.Key;
                    var index = current.Value;

                    if (index < layer._children.Count)
                    {
                        open.Push(new KeyValuePair<Layer, Int32>(layer, index + 1));
                        open.Push(new KeyValuePair<Layer, Int32>(layer._children[index], 0));
                    }
                    else
                    {
                        layer.Rank = next++;
                    }
                }
            }
        }

        #endregion
    }
}
