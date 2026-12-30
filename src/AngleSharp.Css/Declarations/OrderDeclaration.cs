#nullable disable
namespace AngleSharp.Css.Declarations
{
    using AngleSharp.Css.Converters;
    using AngleSharp.Css.Dom;
    using System;
    using static ValueConverters;

    static class OrderDeclaration
    {
        public static String Name = PropertyNames.Order;

        public static IValueConverter Converter = Or(IntegerConverter, new StandardValueConverter(InitialValues.OrderDecl, isWholeValue: true));

        public static ICssValue InitialValue = null;

        public static PropertyFlags Flags = PropertyFlags.None;
    }
}
