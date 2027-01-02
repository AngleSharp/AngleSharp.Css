namespace AngleSharp.Css.Declarations
{
    using AngleSharp.Css.Dom;
    using System;
    using static ValueConverters;

    /// <summary>
    /// The bleed descriptor of @page (see PageDescriptors).
    /// </summary>
    static class PageBleedDeclaration
    {
        public static String Name = PropertyNames.Bleed;

        public static IValueConverter Converter = Or(Auto, AbsoluteOrRelativeLengthConverter);

        public static ICssValue InitialValue = InitialValues.PageBleedDecl;

        public static PropertyFlags Flags = PropertyFlags.None;
    }
}
