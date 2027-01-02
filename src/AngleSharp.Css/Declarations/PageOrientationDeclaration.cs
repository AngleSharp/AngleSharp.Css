namespace AngleSharp.Css.Declarations
{
    using AngleSharp.Css.Dom;
    using System;
    using static ValueConverters;

    /// <summary>
    /// The page-orientation descriptor of @page (see PageDescriptors).
    /// </summary>
    static class PageOrientationDeclaration
    {
        public static String Name = PropertyNames.PageOrientation;

        public static IValueConverter Converter = OneOf(CssKeywords.Upright, CssKeywords.RotateLeft, CssKeywords.RotateRight);

        public static ICssValue InitialValue = InitialValues.PageOrientationDecl;

        public static PropertyFlags Flags = PropertyFlags.None;
    }
}
