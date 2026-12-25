#nullable disable
namespace AngleSharp.Css.Values
{
    using AngleSharp.Css.Dom;
    using System;

    /// <summary>
    /// Represents a calc division expression, i.e., a / b.
    /// </summary>
    sealed class CssCalcDivExpression : CssCalcBinaryExpression
    {
        #region ctor

        /// <summary>
        /// Creates a new calc division expression.
        /// </summary>
        /// <param name="left">The left operand.</param>
        /// <param name="right">The right operand.</param>
        public CssCalcDivExpression(ICssValue left, ICssValue right)
            : base(left, right)
        {
        }

        #endregion

        #region Properties

        /// <inheritdoc />
        protected override String Operator => " / ";

        #endregion

        #region Methods

        /// <inheritdoc />
        protected override ICssValue Combine(ICssValue left, ICssValue right)
        {
            if (left is ICssMetricValue x && right is ICssMetricValue y)
            {
                // Dividing by a plain number scales the left operand, keeping its unit.
                if (y.UnitString.Length == 0)
                {
                    return x.WithValue(x.Value / y.Value);
                }

                // Dividing two values sharing a unit cancels the unit out, i.e. the
                // result is a plain number (calc(40px / 20px) is 2, not 2px).
                if (x.UnitString == y.UnitString)
                {
                    return new CssLengthValue(x.Value / y.Value, CssLengthValue.Unit.None);
                }
            }

            // The operands cannot be combined yet, e.g., a percentage of an unknown box with a length.
            return left is null || right is null ? null : new CssCalcDivExpression(left, right);
        }

        protected override ICssValue ComputeOperand(ICssValue value, ICssComputeContext context)
        {
            return value is CssLengthValue length && length.Type == CssLengthValue.Unit.None ? value : value.Compute(context);
        }

        #endregion
    }
}
