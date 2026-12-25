#nullable enable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Dom;
    using System;

    /// <summary>
    /// The selector of the declarations in a group rule nested in a style rule, or after a rule
    /// nested in one (CSS Nesting 1, the nested declarations rule): it matches what the style rule
    /// matches, including the style rules it is nested in, with the same specificity. In a @scope
    /// rule it matches the root of the scope, with no specificity.
    /// </summary>
    internal sealed class NestedDeclarationsSelector : ISelector
    {
        private readonly CssStyleRule _holder;

        /// <summary>
        /// Creates the selector for the rule with the declarations.
        /// </summary>
        public NestedDeclarationsSelector(CssStyleRule holder)
        {
            _holder = holder;
        }

        public String Text => "&";

        /// <summary>
        /// Gets the rule the declarations are nested in, if any.
        /// </summary>
        public CssStyleRule? Rule => _holder.GetNestingParent();

        public Priority Specificity => Rule?.ReferenceSpecificity ?? Priority.Zero;

        public void Accept(ISelectorVisitor visitor)
        {
        }

        public Boolean Match(IElement element, IElement? scope) => Rule is { } rule ?
            rule.TryMatch(element, scope, out _) :
            _holder.GetScopeRule() is not null && element == scope;
    }
}
