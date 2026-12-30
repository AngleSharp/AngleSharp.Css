namespace AngleSharp.Css.Declarations
{
    using AngleSharp.Css.Dom;
    using System;
    using static ValueConverters;

    /// <summary>
    /// The marks descriptor of @page (see PageDescriptors).
    /// </summary>
    static class PageMarksDeclaration
    {
        public static String Name = PropertyNames.Marks;

        public static IValueConverter Converter = Or(None, WithAny(OneOf(CssKeywords.Crop), OneOf(CssKeywords.Cross)));

        public static ICssValue InitialValue = InitialValues.PageMarksDecl;

        public static PropertyFlags Flags = PropertyFlags.None;
    }
}
