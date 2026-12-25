#nullable disable
namespace AngleSharp.Css.Declarations
{
    using AngleSharp.Css.Converters;
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Css.Values;
    using AngleSharp.Text;
    using System;
    using static ValueConverters;

    static class FontSynthesisDeclaration
    {
        public static String Name = PropertyNames.FontSynthesis;

        public static String[] Longhands = new[]
        {
            PropertyNames.FontSynthesisWeight,
            PropertyNames.FontSynthesisStyle,
            PropertyNames.FontSynthesisSmallCaps,
        };

        public static IValueConverter Converter = new FontSynthesisAggregator();

        public static ICssValue InitialValue = null;

        public static PropertyFlags Flags = PropertyFlags.Shorthand | PropertyFlags.Inherited;

        // A keyword in the shorthand sets its longhand to auto, a missing one to none.
        sealed class FontSynthesisAggregator : IValueAggregator, IValueConverter
        {
            private static readonly ICssValue auto = new CssConstantValue<String>(CssKeywords.Auto, CssKeywords.Auto);
            private static readonly ICssValue none = new CssConstantValue<String>(CssKeywords.None, CssKeywords.None);
            private static readonly String[] keywords = new[] { CssKeywords.Weight, CssKeywords.Style, CssKeywords.SmallCaps };

            public ICssValue Convert(StringSource source)
            {
                var value = FontSynthesisConverter.Convert(source);

                // at least one of the keywords is required
                if (value is CssTupleValue tuple && Array.TrueForAll(tuple.Items, item => item == null))
                {
                    return null;
                }

                return value;
            }

            public ICssValue Merge(ICssValue[] values)
            {
                var items = new ICssValue[keywords.Length];
                var hasKeyword = false;

                for (var i = 0; i < items.Length; i++)
                {
                    var text = values[i]?.CssText;

                    if (text == CssKeywords.Auto)
                    {
                        items[i] = new CssConstantValue<String>(keywords[i], keywords[i]);
                        hasKeyword = true;
                    }
                    else if (text != CssKeywords.None)
                    {
                        // missing, or not expressible in the shorthand (e.g., inherit)
                        return null;
                    }
                }

                return hasKeyword ? new CssTupleValue(items) : none;
            }

            public ICssValue[] Split(ICssValue value)
            {
                if (value is CssTupleValue tuple && tuple.Items.Length == keywords.Length)
                {
                    return Array.ConvertAll(tuple.Items, item => item != null ? auto : none);
                }

                return new[] { none, none, none };
            }
        }
    }
}
