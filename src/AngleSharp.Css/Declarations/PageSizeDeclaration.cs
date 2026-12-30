namespace AngleSharp.Css.Declarations
{
    using AngleSharp.Css.Converters;
    using AngleSharp.Css.Dom;
    using System;
    using static ValueConverters;

    /// <summary>
    /// The size descriptor of @page (see PageDescriptors).
    /// </summary>
    static class PageSizeDeclaration
    {
        public static String Name = PropertyNames.Size;

        public static IValueConverter Converter = Or(
            Auto,
            NonNegativeLengthConverter.Many(1, 2),
            WithAny(PageSizeConverter, PageOrientationConverter));

        public static ICssValue InitialValue = InitialValues.PageSizeDecl;

        public static PropertyFlags Flags = PropertyFlags.None;
    }
}
