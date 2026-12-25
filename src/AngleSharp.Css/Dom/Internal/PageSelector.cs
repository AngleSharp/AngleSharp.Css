#nullable enable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using AngleSharp.Text;
    using System;

    /// <summary>
    /// The selector of an @page rule (CSS Paged Media 3, 4.1), e.g. toc:first, :left. It selects
    /// pages, so it never matches an element.
    /// </summary>
    sealed class PageSelector : ISelector
    {
        private PageSelector(String text, Priority specificity)
        {
            Text = text;
            Specificity = specificity;
        }

        public String Text { get; }

        /// <summary>
        /// Gets the specificity: the page name counts most, followed by :first and :blank, and
        /// then :left and :right. In a list it is the highest one.
        /// </summary>
        public Priority Specificity { get; }

        public void Accept(ISelectorVisitor visitor)
        {
            // Right now we have nothing here.
        }

        public Boolean Match(IElement element, IElement? scope) => false;

        /// <summary>
        /// Parses a list of page selectors.
        /// </summary>
        /// <returns>The selector, or null if it is invalid.</returns>
        public static PageSelector? Parse(String text)
        {
            var source = new StringSource(text);
            var result = StringBuilderPool.Obtain();
            var specificity = Priority.Zero;
            var isValid = true;
            source.SkipSpacesAndComments();

            while (isValid)
            {
                var name = source.ParseCustomIdent() ?? source.ParseIdent();
                var isEmpty = name is null;
                var major = 0;
                var minor = 0;

                if (name is not null)
                {
                    result.Append(CssHelpers.Escape(name));
                }

                // no white space is allowed in between
                while (source.Current == Symbols.Colon)
                {
                    source.Next();
                    var pseudo = source.ParseIdent()?.ToLowerInvariant();

                    switch (pseudo)
                    {
                        case "first":
                        case "blank":
                            major++;
                            break;
                        case "left":
                        case "right":
                            minor++;
                            break;
                        default:
                            isValid = false;
                            break;
                    }

                    if (!isValid)
                    {
                        break;
                    }

                    result.Append(Symbols.Colon).Append(pseudo);
                    isEmpty = false;
                }

                isValid = isValid && !isEmpty;

                var current = new Priority(0, name is null ? (Byte)0 : (Byte)1, (Byte)Math.Min(major, Byte.MaxValue), (Byte)Math.Min(minor, Byte.MaxValue));

                if (current > specificity)
                {
                    specificity = current;
                }

                source.SkipSpacesAndComments();

                if (source.IsDone)
                {
                    break;
                }

                if (source.Current != Symbols.Comma)
                {
                    isValid = false;
                    break;
                }

                source.SkipCurrentAndSpaces();
                result.Append(", ");
            }

            var selector = result.ToPool();
            return isValid ? new PageSelector(selector, specificity) : null;
        }

        /// <summary>
        /// Checks if there is no selector, i.e., the rule applies to all pages.
        /// </summary>
        public static Boolean IsEmpty(String? text)
        {
            if (text is null || text.Length == 0)
            {
                return true;
            }

            var source = new StringSource(text);
            source.SkipSpacesAndComments();
            return source.IsDone;
        }
    }
}
