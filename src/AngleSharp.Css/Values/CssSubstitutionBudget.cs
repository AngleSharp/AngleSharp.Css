namespace AngleSharp.Css.Values
{
    using AngleSharp.Css.Dom;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Limits what the substitution of custom properties may produce for an element: a few
    /// declarations can refer to the same long value over and over again, e.g., one per property.
    /// Short texts are free, so ordinary declarations are neither affected by the limit nor by
    /// others exceeding it.
    /// </summary>
    sealed class CssSubstitutionBudget
    {
        // Bound expansion of small, exponentially growing variable definitions.
        internal const Int32 MaxLength = 1024 * 1024;

        // The same for all the declarations of an element together.
        internal const Int32 MaxTotalLength = 4 * MaxLength;

        // Shorter texts are free for the properties: even one for each of them is little to parse.
        // There can be any number of custom properties, so all of their texts count.
        internal const Int32 DefaultFreeLength = 4096;

        private readonly Int32 _freeLength;
        private Int32 _remaining = MaxTotalLength;
        private Dictionary<String, String>? _texts;
        private Dictionary<CssVariableValue, String?>? _results;

        public CssSubstitutionBudget(Int32 freeLength = DefaultFreeLength)
        {
            _freeLength = freeLength;
        }

        /// <summary>
        /// Gets the length the next text may have.
        /// </summary>
        public Int32 Limit => Math.Min(MaxLength, Math.Max(_freeLength, _remaining));

        /// <summary>
        /// Counts what has been written, even if it was dropped as it got too long.
        /// </summary>
        public void Spend(Int32 length)
        {
            if (length > _freeLength)
            {
                _remaining = Math.Max(0, _remaining - length);
            }
        }

        /// <summary>
        /// Gets the text of the value of a custom property, which a typed value (of a registered
        /// property) serializes each time.
        /// </summary>
        public String GetText(String name, ICssValue value)
        {
            if (value is CssAnyValue any)
            {
                return any.CssText;
            }

            if (_texts is null || !_texts.TryGetValue(name, out var text))
            {
                text = value.CssText;

                if (text.Length > DefaultFreeLength)
                {
                    (_texts ??= new Dictionary<String, String>(StringComparer.Ordinal))[name] = text;
                }
            }

            return text;
        }

        /// <summary>
        /// Substitutes the value once: the longhands of a shorthand share its value.
        /// </summary>
        public String? Substitute(CssVariableValue value, Func<String, ICssValue?> resolve)
        {
            if (_results is not null && _results.TryGetValue(value, out var known))
            {
                return known;
            }

            var before = _remaining;
            var limit = Limit;
            var result = value.Substitute(resolve, this);

            // also a failure, if it was not for free or may be due to the budget
            if (before != _remaining || limit < MaxLength)
            {
                (_results ??= new Dictionary<CssVariableValue, String?>())[value] = result;
            }

            return result;
        }
    }
}
