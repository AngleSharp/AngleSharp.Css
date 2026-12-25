#nullable enable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Converters;
    using AngleSharp.Css.Values;
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// The query of a @container rule (CSS Conditional 5, 5). It is evaluated against a
    /// container, where null is unknown, e.g. for a feature that is not supported.
    /// </summary>
    abstract class ContainerCondition
    {
        /// <summary>
        /// The dimensions of a container a query asks for.
        /// </summary>
        [Flags]
        public enum Axes : Byte
        {
            None = 0,
            Width = 1,
            Height = 2,
            Inline = 4,
            Block = 8,
        }

        /// <summary>
        /// Gets the dimensions which the container has to have containment for.
        /// </summary>
        public virtual Axes RequiredAxes => Axes.None;

        public abstract Boolean? Evaluate(ContainerScope container);

        /// <summary>
        /// The general enclosed syntax, or a feature that is not known.
        /// </summary>
        public sealed class Unknown : ContainerCondition
        {
            public override Boolean? Evaluate(ContainerScope container) => null;
        }

        public sealed class Not : ContainerCondition
        {
            private readonly ContainerCondition _condition;

            public Not(ContainerCondition condition)
            {
                _condition = condition;
            }

            public override Axes RequiredAxes => _condition.RequiredAxes;

            public override Boolean? Evaluate(ContainerScope container) => !_condition.Evaluate(container);
        }

        /// <summary>
        /// Conditions all connected with either and, or or.
        /// </summary>
        public sealed class Group : ContainerCondition
        {
            private readonly List<ContainerCondition> _conditions;
            private readonly Boolean _isOr;
            private readonly Axes _axes;

            public Group(List<ContainerCondition> conditions, Boolean isOr)
            {
                _conditions = conditions;
                _isOr = isOr;

                foreach (var condition in conditions)
                {
                    _axes |= condition.RequiredAxes;
                }
            }

            public override Axes RequiredAxes => _axes;

            public override Boolean? Evaluate(ContainerScope container)
            {
                Boolean? result = !_isOr;

                foreach (var condition in _conditions)
                {
                    var value = condition.Evaluate(container);

                    if (value == _isOr)
                    {
                        return value;
                    }
                    else if (value is null)
                    {
                        result = null;
                    }
                }

                return result;
            }
        }

        /// <summary>
        /// A size feature, e.g. (min-width: 400px) or (400px &lt; width &lt; 700px).
        /// </summary>
        public sealed class Size : ContainerCondition
        {
            private const Double Tolerance = 1e-6;

            private readonly String _name;
            private readonly List<KeyValuePair<String, ICssValue>> _comparisons = new();
            private readonly Boolean _hasValue;
            private Boolean _isValid;
            private readonly Boolean _isPortrait;

            public Size(MediaFeature feature)
            {
                var name = feature.Name.ToLowerInvariant();
                var isRange = feature.Comparisons is not null;
                var prefix = isRange || !feature.HasValue ? 0 : feature.IsMinimum || feature.IsMaximum ? 4 : 0;
                _name = name.Substring(prefix);
                RequiredAxes = _name switch
                {
                    "width" => Axes.Width,
                    "height" => Axes.Height,
                    "inline-size" => Axes.Inline,
                    "block-size" => Axes.Block,
                    "aspect-ratio" or "orientation" => Axes.Width | Axes.Height,
                    _ => Axes.None,
                };
                _isValid = RequiredAxes != Axes.None;

                if (_name == "orientation")
                {
                    _isPortrait = feature.Value.Isi(CssKeywords.Portrait);
                    _isValid = !isRange && prefix == 0 && (!feature.HasValue || _isPortrait || feature.Value.Isi(CssKeywords.Landscape));
                    _hasValue = feature.HasValue;
                }
                else if (feature.Comparisons is { } comparisons)
                {
                    foreach (var comparison in comparisons)
                    {
                        Add(comparison.Operator, comparison.Value.CssText);
                    }
                }
                else if (feature.HasValue)
                {
                    Add(prefix == 0 ? "=" : feature.IsMinimum ? ">=" : "<=", feature.Value);
                }

                void Add(String op, String text)
                {
                    var value = _name == "aspect-ratio" ? ValueConverters.RatioConverter.Convert(text) : ValueConverters.LengthConverter.Convert(text);

                    if (value is not null)
                    {
                        _comparisons.Add(new KeyValuePair<String, ICssValue>(op, value));
                    }
                    else
                    {
                        _isValid = false;
                    }
                }
            }

            public override Axes RequiredAxes { get; }

            public override Boolean? Evaluate(ContainerScope container)
            {
                if (!_isValid)
                {
                    return null;
                }

                var isVertical = container.IsVertical;
                var needsWidth = _name switch
                {
                    "height" => false,
                    "inline-size" => !isVertical,
                    "block-size" => isVertical,
                    _ => true,
                };
                var size = needsWidth ? container.GetContentWidth() : container.GetContentHeight();

                if (RequiredAxes == (Axes.Width | Axes.Height))
                {
                    var height = container.GetContentHeight();

                    if (size is null || height is null)
                    {
                        return null;
                    }
                    else if (_name == "orientation")
                    {
                        return !_hasValue || _isPortrait == (height.Value >= size.Value);
                    }

                    size = size.Value / height.Value;
                }

                if (size is null)
                {
                    return null;
                }
                else if (_comparisons.Count == 0)
                {
                    return size.Value != 0.0;
                }

                foreach (var comparison in _comparisons)
                {
                    var value = _name == "aspect-ratio" ? comparison.Value.AsDouble() : container.ToPixels(comparison.Value);

                    if (value is null)
                    {
                        return null;
                    }

                    var difference = size.Value - value.Value;
                    var isEqual = Math.Abs(difference) < Tolerance;
                    var matches = comparison.Key switch
                    {
                        ">=" => isEqual || difference > 0.0,
                        "<=" => isEqual || difference < 0.0,
                        ">" => !isEqual && difference > 0.0,
                        "<" => !isEqual && difference < 0.0,
                        _ => isEqual,
                    };

                    if (!matches)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        /// <summary>
        /// A style feature for a custom property, e.g. style(--theme: dark). As in the browsers
        /// other properties cannot be queried.
        /// </summary>
        public sealed class Style : ContainerCondition
        {
            private readonly String _name;
            private readonly CssVariableValue? _value;

            public Style(String name, String? value)
            {
                _name = name;
                _value = value is not null ? new CssVariableValue(value) : null;
            }

            public override Boolean? Evaluate(ContainerScope container)
            {
                var current = container.GetCustomProperty(_name);

                if (_value is null)
                {
                    // has a value that is not the initial one
                    var initial = container.GetInitialValue(_name);
                    return current is not null && !AreSame(current, initial);
                }

                var keyword = _value.Keyword;

                if (keyword.Isi(CssKeywords.Initial))
                {
                    return AreSame(current, container.GetInitialValue(_name));
                }
                else if (keyword.Isi(CssKeywords.Inherit) || keyword.Isi(CssKeywords.Unset))
                {
                    return AreSame(current, container.Parent?.GetCustomProperty(_name) ?? container.GetInitialValue(_name));
                }

                return current is not null && AreSame(current, container.ComputeCustomProperty(_name, _value));
            }

            private static Boolean AreSame(ICssValue? left, ICssValue? right) => left is null || right is null ?
                left is null && right is null :
                HaveSameTokens(left.CssText, right.CssText);

            /// <summary>
            /// Compares two values that may differ in the white space between their tokens.
            /// The values may be long, so they are not copied.
            /// </summary>
            private static Boolean HaveSameTokens(String left, String right)
            {
                var x = new TokenReader(left);
                var y = new TokenReader(right);
                Int32 current;

                do
                {
                    current = x.Next();

                    if (current != y.Next())
                    {
                        return false;
                    }
                }
                while (current >= 0);

                return true;
            }

            /// <summary>
            /// Reads a value with the white space outside of strings collapsed.
            /// </summary>
            private struct TokenReader
            {
                private readonly String _text;
                private Int32 _index;
                private Char _quote;
                private Boolean _isEscaped;

                public TokenReader(String text)
                {
                    _text = text;
                    _index = 0;
                    _quote = default;
                    _isEscaped = false;
                    SkipSpaces();
                }

                public Int32 Next()
                {
                    if (_index < _text.Length && !_isEscaped && _quote == default(Char) && SkipSpaces() && _index < _text.Length)
                    {
                        return Symbols.Space;
                    }
                    else if (_index >= _text.Length)
                    {
                        return -1;
                    }

                    var c = _text[_index++];

                    if (_isEscaped)
                    {
                        _isEscaped = false;
                    }
                    else if (c == Symbols.ReverseSolidus)
                    {
                        _isEscaped = true;
                    }
                    else if (c == _quote)
                    {
                        _quote = default;
                    }
                    else if (_quote == default(Char) && (c == Symbols.DoubleQuote || c == Symbols.SingleQuote))
                    {
                        _quote = c;
                    }

                    return c;
                }

                private Boolean SkipSpaces()
                {
                    var start = _index;

                    while (_index < _text.Length && _text[_index].IsSpaceCharacter())
                    {
                        _index++;
                    }

                    return _index > start;
                }
            }
        }
    }
}
