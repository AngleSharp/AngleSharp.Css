#nullable disable
namespace AngleSharp.Css.Values
{
    using AngleSharp.Css.Dom;
    using System;

    /// <summary>
    /// Represents a time value.
    /// </summary>
    public readonly struct CssTimeValue : IEquatable<CssTimeValue>, IComparable<CssTimeValue>, ICssMetricValue
    {
        #region Basic times

        /// <summary>
        /// Gets the zero time.
        /// </summary>
        public static readonly CssTimeValue Zero = new(0.0, Unit.Ms);

        #endregion

        #region Fields

        private readonly Double _value;
        private readonly Unit _unit;

        #endregion

        #region ctor

        /// <summary>
        /// Creates a new time value.
        /// </summary>
        /// <param name="value">The value of the time in ms.</param>
        public CssTimeValue(Double value)
            : this(value, Unit.Ms)
        {
        }

        /// <summary>
        /// Creates a new time value.
        /// </summary>
        /// <param name="value">The value of the time.</param>
        /// <param name="unit">The unit of the time.</param>
        public CssTimeValue(Double value, Unit unit)
        {
            _value = value;
            _unit = unit;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the CSS text representation.
        /// </summary>
        public String CssText => String.Concat(_value.CssStringify(), UnitString);

        /// <summary>
        /// Gets the value of time.
        /// </summary>
        public Double Value => _value;

        /// <summary>
        /// Gets the type of the length.
        /// </summary>
        public Unit Type => _unit;

        /// <summary>
        /// Gets the representation of the unit as a string.
        /// </summary>
        public String UnitString
        {
            get
            {
                return _unit switch
                {
                    Unit.Ms => UnitNames.Ms,
                    Unit.S => UnitNames.S,
                    _ => String.Empty,
                };
            }
        }

        #endregion

        #region Comparison

        /// <summary>
        /// Compares the magnitude of two times.
        /// </summary>
        public static Boolean operator >=(CssTimeValue a, CssTimeValue b)
        {
            var result = a.CompareTo(b);
            return result == 0 || result == 1;
        }

        /// <summary>
        /// Compares the magnitude of two times.
        /// </summary>
        public static Boolean operator >(CssTimeValue a, CssTimeValue b) => a.CompareTo(b) == 1;

        /// <summary>
        /// Compares the magnitude of two times.
        /// </summary>
        public static Boolean operator <=(CssTimeValue a, CssTimeValue b)
        {
            var result = a.CompareTo(b);
            return result == 0 || result == -1;
        }

        /// <summary>
        /// Compares the magnitude of two times.
        /// </summary>
        public static Boolean operator <(CssTimeValue a, CssTimeValue b) => a.CompareTo(b) == -1;

        /// <summary>
        /// Compares the current time against the given one.
        /// </summary>
        /// <param name="other">The time to compare to.</param>
        /// <returns>The result of the comparison.</returns>
        public Int32 CompareTo(CssTimeValue other) => ToMilliseconds().CompareTo(other.ToMilliseconds());

        #endregion

        #region Methods

        ICssValue ICssValue.Compute(ICssComputeContext context)
        {
            if (_unit != Unit.Ms && _value != 0.0)
            {
                var ms = ToMilliseconds();
                return new CssTimeValue(ms, Unit.Ms);
            }

            return this;
        }

        /// <summary>
        /// Tries to convert the given string to a Time.
        /// </summary>
        /// <param name="s">The string to convert.</param>
        /// <param name="result">The reference to the result.</param>
        /// <returns>True if successful, otherwise false.</returns>
        public static Boolean TryParse(String s, out CssTimeValue result)
        {
            var unit = GetUnit(s.CssUnit(out double value));

            if (unit != Unit.None)
            {
                result = new CssTimeValue(value, unit);
                return true;
            }

            result = default;
            return false;
        }

        /// <summary>
        /// Gets the unit from the enumeration for the provided string.
        /// </summary>
        /// <param name="s">The string to convert.</param>
        /// <returns>A valid CSS unit or None.</returns>
        public static Unit GetUnit(String s)
        {
            return s?.ToAsciiLower() switch
            {
                "s" => Unit.S,
                "ms" => Unit.Ms,
                _ => Unit.None,
            };
        }

        /// <summary>
        /// Converts the value to milliseconds.
        /// </summary>
        /// <returns>The number of milliseconds.</returns>
        public Double ToMilliseconds() => _unit == Unit.S ? _value * 1000.0 : _value;

        /// <summary>
        /// Checks if the current time is equal to the other time.
        /// </summary>
        /// <param name="other">The time to compare to.</param>
        /// <returns>True if both represent the same value.</returns>
        public Boolean Equals(CssTimeValue other) => ToMilliseconds() == other.ToMilliseconds();

        #endregion

        #region Units

        /// <summary>
        /// An enumeration of time units.
        /// </summary>
        public enum Unit : byte
        {
            /// <summary>
            /// No valid unit.
            /// </summary>
            None,
            /// <summary>
            /// The value is a time (ms).
            /// </summary>
            Ms,
            /// <summary>
            /// The value is a time (s).
            /// </summary>
            S,
        }

        #endregion

        #region Equality

        /// <summary>
        /// Checks for equality of two times.
        /// </summary>
        public static Boolean operator ==(CssTimeValue a, CssTimeValue b) => a.Equals(b);

        /// <summary>
        /// Checks for inequality of two times.
        /// </summary>
        public static Boolean operator !=(CssTimeValue a, CssTimeValue b) => !a.Equals(b);

        /// <summary>
        /// Tests if another object is equal to this object.
        /// </summary>
        /// <param name="obj">The object to test with.</param>
        /// <returns>True if the two objects are equal, otherwise false.</returns>
        public override Boolean Equals(Object obj)
        {
            var other = obj as CssTimeValue?;

            if (other != null)
            {
                return Equals(other.Value);
            }

            return false;
        }

        Boolean IEquatable<ICssValue>.Equals(ICssValue other) => other is CssTimeValue value && Equals(value);

        /// <summary>
        /// Returns a hash code that defines the current time.
        /// </summary>
        /// <returns>The integer value of the hashcode.</returns>
        public override Int32 GetHashCode() => _value.GetHashCode();

        #endregion
    }
}
