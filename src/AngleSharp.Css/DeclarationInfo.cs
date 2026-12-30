#nullable enable
namespace AngleSharp.Css
{
    using AngleSharp.Css.Converters;
    using AngleSharp.Css.Dom;
    using System;
    using System.Threading;
    using static ValueConverters;

    /// <summary>
    /// A collection of useful information regarding a CSS declaration.
    /// </summary>
    public class DeclarationInfo
    {
        /// <summary>
        /// Constructs a new declaration info.
        /// </summary>
        /// <param name="name">The name of the declaration.</param>
        /// <param name="converter">The value converter.</param>
        /// <param name="flags">The property flags.</param>
        /// <param name="initialValue">The initial value, if any.</param>
        /// <param name="shorthands">The names of the associated shorthand declarations, if any.</param>
        /// <param name="longhands">The names of the associated longhand declarations, if any.</param>
        public DeclarationInfo(String name, IValueConverter converter, PropertyFlags flags = PropertyFlags.None, ICssValue? initialValue = null, String[]? shorthands = null, String[]? longhands = null)
        {
            Name = name;
            Converter = initialValue is not null || longhands?.Length > 0 ? Or(new StandardValueConverter(initialValue, isWholeValue: true), converter) : converter;

            if (converter is BoxRelativeValueConverter && Converter != converter)
            {
                // The marker needs to stay visible to the computation of the values.
                Converter = Converter.BoxRelative();
            }

            Aggregator = converter as IValueAggregator;
            Flags = flags;
            InitialValue = initialValue;
            Shorthands = shorthands ?? Array.Empty<String>();
            Longhands = longhands ?? Array.Empty<String>();
        }

        /// <summary>
        /// Gets the declaration name.
        /// </summary>
        public String Name { get; }

        /// <summary>
        /// Gets the initial value of the declaration, if any.
        /// </summary>
        public ICssValue? InitialValue { get; }

        /// <summary>
        /// Gets the associated value converter.
        /// </summary>
        public IValueConverter Converter { get; }

        /// <summary>
        /// Gets the value aggregator, if any.
        /// </summary>
        public IValueAggregator? Aggregator { get; }

        /// <summary>
        /// Gets the flags of the declaration.
        /// </summary>
        public PropertyFlags Flags { get; }

        /// <summary>
        /// Gets the names of related shorthand declarations.
        /// </summary>
        public String[] Shorthands { get; }

        /// <summary>
        /// Gets the names of related required longhand declarations.
        /// </summary>
        public String[] Longhands { get; }

        // the initial value as the converter reads it from its text (see ConvertInitialValue)
        private ICssValue? _convertedInitialValue;
        private Boolean _hasConvertedInitialValue;

        /// <summary>
        /// Gets the initial value as the given converter reads its text, which is what a
        /// declaration computing to its initial value gets. Values are immutable, hence the one
        /// of the converter of the declaration is converted once instead of for every element.
        /// </summary>
        internal ICssValue? ConvertInitialValue(IValueConverter converter)
        {
            var initial = InitialValue;

            if (initial is null)
            {
                return null;
            }
            else if (!ReferenceEquals(converter, Converter))
            {
                return converter.Convert(initial.CssText);
            }
            else if (!Volatile.Read(ref _hasConvertedInitialValue))
            {
                // a race converts it twice, with equal results
                _convertedInitialValue = converter.Convert(initial.CssText);
                Volatile.Write(ref _hasConvertedInitialValue, true);
            }

            return _convertedInitialValue;
        }
    }
}
