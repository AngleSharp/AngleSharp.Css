namespace AngleSharp.Css.Declarations
{
    using AngleSharp.Css.Dom;
    using System;
    using static ValueConverters;

    static class PageDeclaration
    {
        public static String Name = PropertyNames.Page;

        public static IValueConverter Converter = Or(Auto, CustomNameConverter);

        public static ICssValue InitialValue = InitialValues.PageDecl;

        public static PropertyFlags Flags = PropertyFlags.None;
    }
}
