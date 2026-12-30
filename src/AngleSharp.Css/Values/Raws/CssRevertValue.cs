#nullable disable
namespace AngleSharp.Css.Values
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Text;
    using System;

    /// <summary>
    /// Represents the CSS revert and revert-layer values, which the cascade replaces by the value
    /// of the previous origin or layer (see StyleCascade). Elsewhere they behave as unset.
    /// </summary>
    sealed class CssRevertValue : ICssSpecialValue, ICssComputedValue
    {
        #region Fields

        public static readonly CssRevertValue Origin = new(CssKeywords.Revert);
        public static readonly CssRevertValue Layer = new(CssKeywords.RevertLayer);

        private readonly String _keyword;

        #endregion

        #region ctor

        private CssRevertValue(String keyword)
        {
            _keyword = keyword;
        }

        #endregion

        #region Properties

        public ICssValue Value => null;

        public String CssText => _keyword;

        #endregion

        #region Methods

        /// <summary>
        /// Gets the value for the keyword, or null if it is another one.
        /// </summary>
        public static CssRevertValue From(String keyword) =>
            keyword.Isi(CssKeywords.Revert) ? Origin : keyword.Isi(CssKeywords.RevertLayer) ? Layer : null;

        Boolean ICssComputedValue.IsComputed => true;

        ICssValue ICssValue.Compute(ICssComputeContext context) => this;

        Boolean IEquatable<ICssValue>.Equals(ICssValue other) => Object.ReferenceEquals(this, other);

        #endregion
    }
}
