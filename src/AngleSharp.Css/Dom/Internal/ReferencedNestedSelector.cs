#nullable disable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Dom;
    using System;

    internal class ReferencedNestedSelector : ISelector
    {
        private readonly ISelector _referenced;
        private readonly Priority _specificity;
        private readonly Boolean _isNested;

        /// <summary>
        /// Creates the reference to the selector of the parent rule, which may hold such
        /// references itself.
        /// </summary>
        public ReferencedNestedSelector(ISelector referenced, Boolean isNested)
        {
            _referenced = referenced;
            _isNested = isNested;
            // asked for on demand, each level would ask all references of the one above again
            _specificity = referenced.Specificity;
        }

        public String Text => "&";

        /// <summary>
        /// Gets the selector of the rule the reference is nested in.
        /// </summary>
        public ISelector Referenced => _referenced;

        public Priority Specificity => _specificity;

        public void Accept(ISelectorVisitor visitor)
        {
            // Right now we have nothing here.
        }

        public Boolean Match(IElement element, IElement scope)
        {
            if (!_isNested)
            {
                return _referenced.Match(element, scope);
            }

            using (NestedMatches.Begin())
            {
                if (!NestedMatches.TryGet(_referenced, element, scope, out var matches, out _))
                {
                    matches = _referenced.Match(element, scope);
                    NestedMatches.Set(_referenced, element, scope, matches, Priority.Zero);
                }

                return matches;
            }
        }
    }
}
