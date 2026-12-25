#nullable disable
namespace AngleSharp.Css.Values
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Represents a calc expression with two operands. A chain such as a + b - c nests in the
    /// left operand, once per operator, without any parentheses that would limit its depth, so
    /// whatever walks an expression has to go down the left operands in a loop (see GetChain).
    /// </summary>
    abstract class CssCalcBinaryExpression : ICssCompositeValue
    {
        #region Fields

        private readonly ICssValue _left;
        private readonly ICssValue _right;

        #endregion

        #region ctor

        /// <summary>
        /// Creates a new binary calc expression.
        /// </summary>
        /// <param name="left">The left operand.</param>
        /// <param name="right">The right operand.</param>
        protected CssCalcBinaryExpression(ICssValue left, ICssValue right)
        {
            _left = left;
            _right = right;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the left operand.
        /// </summary>
        public ICssValue Left => _left;

        /// <summary>
        /// Gets the right operand.
        /// </summary>
        public ICssValue Right => _right;

        /// <summary>
        /// Gets the CSS text representation.
        /// </summary>
        public String CssText
        {
            get
            {
                var chain = GetChain();
                var text = StringBuilderPool.Obtain();
                text.Append(chain.Peek()._left.CssText);

                while (chain.Count > 0)
                {
                    var expression = chain.Pop();
                    text.Append(expression.Operator).Append(expression._right.CssText);
                }

                return text.ToPool();
            }
        }

        /// <summary>
        /// Gets the operator with its surrounding spaces.
        /// </summary>
        protected abstract String Operator { get; }

        #endregion

        #region Methods

        ICssValue ICssValue.Compute(ICssComputeContext context)
        {
            var chain = GetChain();
            var result = chain.Peek().ComputeOperand(chain.Peek()._left, context);

            while (chain.Count > 0)
            {
                var expression = chain.Pop();
                result = expression.Combine(result, expression.ComputeOperand(expression._right, context));
            }

            return result;
        }

        Boolean IEquatable<ICssValue>.Equals(ICssValue other) => Object.ReferenceEquals(this, other);

        /// <summary>
        /// Computes a single operand.
        /// </summary>
        protected virtual ICssValue ComputeOperand(ICssValue value, ICssComputeContext context) => value.Compute(context);

        /// <summary>
        /// Combines the computed operands, which are null if they could not be computed.
        /// </summary>
        protected abstract ICssValue Combine(ICssValue left, ICssValue right);

        /// <summary>
        /// Gets this expression and the ones in its left operands, the innermost on top.
        /// </summary>
        private Stack<CssCalcBinaryExpression> GetChain()
        {
            var chain = new Stack<CssCalcBinaryExpression>();

            for (var current = this; current is not null; current = current._left as CssCalcBinaryExpression)
            {
                chain.Push(current);
            }

            return chain;
        }

        #endregion
    }
}
