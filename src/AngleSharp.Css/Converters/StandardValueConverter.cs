#nullable disable
namespace AngleSharp.Css.Converters
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Css.Values;
    using AngleSharp.Text;
    using System;

    sealed class StandardValueConverter : IValueConverter
    {
        private readonly ICssValue _defaultValue;
        private readonly Boolean _isWholeValue;

        /// <summary>
        /// Creates the converter for the CSS-wide keywords. The ones rolling back the cascade are
        /// only known if it reads the whole value of a declaration, not just a component of it.
        /// </summary>
        public StandardValueConverter(ICssValue defaultValue, Boolean isWholeValue = false)
        {
            _defaultValue = defaultValue;
            _isWholeValue = isWholeValue;
        }

        public ICssValue Convert(StringSource source)
        {
            var ident = source.ParseIdent();

            if (ident.Isi(CssKeywords.Initial))
            {
                return new CssInitialValue(_defaultValue);
            }
            else if (ident.Isi(CssKeywords.Inherit))
            {
                return CssInheritValue.Instance;
            }
            else if (ident.Isi(CssKeywords.Unset))
            {
                return new CssUnsetValue(_defaultValue);
            }
            else if (ident.Isi(FunctionNames.Var) && source.Current == Symbols.RoundBracketOpen)
            {
                source.SkipCurrentAndSpaces();
                return source.ParseVar();
            }

            return _isWholeValue ? CssRevertValue.From(ident) : null;
        }
    }
}
