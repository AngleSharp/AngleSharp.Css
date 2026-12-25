#nullable disable
namespace AngleSharp.Css
{
    using AngleSharp.Common;
    using AngleSharp.Css.Values;
    using AngleSharp.Text;
    using System;
    using System.Globalization;

    /// <summary>
    /// Convenient CSS-driven extensions for strings.
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Serializes the string to a CSS color.
        /// </summary>
        /// <param name="value">The value to serialize.</param>
        /// <returns>The CSS color representation.</returns>
        public static String CssColor(this String value)
        {
            if (CssColorValue.TryFromHex(value, out var color))
            {
                return color.CssText;
            }

            return value;
        }

        /// <summary>
        /// Parses the integer according to the rules.
        /// </summary>
        /// <param name="value">The string to parse.</param>
        /// <param name="result">The result of parsing the string.</param>
        /// <returns>The indicator if the string was indeed an integer.</returns>
        public static Boolean CssInteger(this String value, out Int32 result)
        {
            return Int32.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
        }

        /// <summary>
        /// Parses the number according to the rules.
        /// </summary>
        /// <param name="value">The string to parse.</param>
        /// <param name="result">The result of parsing the string.</param>
        /// <returns>The indicator if the string was indeed a number.</returns>
        public static Boolean CssNumber(this String value, out Double result)
        {
            return Double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }

        /// <summary>
        /// Splits the string in a numeric value (result) and a unit. Returns
        /// null if the provided string is ill-formatted.
        /// </summary>
        /// <param name="value">The value to split.</param>
        /// <param name="result">The returned numeric value.</param>
        /// <returns>The provided CSS unit or null.</returns>
        public static String CssUnit(this String value, out Double result)
        {
            if (!String.IsNullOrEmpty(value))
            {
                var firstLetter = value.Length;

                while (!value[firstLetter - 1].IsDigit() && --firstLetter > 0)
                {
                    // Intentional empty.
                }

                if (firstLetter > 0 && value.Substring(0, firstLetter).CssNumber(out result))
                {
                    return value.Substring(firstLetter);
                }
            }

            result = default;
            return null;
        }

        /// <summary>
        /// Serializes the string to a CSS url.
        /// </summary>
        /// <param name="value">The value to serialize.</param>
        /// <returns>The CSS url representation.</returns>
        public static String CssUrl(this String value)
        {
            var argument = value.CssString();
            return Keywords.Url.CssFunction(argument);
        }

        /// <summary>
        /// Converts to lowercase, returning the original string if it is already lowercase.
        /// Avoids allocation for the common case of already-lowercase CSS identifiers.
        /// </summary>
        internal static String ToLowerFast(this String value)
        {
            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];

                if (c >= 'A' && c <= 'Z')
                {
                    return value.ToLowerInvariant();
                }
            }

            return value;
        }

        /// <summary>
        /// Converts only the ASCII letters to lowercase, as required for matching units. In contrast to
        /// ToLowerFast other characters are kept, e.g., the Kelvin sign does not become a k.
        /// Returns the original string if there is nothing to convert.
        /// https://www.w3.org/TR/css-values-4/#css-ascii-case-insensitive
        /// </summary>
        internal static String ToAsciiLower(this String value)
        {
            for (var i = 0; i < value.Length; i++)
            {
                if (value[i] is >= 'A' and <= 'Z')
                {
                    var chars = value.ToCharArray();

                    for (; i < chars.Length; i++)
                    {
                        if (chars[i] is >= 'A' and <= 'Z')
                        {
                            chars[i] = (Char)(chars[i] | 0x20);
                        }
                    }

                    return new String(chars);
                }
            }

            return value;
        }
    }
}
