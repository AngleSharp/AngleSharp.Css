#nullable disable
namespace AngleSharp.Css.Values
{
    using AngleSharp.Css.Converters;
    using AngleSharp.Css.Dom;
    using System;

    /// <summary>
    /// Represents an absolute length value.
    /// </summary>
    public readonly struct CssLengthValue : IEquatable<CssLengthValue>, IComparable<CssLengthValue>, ICssMetricValue, ICssComputedValue
    {
        #region Basic lengths

        /// <summary>
        /// Gets a zero pixel length value.
        /// </summary>
        public static readonly CssLengthValue Zero = new(0.0, Unit.Px);

        /// <summary>
        /// Gets the half relative length, i.e. 50%.
        /// </summary>
        public static readonly CssLengthValue Half = new(50.0, Unit.Percent);

        /// <summary>
        /// Gets the full relative length, i.e. 100%.
        /// </summary>
        public static readonly CssLengthValue Full = new(100.0, Unit.Percent);

        /// <summary>
        /// Gets a thin length value.
        /// </summary>
        public static readonly CssLengthValue Thin = new(1.0, Unit.Px);

        /// <summary>
        /// Gets a medium length value.
        /// </summary>
        public static readonly CssLengthValue Medium = new(3.0, Unit.Px);

        /// <summary>
        /// Gets a thick length value.
        /// </summary>
        public static readonly CssLengthValue Thick = new(5.0, Unit.Px);

        /// <summary>
        /// Gets the auto value.
        /// </summary>
        public static readonly CssLengthValue Auto = new(Double.NaN, Unit.Vmax);

        /// <summary>
        /// Gets the content value.
        /// </summary>
        public static readonly CssLengthValue Content = new(Double.NaN, Unit.Percent);

        /// <summary>
        /// Gets the normal value.
        /// </summary>
        public static readonly CssLengthValue Normal = new(Double.NaN, Unit.Em);

        #endregion

        #region Fields

        /// <summary>
        /// The line height normal as a multiple of the font size, as the font is not known.
        /// </summary>
        internal const Double NormalLineHeight = 1.2;

        private readonly Double _value;
        private readonly Unit _unit;
        private readonly Boolean _computed;

        #endregion

        #region ctor

        /// <summary>
        /// Creates a new length value in px.
        /// </summary>
        /// <param name="value">The value of the length in px.</param>
        public CssLengthValue(Double value)
            : this(value, Unit.Px)
        {
        }

        /// <summary>
        /// Creates a new length value.
        /// </summary>
        /// <param name="value">The value of the length.</param>
        /// <param name="unit">The unit of the length.</param>
        public CssLengthValue(Double value, Unit unit)
        {
            _value = value;
            _unit = unit;
            _computed = false;
        }

        private CssLengthValue(Double value, Unit unit, Boolean computed)
        {
            _value = value;
            _unit = unit;
            _computed = computed;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the CSS text representation.
        /// </summary>
        public String CssText
        {
            get
            {
                if (Equals(Auto))
                {
                    return CssKeywords.Auto;
                }
                else if (Equals(Normal))
                {
                    return CssKeywords.Normal;
                }
                else
                {
                    // Per CSS spec, 0 is valid without a unit for lengths,
                    // but 0% is a percentage (relative to context) and must keep its unit.
                    // A computed (resolved) length always keeps its unit, e.g., 0px.
                    var unit = _value == 0.0 && _unit != Unit.Percent && !_computed ? String.Empty : UnitString;
                    var val = _value.CssStringify();
                    return String.Concat(val, unit);
                }
            }
        }

        /// <summary>
        /// Gets if the length is given in absolute units.
        /// Such a length may be converted to pixels.
        /// </summary>
        public Boolean IsAbsolute => _unit == Unit.In || _unit == Unit.Mm || _unit == Unit.Pc || _unit == Unit.Px || _unit == Unit.Pt || _unit == Unit.Cm || _unit == Unit.Q;

        /// <summary>
        /// Gets if the length is given in relative units.
        /// Such a length cannot be converted to pixels.
        /// </summary>
        public Boolean IsRelative => !IsAbsolute;

        /// <summary>
        /// Gets if the length is relative to a query container.
        /// </summary>
        public Boolean IsContainerRelative => _unit >= Unit.Cqw && _unit <= Unit.Cqmax;

        /// <summary>
        /// Gets the type of the length.
        /// </summary>
        public Unit Type => _unit;

        /// <summary>
        /// Gets the value of the length.
        /// </summary>
        public Double Value => _value;

        /// <summary>
        /// Gets the representation of the unit as a string.
        /// </summary>
        public String UnitString
        {
            get
            {
                return _unit switch
                {
                    Unit.Px => UnitNames.Px,
                    Unit.Em => UnitNames.Em,
                    Unit.Ex => UnitNames.Ex,
                    Unit.Cm => UnitNames.Cm,
                    Unit.Mm => UnitNames.Mm,
                    Unit.In => UnitNames.In,
                    Unit.Pt => UnitNames.Pt,
                    Unit.Pc => UnitNames.Pc,
                    Unit.Ch => UnitNames.Ch,
                    Unit.Rem => UnitNames.Rem,
                    Unit.Vw => UnitNames.Vw,
                    Unit.Vh => UnitNames.Vh,
                    Unit.Vmin => UnitNames.Vmin,
                    Unit.Vmax => UnitNames.Vmax,
                    Unit.Percent => UnitNames.Percent,
                    Unit.Svw => UnitNames.Svw,
                    Unit.Svh => UnitNames.Svh,
                    Unit.Svmin => UnitNames.Svmin,
                    Unit.Svmax => UnitNames.Svmax,
                    Unit.Lvw => UnitNames.Lvw,
                    Unit.Lvh => UnitNames.Lvh,
                    Unit.Lvmin => UnitNames.Lvmin,
                    Unit.Lvmax => UnitNames.Lvmax,
                    Unit.Dvw => UnitNames.Dvw,
                    Unit.Dvh => UnitNames.Dvh,
                    Unit.Dvmin => UnitNames.Dvmin,
                    Unit.Dvmax => UnitNames.Dvmax,
                    Unit.Cqw => UnitNames.Cqw,
                    Unit.Cqh => UnitNames.Cqh,
                    Unit.Cqi => UnitNames.Cqi,
                    Unit.Cqb => UnitNames.Cqb,
                    Unit.Cqmin => UnitNames.Cqmin,
                    Unit.Cqmax => UnitNames.Cqmax,
                    Unit.Q => UnitNames.Q,
                    Unit.Cap => UnitNames.Cap,
                    Unit.Ic => UnitNames.Ic,
                    Unit.Lh => UnitNames.Lh,
                    Unit.Rex => UnitNames.Rex,
                    Unit.Rcap => UnitNames.Rcap,
                    Unit.Rch => UnitNames.Rch,
                    Unit.Ric => UnitNames.Ric,
                    Unit.Rlh => UnitNames.Rlh,
                    Unit.Vi => UnitNames.Vi,
                    Unit.Vb => UnitNames.Vb,
                    Unit.Svi => UnitNames.Svi,
                    Unit.Svb => UnitNames.Svb,
                    Unit.Lvi => UnitNames.Lvi,
                    Unit.Lvb => UnitNames.Lvb,
                    Unit.Dvi => UnitNames.Dvi,
                    Unit.Dvb => UnitNames.Dvb,
                    _ => String.Empty,
                };
            }
        }

        #endregion

        #region Comparison

        /// <summary>
        /// Compares the magnitude of two lengths.
        /// </summary>
        public static Boolean operator >=(CssLengthValue a, CssLengthValue b)
        {
            var result = a.CompareTo(b);
            return result == 0 || result == 1;
        }

        /// <summary>
        /// Compares the magnitude of two lengths.
        /// </summary>
        public static Boolean operator >(CssLengthValue a, CssLengthValue b) => a.CompareTo(b) == 1;

        /// <summary>
        /// Compares the magnitude of two lengths.
        /// </summary>
        public static Boolean operator <=(CssLengthValue a, CssLengthValue b)
        {
            var result = a.CompareTo(b);
            return result == 0 || result == -1;
        }

        /// <summary>
        /// Compares the magnitude of two lengths.
        /// </summary>
        public static Boolean operator <(CssLengthValue a, CssLengthValue b) => a.CompareTo(b) == -1;

        /// <summary>
        /// Compares the current length against the given one.
        /// </summary>
        /// <param name="other">The length to compare to.</param>
        /// <returns>The result of the comparison.</returns>
        public Int32 CompareTo(CssLengthValue other)
        {
            if (_value != 0f || other._value != 0f)
            {
                if (_unit == other._unit)
                {
                    return _value.CompareTo(other._value);
                }
                else if (IsAbsolute && other.IsAbsolute)
                {
                    return ToPixel(null, RenderMode.Undefined).CompareTo(other.ToPixel(null, RenderMode.Undefined));
                }
            }

            return 0;
        }

        #endregion

        #region Methods

        // see Compute: a number, a keyword or a length in pixels (a zero one marked as computed)
        Boolean ICssComputedValue.IsComputed =>
            _unit == Unit.None || Double.IsNaN(_value) || (_unit == Unit.Px && (_value != 0.0 || _computed));

        ICssValue ICssValue.Compute(ICssComputeContext context)
        {
            if (_unit == Unit.None || Double.IsNaN(_value))
            {
                // A plain number (e.g., a multiple of the border width) or a
                // keyword (e.g., auto) has no pixel representation.
                return this;
            }

            if (_unit == Unit.Percent && context.Converter is BoxRelativeValueConverter)
            {
                // Refers to the element's own box, which is only known during layout.
                return this;
            }

            if (context is IRelativeComputeContext relative)
            {
                switch (_unit)
                {
                    case Unit.Percent when relative.PercentageBasis.HasValue:
                        return new CssLengthValue(_value * 0.01 * relative.PercentageBasis.Value, Unit.Px, true);
                    case Unit.Percent when relative.KeepsPercentages:
                        return this;
                    case Unit.Em or Unit.Ex or Unit.Ch or Unit.Cap or Unit.Ic when relative.EmBase is { } fontSize:
                        return new CssLengthValue(_value * GetFontFactor(_unit) * fontSize, Unit.Px, true);
                    case Unit.Rem or Unit.Rex or Unit.Rch or Unit.Rcap or Unit.Ric when relative.RootFontSize is { } rootFontSize:
                        return new CssLengthValue(_value * GetFontFactor(_unit) * rootFontSize, Unit.Px, true);
                    case Unit.Lh when relative.LineHeight is { } lineHeight:
                        return new CssLengthValue(_value * lineHeight, Unit.Px, true);
                    case Unit.Rlh when relative.RootLineHeight is { } rootLineHeight:
                        return new CssLengthValue(_value * rootLineHeight, Unit.Px, true);
                    case Unit.Vi or Unit.Svi or Unit.Lvi or Unit.Dvi when relative.IsRootVertical:
                        return new CssLengthValue(new CssLengthValue(_value, Unit.Vh).ToPixel(context.Device), Unit.Px, true);
                    case Unit.Vb or Unit.Svb or Unit.Lvb or Unit.Dvb when relative.IsRootVertical:
                        return new CssLengthValue(new CssLengthValue(_value, Unit.Vw).ToPixel(context.Device), Unit.Px, true);
                }
            }

            if (IsContainerRelative && context is IContainerComputeContext container &&
                container.GetContainerSize(_unit) is { } size)
            {
                return new CssLengthValue(_value * 0.01 * size, Unit.Px, true);
            }

            if (_unit != CssLengthValue.Unit.Px)
            {
                var px = ToPixel(context.Device);
                return new CssLengthValue(px, CssLengthValue.Unit.Px, true);
            }

            return _value == 0.0 && !_computed ? new CssLengthValue(_value, _unit, true) : this;
        }

        /// <summary>
        /// Tries to convert the given string to a Length.
        /// </summary>
        /// <param name="s">The string to convert.</param>
        /// <param name="result">The reference to the result.</param>
        /// <returns>True if successful, otherwise false.</returns>
        public static Boolean TryParse(String s, out CssLengthValue result)
        {
            var unitString = s.CssUnit(out double value);
            var unit = GetUnit(unitString);

            if (unit != Unit.None)
            {
                result = new CssLengthValue(value, unit);
                return true;
            }
            else if (value == 0.0)
            {
                result = CssLengthValue.Zero;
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
                "ch" => Unit.Ch,
                "cm" => Unit.Cm,
                "em" => Unit.Em,
                "ex" => Unit.Ex,
                "in" => Unit.In,
                "mm" => Unit.Mm,
                "pc" => Unit.Pc,
                "pt" => Unit.Pt,
                "px" => Unit.Px,
                "rem" => Unit.Rem,
                "vh" => Unit.Vh,
                "vmax" => Unit.Vmax,
                "vmin" => Unit.Vmin,
                "vw" => Unit.Vw,
                "svw" => Unit.Svw,
                "svh" => Unit.Svh,
                "svmin" => Unit.Svmin,
                "svmax" => Unit.Svmax,
                "lvw" => Unit.Lvw,
                "lvh" => Unit.Lvh,
                "lvmin" => Unit.Lvmin,
                "lvmax" => Unit.Lvmax,
                "dvw" => Unit.Dvw,
                "dvh" => Unit.Dvh,
                "dvmin" => Unit.Dvmin,
                "dvmax" => Unit.Dvmax,
                "cqw" => Unit.Cqw,
                "cqh" => Unit.Cqh,
                "cqi" => Unit.Cqi,
                "cqb" => Unit.Cqb,
                "cqmin" => Unit.Cqmin,
                "cqmax" => Unit.Cqmax,
                "q" => Unit.Q,
                "cap" => Unit.Cap,
                "ic" => Unit.Ic,
                "lh" => Unit.Lh,
                "rex" => Unit.Rex,
                "rcap" => Unit.Rcap,
                "rch" => Unit.Rch,
                "ric" => Unit.Ric,
                "rlh" => Unit.Rlh,
                "vi" => Unit.Vi,
                "vb" => Unit.Vb,
                "svi" => Unit.Svi,
                "svb" => Unit.Svb,
                "lvi" => Unit.Lvi,
                "lvb" => Unit.Lvb,
                "dvi" => Unit.Dvi,
                "dvb" => Unit.Dvb,
                "%" => Unit.Percent,
                _ => Unit.None,
            };
        }

        /// <summary>
        /// Converts the length to a number of pixels, if possible. If the
        /// current unit is relative, then an exception will be thrown.
        /// </summary>
        /// <param name="renderDimensions">the render device used to calculate relative units, can be null if units are absolute.</param>
        /// <returns>The number of pixels represented by the current length.</returns>
        public Double ToPixel(IRenderDimensions renderDimensions) => ToPixel(renderDimensions, RenderMode.Horizontal);

        /// <summary>
        /// Converts the length to a number of pixels, if possible. If the
        /// current unit is relative, then an exception will be thrown.
        /// </summary>
        /// <param name="renderDimensions">the render device used to calculate relative units, can be null if units are absolute.</param>
        /// <param name="mode">Signifies the axis the unit represents, use to calculate relative units where the axis matters.</param>
        /// <returns>The number of pixels represented by the current length.</returns>
        public Double ToPixel(IRenderDimensions renderDimensions, RenderMode mode)
        {
            switch (GetViewportUnit(_unit))
            {
                case Unit.In: // 1 in = 2.54 cm
                    return _value * 96.0;
                case Unit.Mm: // 1 mm = 0.1 cm
                    return _value * 5.0 * 96.0 / 127.0;
                case Unit.Pc: // 1 pc = 12 pt
                    return _value * 12.0 * 96.0 / 72.0;
                case Unit.Pt: // 1 pt = 1/72 in
                    return _value * 96.0 / 72.0;
                case Unit.Cm: // 1 cm = 50/127 in
                    return _value * 50.0 * 96.0 / 127.0;
                case Unit.Q: // 1 q = 1/40 cm
                    return _value * 5.0 * 96.0 / (4.0 * 127.0);
                case Unit.Px: // 1 px = 1/96 in
                    return _value;
                case Unit.Percent:
                    CheckForValidRenderDimensions(renderDimensions, mode);
                    return _value * 0.01 * (mode == RenderMode.Horizontal ? renderDimensions.RenderWidth : renderDimensions.RenderHeight);
                case var unit when GetFontFactor(unit) > 0.0:
                    // here we dont actually know the root font size but currently the only IRenderDimensions used is
                    // the IRenderDevice meaning its always the root font size
                    CheckForValidRenderDimensionsForFont(renderDimensions);
                    return _value * GetFontFactor(unit) * renderDimensions.FontSize;
                case Unit.Vh:
                    CheckForValidRenderDimensions(renderDimensions, RenderMode.Vertical);
                    return _value * 0.01 * renderDimensions.RenderHeight;
                case Unit.Vw:
                    CheckForValidRenderDimensions(renderDimensions, RenderMode.Horizontal);
                    return _value * 0.01 * renderDimensions.RenderWidth;
                case Unit.Vmax:
                    CheckForValidRenderDimensions(renderDimensions, RenderMode.Horizontal);
                    CheckForValidRenderDimensions(renderDimensions, RenderMode.Vertical);
                    return _value * 0.01 * Math.Max(renderDimensions.RenderHeight, renderDimensions.RenderWidth);
                case Unit.Vmin:
                    CheckForValidRenderDimensions(renderDimensions, RenderMode.Horizontal);
                    CheckForValidRenderDimensions(renderDimensions, RenderMode.Vertical);
                    return _value * 0.01 * Math.Min(renderDimensions.RenderHeight, renderDimensions.RenderWidth);
                default:
                    throw new InvalidOperationException("Unsupported unit cannot be converted.");
            }
        }

        /// <summary>
        /// Converts the length to the given unit, if possible. If the current
        /// or given unit is relative, then an exception will be thrown.
        /// </summary>
        /// <param name="unit">The unit to convert to.</param>
        /// <param name="renderDimensions">the render device used to calculate relative units, can be null if units are absolute.</param>
        /// <param name="mode">Signifies the axis the unit represents, use to calculate relative units where the axis matters.</param>
        /// <returns>The value in the given unit of the current length.</returns>
        public Double To(Unit unit, IRenderDimensions renderDimensions, RenderMode mode)
        {
            var value = ToPixel(renderDimensions, mode);

            switch (GetViewportUnit(unit))
            {
                case Unit.In: // 1 in = 2.54 cm
                    return value / 96.0;
                case Unit.Mm: // 1 mm = 0.1 cm
                    return value * 127.0 / (5.0 * 96.0);
                case Unit.Pc: // 1 pc = 12 pt
                    return value * 72.0 / (12.0 * 96.0);
                case Unit.Pt: // 1 pt = 1/72 in
                    return value * 72.0 / 96.0;
                case Unit.Cm: // 1 cm = 50/127 in
                    return value * 127.0 / (50.0 * 96.0);
                case Unit.Q: // 1 q = 1/40 cm
                    return value * 4.0 * 127.0 / (5.0 * 96.0);
                case Unit.Px: // 1 px = 1/96 in
                    return value;
                case Unit.Percent:
                    CheckForValidRenderDimensions(renderDimensions, mode);
                    return value / (mode == RenderMode.Horizontal ? renderDimensions.RenderWidth : renderDimensions.RenderHeight) * 100;
                case var target when GetFontFactor(target) > 0.0:
                    // here we dont actually know the root font size but currently the only IRenderDimensions used is
                    // the IRenderDevice meaning its always the root font size
                    CheckForValidRenderDimensionsForFont(renderDimensions);
                    return value / (GetFontFactor(target) * renderDimensions.FontSize);
                case Unit.Vh:
                    CheckForValidRenderDimensions(renderDimensions, RenderMode.Vertical);
                    return value / (0.01 * renderDimensions.RenderHeight);
                case Unit.Vw:
                    CheckForValidRenderDimensions(renderDimensions, RenderMode.Horizontal);
                    return value / ( 0.01 * renderDimensions.RenderWidth);
                case Unit.Vmax:
                    CheckForValidRenderDimensions(renderDimensions, RenderMode.Vertical);
                    CheckForValidRenderDimensions(renderDimensions, RenderMode.Horizontal);
                    return value / ( 0.01 * Math.Max(renderDimensions.RenderHeight, renderDimensions.RenderWidth));
                case Unit.Vmin:
                    CheckForValidRenderDimensions(renderDimensions, RenderMode.Vertical);
                    CheckForValidRenderDimensions(renderDimensions, RenderMode.Horizontal);
                    return value / ( 0.01 * Math.Min(renderDimensions.RenderHeight, renderDimensions.RenderWidth));
                default:
                    throw new InvalidOperationException("Unsupported unit cannot be converted.");
            }
        }

        /// <summary>
        /// Maps the small, large, and dynamic viewport units to the plain viewport units. A
        /// render device only knows a single viewport, i.e., they are all the same. Without a
        /// query container its units refer to the (small) viewport, too. The inline axis is taken
        /// as the horizontal one, unless the writing mode is known (see Compute).
        /// </summary>
        private static Unit GetViewportUnit(Unit unit) => unit switch
        {
            Unit.Svw or Unit.Lvw or Unit.Dvw or Unit.Cqw or Unit.Cqi or Unit.Vi or Unit.Svi or Unit.Lvi or Unit.Dvi => Unit.Vw,
            Unit.Svh or Unit.Lvh or Unit.Dvh or Unit.Cqh or Unit.Cqb or Unit.Vb or Unit.Svb or Unit.Lvb or Unit.Dvb => Unit.Vh,
            Unit.Svmin or Unit.Lvmin or Unit.Dvmin or Unit.Cqmin => Unit.Vmin,
            Unit.Svmax or Unit.Lvmax or Unit.Dvmax or Unit.Cqmax => Unit.Vmax,
            _ => unit,
        };

        /// <summary>
        /// Gets the size of a font-relative unit as a multiple of the font size, or zero for any
        /// other unit. The metrics of the font are not known, i.e., only em and rem are exact.
        /// </summary>
        private static Double GetFontFactor(Unit unit) => unit switch
        {
            Unit.Em or Unit.Rem or Unit.Ic or Unit.Ric => 1.0,
            Unit.Ex or Unit.Rex or Unit.Ch or Unit.Rch => 0.5,
            Unit.Cap or Unit.Rcap => 0.7,
            Unit.Lh or Unit.Rlh => NormalLineHeight,
            _ => 0.0,
        };

        private void CheckForValidRenderDimensions(IRenderDimensions renderDimensions, RenderMode mode)
        {
            var size = renderDimensions is null ? 0 : mode == RenderMode.Horizontal ? renderDimensions.RenderWidth : renderDimensions.RenderHeight;

            // a device without a size cannot resolve them, but an element's box may well be empty
            if (renderDimensions == null || mode == RenderMode.Undefined || size < 0 || (size == 0 && renderDimensions is IRenderDevice))
            {
                throw new ArgumentException("A non null render device with a size is required to calculate relative units.");
            }
        }

        private void CheckForValidRenderDimensionsForFont(IRenderDimensions renderDimensions)
        {
            // a device without a font size cannot resolve them, but an element may well have font-size: 0
            if (renderDimensions == null || renderDimensions.FontSize < 0 || (renderDimensions.FontSize == 0 && renderDimensions is IRenderDevice))
            {
                throw new ArgumentException("A non null render device with a font size is required to calculate em or rem units.");
            }
        }

        #endregion

        #region Units

        /// <summary>
        /// An enumeration of length units.
        /// </summary>
        public enum Unit : byte
        {
            /// <summary>
            /// No valid unit.
            /// </summary>
            None,
            /// <summary>
            /// The value is a length (px).
            /// </summary>
            Px,
            /// <summary>
            /// The value is a length (em).
            /// </summary>
            Em,
            /// <summary>
            /// The value is a length (ex). Usually about 0.5em for most fonts.
            /// </summary>
            Ex,
            /// <summary>
            /// The value is a length (cm).
            /// </summary>
            Cm,
            /// <summary>
            /// The value is a length (mm).
            /// </summary>
            Mm,
            /// <summary>
            /// The value is a length (in).
            /// </summary>
            In,
            /// <summary>
            /// The value is a length (pt).
            /// </summary>
            Pt,
            /// <summary>
            /// The value is a length (pc).
            /// </summary>
            Pc,
            /// <summary>
            /// The value is a length (width of the 0-character).
            /// </summary>
            Ch,
            /// <summary>
            /// The value is the relative to the font-size of the root element (in em).
            /// </summary>
            Rem,
            /// <summary>
            /// The value is relative to the viewport width.
            /// 1vw = 1/100 of the viewport width.
            /// </summary>
            Vw,
            /// <summary>
            /// The value is relative to the viewport height.
            /// 1vh = 1/100 of the viewport height.
            /// </summary>
            Vh,
            /// <summary>
            /// The value is relative to the minimum of viewport width and height.
            /// 1vmin = 1/100 of the minimum viewport dimension.
            /// </summary>
            Vmin,
            /// <summary>
            /// The value is relative to the maximum of viewport width and height.
            /// 1vmax = 1/100 of the maximum viewport dimension.
            /// </summary>
            Vmax,
            /// <summary>
            /// The value is relative to a fixed (external) value, that is context
            /// dependent. 1% = 1/100 of the external value.
            /// </summary>
            Percent,
            /// <summary>
            /// The value is relative to the small viewport width.
            /// 1svw = 1/100 of the small viewport width.
            /// </summary>
            Svw,
            /// <summary>
            /// The value is relative to the small viewport height.
            /// 1svh = 1/100 of the small viewport height.
            /// </summary>
            Svh,
            /// <summary>
            /// The value is relative to the small minimum viewport dimension.
            /// 1svmin = 1/100 of the small minimum viewport dimension.
            /// </summary>
            Svmin,
            /// <summary>
            /// The value is relative to the small maximum viewport dimension.
            /// 1svmax = 1/100 of the small maximum viewport dimension.
            /// </summary>
            Svmax,
            /// <summary>
            /// The value is relative to the large viewport width.
            /// 1lvw = 1/100 of the large viewport width.
            /// </summary>
            Lvw,
            /// <summary>
            /// The value is relative to the large viewport height.
            /// 1lvh = 1/100 of the large viewport height.
            /// </summary>
            Lvh,
            /// <summary>
            /// The value is relative to the large minimum viewport dimension.
            /// 1lvmin = 1/100 of the large minimum viewport dimension.
            /// </summary>
            Lvmin,
            /// <summary>
            /// The value is relative to the large maximum viewport dimension.
            /// 1lvmax = 1/100 of the large maximum viewport dimension.
            /// </summary>
            Lvmax,
            /// <summary>
            /// The value is relative to the dynamic viewport width.
            /// 1dvw = 1/100 of the dynamic viewport width.
            /// </summary>
            Dvw,
            /// <summary>
            /// The value is relative to the dynamic viewport height.
            /// 1dvh = 1/100 of the dynamic viewport height.
            /// </summary>
            Dvh,
            /// <summary>
            /// The value is relative to the dynamic minimum viewport dimension.
            /// 1dvmin = 1/100 of the dynamic minimum viewport dimension.
            /// </summary>
            Dvmin,
            /// <summary>
            /// The value is relative to the dynamic maximum viewport dimension.
            /// 1dvmax = 1/100 of the dynamic maximum viewport dimension.
            /// </summary>
            Dvmax,
            /// <summary>
            /// The value is relative to the width of the query container.
            /// 1cqw = 1/100 of the width of the query container.
            /// </summary>
            Cqw,
            /// <summary>
            /// The value is relative to the height of the query container.
            /// 1cqh = 1/100 of the height of the query container.
            /// </summary>
            Cqh,
            /// <summary>
            /// The value is relative to the inline size of the query container.
            /// 1cqi = 1/100 of the inline size of the query container.
            /// </summary>
            Cqi,
            /// <summary>
            /// The value is relative to the block size of the query container.
            /// 1cqb = 1/100 of the block size of the query container.
            /// </summary>
            Cqb,
            /// <summary>
            /// The value is relative to the smaller one of cqi and cqb.
            /// 1cqmin = 1/100 of it.
            /// </summary>
            Cqmin,
            /// <summary>
            /// The value is relative to the larger one of cqi and cqb.
            /// 1cqmax = 1/100 of it.
            /// </summary>
            Cqmax,
            /// <summary>
            /// The value is a length (quarter-millimeters).
            /// 1q = 1/40 of 1cm.
            /// </summary>
            Q,
            /// <summary>
            /// The value is relative to the cap height of the font.
            /// Without font metrics 1cap is taken as 0.7em.
            /// </summary>
            Cap,
            /// <summary>
            /// The value is relative to the advance of a full-width (CJK) glyph.
            /// Without font metrics 1ic is taken as 1em.
            /// </summary>
            Ic,
            /// <summary>
            /// The value is relative to the line height of the element.
            /// The line height normal is taken as 1.2em.
            /// </summary>
            Lh,
            /// <summary>
            /// The value is relative to the x-height of the font of the root element.
            /// </summary>
            Rex,
            /// <summary>
            /// The value is relative to the cap height of the font of the root element.
            /// </summary>
            Rcap,
            /// <summary>
            /// The value is relative to the width of the 0-character in the font of the root element.
            /// </summary>
            Rch,
            /// <summary>
            /// The value is relative to the advance of a full-width glyph in the font of the root element.
            /// </summary>
            Ric,
            /// <summary>
            /// The value is relative to the line height of the root element.
            /// </summary>
            Rlh,
            /// <summary>
            /// The value is relative to the size of the viewport in the inline axis
            /// of the root element. 1vi = 1/100 of it.
            /// </summary>
            Vi,
            /// <summary>
            /// The value is relative to the size of the viewport in the block axis
            /// of the root element. 1vb = 1/100 of it.
            /// </summary>
            Vb,
            /// <summary>
            /// The value is relative to the size of the small viewport in the inline axis
            /// of the root element. 1svi = 1/100 of it.
            /// </summary>
            Svi,
            /// <summary>
            /// The value is relative to the size of the small viewport in the block axis
            /// of the root element. 1svb = 1/100 of it.
            /// </summary>
            Svb,
            /// <summary>
            /// The value is relative to the size of the large viewport in the inline axis
            /// of the root element. 1lvi = 1/100 of it.
            /// </summary>
            Lvi,
            /// <summary>
            /// The value is relative to the size of the large viewport in the block axis
            /// of the root element. 1lvb = 1/100 of it.
            /// </summary>
            Lvb,
            /// <summary>
            /// The value is relative to the size of the dynamic viewport in the inline axis
            /// of the root element. 1dvi = 1/100 of it.
            /// </summary>
            Dvi,
            /// <summary>
            /// The value is relative to the size of the dynamic viewport in the block axis
            /// of the root element. 1dvb = 1/100 of it.
            /// </summary>
            Dvb
        }

        #endregion

        #region Equality

        /// <summary>
        /// Checks the equality of the two given lengths.
        /// </summary>
        /// <param name="a">The left length.</param>
        /// <param name="b">The right length.</param>
        /// <returns>True if both lengths are equal, otherwise false.</returns>
        public static Boolean operator ==(CssLengthValue a, CssLengthValue b) => a.Equals(b);

        /// <summary>
        /// Checks the inequality of the two given lengths.
        /// </summary>
        /// <param name="a">The left length.</param>
        /// <param name="b">The right length.</param>
        /// <returns>True if both lengths are not equal, otherwise false.</returns>
        public static Boolean operator !=(CssLengthValue a, CssLengthValue b) => !a.Equals(b);

        /// <summary>
        /// Checks if both lengths are actually equal.
        /// </summary>
        /// <param name="other">The other length to compare to.</param>
        /// <returns>True if both lengths are equal, otherwise false.</returns>
        public Boolean Equals(CssLengthValue other) =>
            (_value == other._value || (Double.IsNaN(_value) && Double.IsNaN(other._value))) &&
            (_value == 0.0 || _unit == other._unit);

        /// <summary>
        /// Tests if another object is equal to this object.
        /// </summary>
        /// <param name="obj">The object to test with.</param>
        /// <returns>True if the two objects are equal, otherwise false.</returns>
        public override Boolean Equals(Object obj)
        {
            var other = obj as CssLengthValue?;

            if (other != null)
            {
                return Equals(other.Value);
            }

            return false;
        }

        Boolean IEquatable<ICssValue>.Equals(ICssValue other) => other is CssLengthValue value && Equals(value);

        /// <summary>
        /// Returns a hash code that defines the current length.
        /// </summary>
        /// <returns>The integer value of the hashcode.</returns>
        public override Int32 GetHashCode() => _value.GetHashCode();

        #endregion
    }
}
