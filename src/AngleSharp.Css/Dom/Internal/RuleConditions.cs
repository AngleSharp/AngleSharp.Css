#nullable enable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Dom;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// The @container and @starting-style rules a style rule is in: unlike other conditions
    /// theirs depend on the element that is matched.
    /// </summary>
    sealed class RuleCondition
    {
        private readonly ICssGroupingRule _rule;
        private readonly RuleCondition? _outer;

        public RuleCondition(ICssGroupingRule rule, RuleCondition? outer)
        {
            _rule = rule;
            _outer = outer;
        }

        public Boolean Applies(RuleConditions conditions)
        {
            for (var condition = this; condition is not null; condition = condition._outer)
            {
                if (!conditions.Applies(condition._rule))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>
    /// Evaluates the @container and @starting-style rules for an element.
    /// </summary>
    sealed class RuleConditions
    {
        private readonly IElement _element;
        private readonly StyleCollection _styles;
        private readonly Func<ContainerScope?>? _getParent;
        private Dictionary<ICssGroupingRule, Boolean>? _results;
        private ContainerScope? _parent;
        private Boolean _hasParent;

        /// <param name="element">The element whose style is computed.</param>
        /// <param name="styles">The styles with the rules.</param>
        /// <param name="getParent">Gets the parent of the element, if it is known with its computed style.</param>
        public RuleConditions(IElement element, StyleCollection styles, Func<ContainerScope?>? getParent = null)
        {
            _element = element;
            _styles = styles;
            _getParent = getParent;
        }

        /// <summary>
        /// Gets or sets if the rules in @starting-style apply.
        /// </summary>
        public Boolean IsStarting { get; set; }

        /// <summary>
        /// Gets or sets if one of the rules in @starting-style matched.
        /// </summary>
        public Boolean HasStarting { get; set; }

        /// <summary>
        /// Gets or sets if the ancestors have no computed style yet: the first container that is
        /// asked for makes the result useless (see WasDeferred).
        /// </summary>
        public Boolean IsDeferring { get; set; }

        /// <summary>
        /// Gets if the matches have to be determined again once the ancestors are computed.
        /// </summary>
        public Boolean WasDeferred { get; private set; }

        /// <summary>
        /// Gets the conditions for the same element and the rules of another collection.
        /// </summary>
        public RuleConditions For(StyleCollection styles) => new(_element, styles, GetParent) { IsStarting = IsStarting };

        public Boolean Applies(ICssGroupingRule rule)
        {
            if (rule is not CssContainerRule container)
            {
                return rule is ICssStartingStyleRule && IsStarting;
            }
            else if (IsDeferring)
            {
                WasDeferred = true;
                return false;
            }

            // each of the rules nested in there may ask
            if (_results is null || !_results.TryGetValue(rule, out var result))
            {
                result = Evaluate(container);
                (_results ??= new Dictionary<ICssGroupingRule, Boolean>())[rule] = result;
            }

            return result;
        }

        private Boolean Evaluate(CssContainerRule rule)
        {
            var condition = rule.Condition;

            if (condition is null && rule.ContainerQuery.Length > 0)
            {
                // the syntax is not valid
                return false;
            }

            var container = GetParent()?.FindContainer(rule.ContainerName, condition?.RequiredAxes ?? ContainerCondition.Axes.None);
            return container is not null && (condition is null || condition.Evaluate(container) == true);
        }

        private ContainerScope? GetParent()
        {
            if (!_hasParent)
            {
                _parent = _getParent is not null ? _getParent() : StyleCollectionExtensions.ComputeParentScope(_element, _styles);
                _hasParent = true;
            }

            return _parent;
        }
    }
}
