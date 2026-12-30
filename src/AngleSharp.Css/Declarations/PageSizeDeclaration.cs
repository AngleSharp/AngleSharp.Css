namespace AngleSharp.Css.Declarations
{
    using AngleSharp.Css.Converters;
    using AngleSharp.Css.Dom;
    using System;
    using static ValueConverters;

    /// <summary>
    /// The size descriptor of @page. It is no property, i.e., it is not registered in the
    /// declaration factory, and unknown in all other rules.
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

        public static readonly DeclarationInfo Info = new(Name, Converter, Flags, InitialValue);
    }
}
