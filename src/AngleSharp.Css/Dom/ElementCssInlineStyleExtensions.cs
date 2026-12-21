#nullable disable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Attributes;
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Used to mark elements that may have inline style,
    /// usually set and defined over an attribute.
    /// </summary>
    [DomExposed("HTMLElement")]
    [DomExposed("SVGElement")]
    public static class ElementCssInlineStyleExtensions
    {
        private static readonly ConditionalWeakTable<IElement, ICssStyleDeclaration> _styles = new();

        /// <summary>
        /// Gets the style declaration of an element.
        /// </summary>
        [DomName("style")]
        [DomAccessor(Accessors.Getter)]
        public static ICssStyleDeclaration GetStyle(this IElement element) => _styles.GetValue(element, CreateStyle);

        /// <summary>
        /// Sets the style declaration of an element.
        /// </summary>
        [DomName("style")]
        [DomAccessor(Accessors.Setter)]
        public static void SetStyle(this IElement element, String value) => element.SetAttribute(AttributeNames.Style, value);

        /// <summary>
        /// Gets the style declaration of an element for the cascade: null if the element has
        /// none yet and no style attribute, i.e., nothing to declare, which spares creating
        /// (and remembering) an empty declaration for every element that is styled.
        /// </summary>
        internal static ICssStyleDeclaration GetStyleIfDeclared(this IElement element) =>
            _styles.TryGetValue(element, out var style) ? style :
            element.HasAttribute(AttributeNames.Style) ? element.GetStyle() : null;

        internal static void UpdateStyle(this IElement element, String value) => element.GetStyle()?.Update(value);

        private static ICssStyleDeclaration CreateStyle(IElement element) => CreateStyle(element, null);

        private static ICssStyleDeclaration CreateStyle(IElement element, String source)
        {
            var document = element.Owner;
            var context = document.Context;
            var parser = context?.GetService<ICssParser>();

            // Seems to be run from a context with CSS
            if (parser != null)
            {
                var style = new CssStyleDeclaration(context) { Host = element };
                style.Update(source ?? element.GetAttribute(AttributeNames.Style));
                style.Changed += value => element.SetAttribute(AttributeNames.Style, value);
                return style;
            }

            return null;
        }
    }
}
