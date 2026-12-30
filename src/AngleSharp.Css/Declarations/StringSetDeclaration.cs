namespace AngleSharp.Css.Declarations
{
    using AngleSharp.Css.Converters;
    using AngleSharp.Css.Dom;
    using System;
    using static ValueConverters;

    static class StringSetDeclaration
    {
        public static String Name = PropertyNames.StringSet;

        public static IValueConverter Converter = Or(
            None,
            WithOrder(CustomNameConverter, ContentListConverter).FromList());

        public static ICssValue InitialValue = InitialValues.StringSetDecl;

        public static PropertyFlags Flags = PropertyFlags.None;
    }
}
