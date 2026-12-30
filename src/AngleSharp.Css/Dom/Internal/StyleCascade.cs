namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Values;
    using AngleSharp.Dom;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// The declarations that apply to an element, in the order the cascade applies them: a later
    /// one replaces an earlier one, unless only that is important. They are kept until the winners
    /// are known, as `revert` and `revert-layer` ask for the winner without some of them.
    /// </summary>
    sealed class StyleCascade
    {
        // these are no layers of rules, but are rolled back on their own (CSS Cascade 5, 6.4)
        private const Int32 HintsRank = -1;
        private const Int32 InlineRank = Int32.MaxValue;

        private readonly List<Step> _steps;

        [ThreadStatic]
        private static StyleCascade? _instance;

        private StyleCascade(IEnumerable<Step> steps)
        {
            _steps = new List<Step>(steps);
        }

        /// <summary>
        /// Takes the cascade of the thread, which is reused from element to element.
        /// </summary>
        public static StyleCascade Take()
        {
            var cascade = _instance ?? new StyleCascade(Array.Empty<Step>());
            _instance = null;
            return cascade;
        }

        public void Return()
        {
            _steps.Clear();
            _instance = this;
        }

        /// <summary>
        /// Adds the declarations of a rule in the layer with the given rank of the tree (i.e., the
        /// styles the rule is from).
        /// </summary>
        public void AddRule(ICssStyleDeclaration style, Object tree, Boolean isDefault, Int32 layerRank, Boolean onlyImportant = false) =>
            _steps.Add(new Step(style, new Layer(tree, isDefault, layerRank), onlyImportant));

        public void AddHints(ICssStyleDeclaration? style) => AddLayer(style, HintsRank);

        public void AddInline(ICssStyleDeclaration? style) => AddLayer(style, InlineRank);

        private void AddLayer(ICssStyleDeclaration? style, Int32 rank)
        {
            if (style is not null)
            {
                _steps.Add(new Step(style, new Layer(null, false, rank), false));
            }
        }

        /// <summary>
        /// Sets the winning declarations.
        /// </summary>
        public void Apply(CssStyleDeclaration target, IBrowsingContext context) => Apply(target, context, null);

        private void Apply(CssStyleDeclaration target, IBrowsingContext context, LogicalProperties.Flow? knownFlow)
        {
            foreach (var step in _steps)
            {
                target.SetDeclarations(step.OnlyImportant ? step.Style.Where(m => m.IsImportant) : step.Style);
            }

            Dictionary<String, Rollback>? rollbacks = null;

            foreach (var declaration in target.Declarations)
            {
                if (declaration.RawValue is CssRevertValue)
                {
                    (rollbacks ??= new Dictionary<String, Rollback>(StringComparer.Ordinal))[declaration.Name] = new Rollback(declaration);
                }
            }

            if (rollbacks is not null)
            {
                RollBack(target, rollbacks, context, knownFlow);
            }
        }

        /// <summary>
        /// Replaces the keywords by the declarations that win without the ones of the origin or
        /// the layer that is reverted. These may be keywords as well, so the declarations are
        /// walked once from the last to the first, leaving out what is reverted by then.
        /// </summary>
        private void RollBack(CssStyleDeclaration target, Dictionary<String, Rollback> rollbacks, IBrowsingContext context, LogicalProperties.Flow? knownFlow)
        {
            var flow = knownFlow ?? new LogicalProperties.Flow(target);
            var hasLogical = false;
            // the later one of a pair wins, which has to be the result, so both are removed
            var removed = new HashSet<String>(StringComparer.Ordinal);

            // a logical property shares the cascade with its physical counterpart
            foreach (var declaration in target.Declarations)
            {
                if (flow.GetPhysicalName(declaration.Name) is { } physical)
                {
                    hasLogical = true;

                    if (rollbacks.TryGetValue(declaration.Name, out var rollback) || rollbacks.TryGetValue(physical, out rollback))
                    {
                        rollbacks[declaration.Name] = rollback;
                        rollbacks[physical] = rollback;
                        removed.Add(declaration.Name);
                        removed.Add(physical);
                    }
                }
            }

            // the writing mode and the direction may be inherited (or change by this), so this is
            // done again if they turn out to be different (see PrepareComputedDeclarations)
            if (hasLogical && knownFlow is null)
            {
                var steps = _steps.ToArray();
                target.FlowRollback = new FlowRollback(flow, actual =>
                {
                    var style = new CssStyleDeclaration(context);
                    new StyleCascade(steps).Apply(style, context, actual);
                    return style;
                });
            }

            var pending = new HashSet<Rollback>(rollbacks.Values);
            Walk(important: true);
            Walk(important: false);

            var results = new List<ICssProperty>();

            foreach (var rollback in new HashSet<Rollback>(rollbacks.Values))
            {
                if (rollback.GetResult(context) is { } result)
                {
                    results.Add(result);
                }
                else
                {
                    removed.Add(rollback.Name);
                }
            }

            target.RemoveDeclarations(removed);

            foreach (var result in results)
            {
                target.ReplaceDeclaration(result);
            }

            void Walk(Boolean important)
            {
                for (var i = _steps.Count - 1; i >= 0 && pending.Count > 0; i--)
                {
                    var step = _steps[i];

                    if (step.OnlyImportant && !important)
                    {
                        continue;
                    }

                    var declarations = step.Style as IReadOnlyList<ICssProperty> ?? step.Style.ToArray();

                    for (var j = declarations.Count - 1; j >= 0; j--)
                    {
                        var declaration = declarations[j];

                        if (declaration.IsImportant != important)
                        {
                            continue;
                        }

                        Visit(step, declaration.Name, declaration);

                        // `overflow` is kept as a shorthand
                        if (declaration.IsShorthand)
                        {
                            foreach (var longhand in context.GetDeclarationInfo(declaration.Name).Longhands)
                            {
                                if (rollbacks.ContainsKey(longhand) && step.Style.GetProperty(longhand) is { } property)
                                {
                                    Visit(step, longhand, property);
                                }
                            }
                        }
                    }
                }
            }

            void Visit(Step step, String name, ICssProperty declaration)
            {
                if (rollbacks.TryGetValue(name, out var rollback) && pending.Contains(rollback) && rollback.Visit(step.Layer, declaration))
                {
                    pending.Remove(rollback);
                }
            }
        }

        /// <summary>
        /// The search for the declaration that replaces a keyword.
        /// </summary>
        private sealed class Rollback
        {
            private readonly ICssProperty _keyword;
            private readonly HashSet<Layer> _layers = new();
            private Boolean _isAuthorReverted;
            private ICssProperty? _winner;

            public Rollback(ICssProperty keyword)
            {
                _keyword = keyword;
            }

            public String Name => _keyword.Name;

            /// <summary>
            /// Looks at the next declaration, from the last to the first in the cascade.
            /// </summary>
            /// <returns>True if the search is over.</returns>
            public Boolean Visit(Layer layer, ICssProperty declaration)
            {
                if ((_isAuthorReverted && !layer.IsDefault) || _layers.Contains(layer))
                {
                    return false;
                }
                else if (declaration.RawValue is not CssRevertValue keyword)
                {
                    _winner = declaration;
                    return true;
                }
                else if (ReferenceEquals(keyword, CssRevertValue.Layer))
                {
                    _layers.Add(layer);
                    return false;
                }

                _isAuthorReverted = true;
                // there is no origin before the one of the user agent
                return layer.IsDefault;
            }

            /// <summary>
            /// Gets the declaration to use, or null for a custom property that is not declared.
            /// </summary>
            public ICssProperty? GetResult(IBrowsingContext context)
            {
                if (_winner is null)
                {
                    if (Name.StartsWith("--", StringComparison.Ordinal))
                    {
                        return null;
                    }

                    // a longhand of `overflow`, which may still be declared, has to win over it
                    var unset = context.CreateProperty(_keyword.Name);
                    unset.InitValue(CssKeywords.Unset);
                    unset.InitImportant(_keyword.IsImportant);
                    return unset;
                }

                // the priority stays the one of the keyword, e.g., for the animated values
                return _winner.IsImportant == _keyword.IsImportant || _winner is not CssProperty property ? _winner :
                    new CssProperty(property.Name, property.Converter, property.Flags, property.RawValue, _keyword.IsImportant);
            }
        }

        /// <summary>
        /// A cascade layer of the user agent or of the author, whose trees have their own ones.
        /// </summary>
        private readonly struct Layer : IEquatable<Layer>
        {
            private readonly Object? _tree;
            private readonly Int32 _rank;

            public Layer(Object? tree, Boolean isDefault, Int32 rank)
            {
                _tree = tree;
                _rank = rank;
                IsDefault = isDefault;
            }

            public Boolean IsDefault { get; }

            public Boolean Equals(Layer other) => ReferenceEquals(_tree, other._tree) && IsDefault == other.IsDefault && _rank == other._rank;

            public override Boolean Equals(Object? obj) => obj is Layer other && Equals(other);

            public override Int32 GetHashCode() => IsDefault ? ~_rank : _rank;
        }

        private readonly struct Step
        {
            public Step(ICssStyleDeclaration style, Layer layer, Boolean onlyImportant)
            {
                Style = style;
                Layer = layer;
                OnlyImportant = onlyImportant;
            }

            public ICssStyleDeclaration Style { get; }

            public Layer Layer { get; }

            public Boolean OnlyImportant { get; }
        }
    }
}
