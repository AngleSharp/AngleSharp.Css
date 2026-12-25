#nullable disable
namespace AngleSharp.Css.Declarations
{
    using AngleSharp.Css.Converters;
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Text;
    using System;
    using static ValueConverters;

    static class ListStyleDeclaration
    {
        public static String Name = PropertyNames.ListStyle;

        public static IValueConverter Converter = AggregateTuple(
            WithAny(
                new ListStyleTypeConverter().Option(InitialValues.ListStyleTypeDecl),
                ListPositionConverter.Option(InitialValues.ListStylePositionDecl),
                OptionalImageSourceConverter.Option(InitialValues.ListStyleImageDecl)));

        public static ICssValue InitialValue = null;

        public static PropertyFlags Flags = PropertyFlags.Inherited | PropertyFlags.Shorthand;

        public static String[] Longhands = new[]
        {
            PropertyNames.ListStyleType,
            PropertyNames.ListStylePosition,
            PropertyNames.ListStyleImage,
        };

        /// <summary>
        /// The type may be any identifier, but in the shorthand the ones of the position are not
        /// meant, and neither is the name of a function, e.g. of url().
        /// </summary>
        sealed class ListStyleTypeConverter : IValueConverter
        {
            public ICssValue Convert(StringSource source)
            {
                var pos = source.Index;
                var isPosition = ListPositionConverter.Convert(source) is not null;
                source.BackTo(pos);
                var value = isPosition ? null : ListStyleConverter.Convert(source);

                if (value is null || source.Current == Symbols.RoundBracketOpen)
                {
                    source.BackTo(pos);
                    return null;
                }

                return value;
            }
        }
    }
}
