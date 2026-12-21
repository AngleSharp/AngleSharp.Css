#nullable disable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Dom;
    using System;

    internal class ReferencedNestedSelector : ISelector
    {
        private readonly ISelector _referenced;

        public ReferencedNestedSelector(ISelector referenced)
        {
            _referenced = referenced;
        }

        public String Text => "&";

        /// <summary>
        /// Gets the selector of the rule the reference is nested in.
        /// </summary>
        public ISelector Referenced => _referenced;

        public Priority Specificity => _referenced.Specificity;

        public void Accept(ISelectorVisitor visitor)
        {
            // Right now we have nothing here.
        }

        public Boolean Match(IElement element, IElement scope)
        {
            return _referenced.Match(element, scope);
        }
    }
}
