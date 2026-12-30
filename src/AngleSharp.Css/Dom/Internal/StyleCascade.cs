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

        private readonly List<Step> _steps = new();

        [ThreadStatic]
        private static StyleCascade? _instance;

        /// <summary>
        /// Takes the cascade of the thread, which is reused from element to element.
        /// </summary>
        public static StyleCascade Take()
        {
            var cascade = _instance ?? new StyleCascade();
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
            _steps.Add(new Step(style, tree, isDefault, layerRank, onlyImportant));

        public void AddHints(ICssStyleDeclaration? style) => AddLayer(style, HintsRank);

        public void AddInline(ICssStyleDeclaration? style) => AddLayer(style, InlineRank);

        private void AddLayer(ICssStyleDeclaration? style, Int32 rank)
        {
            if (style is not null)
            {
                _steps.Add(new Step(style, null, false, rank, false));
            }
        }

        /// <summary>
        /// Sets the winning declarations.
        /// </summary>
        public void Apply(CssStyleDeclaration target, IBrowsingContext context)
        {
            foreach (var step in _steps)
            {
                target.SetDeclarations(step.OnlyImportant ? step.Style.Where(m => m.IsImportant) : step.Style);
            }

            List<ICssProperty>? reverts = null;

            foreach (var declaration in target.Declarations)
            {
                if (declaration.RawValue is CssRevertValue)
                {
                    (reverts ??= new List<ICssProperty>()).Add(declaration);
                }
            }

            if (reverts is not null)
            {
                foreach (var declaration in reverts)
                {
                    target.ReplaceDeclaration(RollBack(declaration, context));
                }
            }
        }

        /// <summary>
        /// Finds the declaration that wins without the ones of the origin or the layer that is
        /// reverted, which may be another keyword.
        /// </summary>
        private ICssProperty RollBack(ICssProperty declaration, IBrowsingContext context)
        {
            var name = declaration.Name;
            var candidates = new List<KeyValuePair<Step, ICssProperty>>();

            foreach (var step in _steps)
            {
                if (step.Style.GetProperty(name) is { RawValue: not null } candidate && (candidate.IsImportant || !step.OnlyImportant))
                {
                    candidates.Add(new KeyValuePair<Step, ICssProperty>(step, candidate));
                }
            }

            while (FindWinner(candidates) is { } winner)
            {
                var step = winner.Key;

                if (winner.Value.RawValue is not CssRevertValue keyword)
                {
                    // the priority stays the one of the keyword, e.g., for the animated values
                    return winner.Value.IsImportant == declaration.IsImportant || winner.Value is not CssProperty property ? winner.Value :
                        new CssProperty(name, property.Converter, property.Flags, property.RawValue, declaration.IsImportant);
                }
                else if (ReferenceEquals(keyword, CssRevertValue.Layer))
                {
                    candidates.RemoveAll(m => m.Key.IsSameLayer(step));
                }
                else if (step.IsDefault)
                {
                    break;
                }
                else
                {
                    candidates.RemoveAll(m => !m.Key.IsDefault);
                }
            }

            var unset = context.CreateProperty(name);
            unset.InitValue(CssKeywords.Unset);
            unset.InitImportant(declaration.IsImportant);
            return unset;
        }

        private static KeyValuePair<Step, ICssProperty>? FindWinner(List<KeyValuePair<Step, ICssProperty>> candidates)
        {
            KeyValuePair<Step, ICssProperty>? winner = null;

            foreach (var candidate in candidates)
            {
                if (winner is null || !winner.Value.Value.IsImportant || candidate.Value.IsImportant)
                {
                    winner = candidate;
                }
            }

            return winner;
        }

        private readonly struct Step
        {
            private readonly Object? _tree;
            private readonly Int32 _layerRank;

            public Step(ICssStyleDeclaration style, Object? tree, Boolean isDefault, Int32 layerRank, Boolean onlyImportant)
            {
                Style = style;
                IsDefault = isDefault;
                OnlyImportant = onlyImportant;
                _tree = tree;
                _layerRank = layerRank;
            }

            public ICssStyleDeclaration Style { get; }

            public Boolean IsDefault { get; }

            public Boolean OnlyImportant { get; }

            public Boolean IsSameLayer(Step other) =>
                ReferenceEquals(_tree, other._tree) && IsDefault == other.IsDefault && _layerRank == other._layerRank;
        }
    }
}
