#nullable disable
namespace AngleSharp.Css.Values
{
    using AngleSharp.Css.Dom;
    using System;

    /// <summary>
    /// Represents a calc multiplication expression, i.e., a * b.
    /// </summary>
    sealed class CssCalcMulExpression : CssCalcBinaryExpression
    {
        #region ctor

        /// <summary>
        /// Creates a new calc multiplication expression.
        /// </summary>
        /// <param name="left">The left operand.</param>
        /// <param name="right">The right operand.</param>
        public CssCalcMulExpression(ICssValue left, ICssValue right)
            : base(left, right)
        {
        }

        #endregion

        #region Properties

        /// <inheritdoc />
        protected override String Operator => " * ";

        #endregion

        #region Methods

        /// <inheritdoc />
        protected override ICssValue Combine(ICssValue left, ICssValue right)
        {
            if (left is ICssMetricValue x && right is ICssMetricValue y && x.UnitString == y.UnitString)
            {
                var result = x.Value * y.Value;
                return x.WithValue(result);
            }

            if (left is ICssMetricValue unitlessLeft && right is ICssMetricValue unitRight && unitlessLeft.UnitString.Length == 0)
            {
                return unitRight.WithValue(unitlessLeft.Value * unitRight.Value);
            }

            if (left is ICssMetricValue unitLeft && right is ICssMetricValue unitlessRight && unitlessRight.UnitString.Length == 0)
            {
                return unitLeft.WithValue(unitLeft.Value * unitlessRight.Value);
            }

            // The operands cannot be combined yet, e.g., a percentage of an unknown box with a length.
            return left is null || right is null ? null : new CssCalcMulExpression(left, right);
        }

        protected override ICssValue ComputeOperand(ICssValue value, ICssComputeContext context)
        {
            return value is CssLengthValue length && length.Type == CssLengthValue.Unit.None ? value : value.Compute(context);
        }

        #endregion
    }
}
