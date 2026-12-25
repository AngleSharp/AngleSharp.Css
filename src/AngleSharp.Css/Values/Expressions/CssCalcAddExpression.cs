#nullable disable
namespace AngleSharp.Css.Values
{
    using AngleSharp.Css.Dom;
    using System;

    /// <summary>
    /// Represents a calc add expression, i.e., a + b.
    /// </summary>
    sealed class CssCalcAddExpression : CssCalcBinaryExpression
    {
        #region ctor

        /// <summary>
        /// Creates a new calc add expression.
        /// </summary>
        /// <param name="left">The left operand.</param>
        /// <param name="right">The right operand.</param>
        public CssCalcAddExpression(ICssValue left, ICssValue right)
            : base(left, right)
        {
        }

        #endregion

        #region Properties

        /// <inheritdoc />
        protected override String Operator => " + ";

        #endregion

        #region Methods

        /// <inheritdoc />
        protected override ICssValue Combine(ICssValue left, ICssValue right)
        {
            if (left is ICssMetricValue x && right is ICssMetricValue y && x.UnitString == y.UnitString)
            {
                var result = x.Value + y.Value;
                return x.WithValue(result);
            }

            // The operands cannot be combined yet, e.g., a percentage of an unknown box with a length.
            return left is null || right is null ? null : new CssCalcAddExpression(left, right);
        }

        #endregion
    }
}
