#nullable enable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Values;
    using AngleSharp.Dom;
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// An element with its computed style, as an ancestor of an element that is matched by the
    /// rules in a @container rule: what the condition is evaluated against.
    /// </summary>
    sealed class ContainerScope
    {
        #region Fields

        // their auto width is not the one of a block box
        private static readonly HashSet<String> ReplacedElements = new(StringComparer.OrdinalIgnoreCase)
        {
            "audio", "button", "canvas", "embed", "iframe", "img", "input", "meter", "object",
            "progress", "select", "svg", "textarea", "video",
        };

        private readonly StyleCollection _styles;
        private readonly Func<ContainerScope?> _getParent;
        private Boolean _hasParent;
        private ContainerScope? _parent;
        private CssComputeContext? _context;
        private CssSubstitutionBudget? _budget;
        private String[]? _names;
        private String? _type;
        private Boolean _hasNextDeclared;
        private ContainerScope? _nextDeclared;
        private Boolean _hasWidth;
        private Double? _width;
        private Boolean _hasHeight;
        private Double? _height;

        #endregion

        #region ctor

        public ContainerScope(IElement element, ICssStyleDeclaration style, StyleCollection styles, Func<ContainerScope?> getParent)
        {
            Element = element;
            Style = style;
            _styles = styles;
            _getParent = getParent;
        }

        #endregion

        #region Properties

        public IElement Element { get; }

        public ICssStyleDeclaration Style { get; }

        /// <summary>
        /// Gets the parent, for the root of a shadow tree its host, if any.
        /// </summary>
        public ContainerScope? Parent
        {
            get
            {
                if (!_hasParent)
                {
                    _parent = _getParent();
                    _hasParent = true;
                }

                return _parent;
            }
        }

        public Boolean IsVertical => IsVerticalMode(Style.GetPropertyValue(PropertyNames.WritingMode));

        /// <summary>
        /// Gets if the inline axis of the given writing mode is vertical.
        /// </summary>
        public static Boolean IsVerticalMode(String? mode) => mode is not null &&
            (mode.StartsWith("vertical", StringComparison.OrdinalIgnoreCase) || mode.StartsWith("sideways", StringComparison.OrdinalIgnoreCase));

        private CssComputeContext Context => _context ??=
            new CssComputeContext(_styles.Device, Element.Owner?.Context, Style, Parent?.Style, _styles.GetRegistrations(), () => Parent);

        #endregion

        #region Methods

        /// <summary>
        /// Gets the nearest of this element and its ancestors which is a container with the
        /// given name (if any) for a query asking for the given dimensions.
        /// </summary>
        public ContainerScope? FindContainer(String name, ContainerCondition.Axes axes)
        {
            var isAnyFine = name.Length == 0 && axes == ContainerCondition.Axes.None;

            for (var scope = this; scope is not null; scope = scope.NextDeclared)
            {
                if (isAnyFine || (scope.HasName(name) && scope.HasContainment(axes)))
                {
                    return scope;
                }
            }

            return null;
        }

        /// <summary>
        /// Computes the length to a number of pixels, where em is the font size of this element.
        /// </summary>
        public Double? ToPixels(ICssValue length)
        {
            if (length is not CssLengthValue { Type: CssLengthValue.Unit.Px })
            {
                length = CssProperty.ComputeValue(length, ValueConverters.LengthConverter, PropertyNames.Width, Context);
            }

            return length is CssLengthValue { Type: CssLengthValue.Unit.Px } px ? px.Value : null;
        }

        /// <summary>
        /// Gets the computed value of the custom property, or null if there is none.
        /// </summary>
        public ICssValue? GetCustomProperty(String name)
        {
            var value = Style is CssStyleDeclaration style ? style.GetDeclaration(name)?.RawValue : Style.GetProperty(name)?.RawValue;
            return value is null or CssInvalidValue ? GetInitialValue(name) : value;
        }

        public ICssValue? GetInitialValue(String name) => _styles.GetRegistrations().Get(name)?.InitialValue;

        /// <summary>
        /// Computes the value as if it was declared for the custom property on this element.
        /// </summary>
        public ICssValue? ComputeCustomProperty(String name, CssVariableValue value)
        {
            var text = value.IsValid ? value.Substitute(GetCustomProperty, _budget ??= new CssSubstitutionBudget()) : null;

            if (text is null)
            {
                return null;
            }

            var specified = new CssAnyValue(text, isResolved: true);
            var registration = _styles.GetRegistrations().Get(name);

            if (registration is null || registration.Syntax.IsUniversal)
            {
                return specified;
            }

            var matched = registration.Syntax.Match(specified);
            return matched is not null ? CssProperty.ComputeValue(matched, ValueConverters.Any, name, Context) ?? matched : null;
        }

        /// <summary>
        /// Gets the width of the content box, if it is known.
        /// </summary>
        public Double? GetContentWidth() => GetContentSize(true);

        /// <summary>
        /// Gets the height of the content box, if it is known.
        /// </summary>
        public Double? GetContentHeight() => GetContentSize(false);

        #endregion

        #region Container

        private Boolean HasName(String name)
        {
            if (name.Length == 0)
            {
                return true;
            }

            return Array.IndexOf(Names, name) >= 0;
        }

        private String[] Names => _names ??= Style.GetPropertyValue(PropertyNames.ContainerName) is { Length: > 0 } names && !names.Isi(CssKeywords.None) ?
            names.Split(' ') :
            Array.Empty<String>();

        private String Type => _type ??= Style.GetPropertyValue(PropertyNames.ContainerType);

        /// <summary>
        /// Gets the nearest ancestor with a container name or type. Every element with a rule in
        /// @container looks for one, so the ones in between are only passed once.
        /// </summary>
        private ContainerScope? NextDeclared
        {
            get
            {
                if (!_hasNextDeclared)
                {
                    var passed = new List<ContainerScope> { this };
                    var next = Parent;

                    while (next is not null && next.Names.Length == 0 && (next.Type.Length == 0 || next.Type.Isi(CssKeywords.Normal)))
                    {
                        if (next._hasNextDeclared)
                        {
                            next = next._nextDeclared;
                            break;
                        }

                        passed.Add(next);
                        next = next.Parent;
                    }

                    foreach (var scope in passed)
                    {
                        scope._nextDeclared = next;
                        scope._hasNextDeclared = true;
                    }
                }

                return _nextDeclared;
            }
        }

        private Boolean HasContainment(ContainerCondition.Axes axes)
        {
            if (axes == ContainerCondition.Axes.None)
            {
                // style can be asked of every element
                return true;
            }

            var type = Type;

            if (type.Isi(CssKeywords.Size))
            {
                return true;
            }
            else if (type.Isi(CssKeywords.InlineSize))
            {
                var physical = IsVertical ? ContainerCondition.Axes.Height : ContainerCondition.Axes.Width;
                return (axes & ~(ContainerCondition.Axes.Inline | physical)) == ContainerCondition.Axes.None;
            }

            return false;
        }

        #endregion

        #region Size

        private Double? GetContentSize(Boolean isWidth)
        {
            var display = GetDisplay();

            if (display is "none" or "contents" or "inline")
            {
                // there is no box that could be contained
                return null;
            }

            // the ancestors are as many as the document is deep, i.e., this must not recurse
            var pending = new Stack<ContainerScope>();
            Double? available = isWidth ? _styles.Device?.ViewPortWidth : _styles.Device?.ViewPortHeight;

            for (var scope = this; scope is not null; scope = scope.Parent)
            {
                if (scope.TryGetKnownSize(isWidth, out var known))
                {
                    available = known;
                    break;
                }

                pending.Push(scope);
            }

            while (pending.Count > 0)
            {
                var scope = pending.Pop();
                available = scope.GetSizeFromStyle(isWidth, available);

                if (isWidth)
                {
                    scope._width = available;
                    scope._hasWidth = true;
                }
                else
                {
                    scope._height = available;
                    scope._hasHeight = true;
                }
            }

            return available;
        }

        private Boolean TryGetKnownSize(Boolean isWidth, out Double? size)
        {
            size = isWidth ? _width : _height;

            if (isWidth ? _hasWidth : _hasHeight)
            {
                return true;
            }
            else if (Element.Owner?.Context?.GetContainerSizeProvider() is { } provider && provider.TryGetContentSize(Element, out var width, out var height))
            {
                size = isWidth ? width : height;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets the size of the content box as far as it follows from the style and the size of
        /// the containing block, without knowing the content (or a flex or grid layout).
        /// </summary>
        private Double? GetSizeFromStyle(Boolean isWidth, Double? available)
        {
            var display = GetDisplay();

            if (display == "none")
            {
                return null;
            }
            else if (display is "contents" or "inline")
            {
                // the boxes in there have the same containing block
                return available;
            }

            var position = Style.GetPropertyValue(PropertyNames.Position);
            var isInFlow = !position.Isi(CssKeywords.Absolute) && !position.Isi(CssKeywords.Fixed);
            var start = isWidth ? PropertyNames.PaddingLeft : PropertyNames.PaddingTop;
            var end = isWidth ? PropertyNames.PaddingRight : PropertyNames.PaddingBottom;
            // the containing block of other boxes is not the parent
            available = isInFlow ? available : null;
            // percentages of the padding always refer to the width
            var basis = isWidth ? available : null;
            var extra = GetLength(start, basis, 0.0) + GetLength(end, basis, 0.0) +
                (isWidth ? GetBorder(PropertyNames.BorderLeftWidth, PropertyNames.BorderLeftStyle) : GetBorder(PropertyNames.BorderTopWidth, PropertyNames.BorderTopStyle)) +
                (isWidth ? GetBorder(PropertyNames.BorderRightWidth, PropertyNames.BorderRightStyle) : GetBorder(PropertyNames.BorderBottomWidth, PropertyNames.BorderBottomStyle));

            if (extra is null)
            {
                return null;
            }

            var isBorderBox = Style.GetPropertyValue(PropertyNames.BoxSizing).Isi(CssKeywords.BorderBox);
            var inset = isBorderBox ? extra.Value : 0.0;
            var name = isWidth ? PropertyNames.Width : PropertyNames.Height;
            var isAuto = IsAuto(name) || (!isWidth && available is null && GetValue(name) is CssLengthValue { Type: CssLengthValue.Unit.Percent });
            Double? size;

            if (!isAuto)
            {
                size = GetLength(name, available, null) - inset;
            }
            else if (isWidth)
            {
                size = isInFlow && FillsParent(display) ?
                    available - extra - GetLength(PropertyNames.MarginLeft, available, 0.0) - GetLength(PropertyNames.MarginRight, available, 0.0) :
                    null;
            }
            else
            {
                // with size containment a box is laid out as if it was empty
                size = isInFlow && FillsParent(display) && Style.GetPropertyValue(PropertyNames.ContainerType).Isi(CssKeywords.Size) ? 0.0 : null;
            }

            var maximum = isWidth ? PropertyNames.MaxWidth : PropertyNames.MaxHeight;
            var minimum = isWidth ? PropertyNames.MinWidth : PropertyNames.MinHeight;

            if (size is null)
            {
                return null;
            }

            if (!IsAuto(maximum))
            {
                size = GetLength(maximum, available, null) - inset is { } limit ? Math.Min(size.Value, limit) : null;
            }

            if (!IsAuto(minimum))
            {
                size = size is not null && GetLength(minimum, available, null) - inset is { } limit ? Math.Max(size.Value, limit) : null;
            }

            return size is { } result ? Math.Max(0.0, result) : null;
        }

        /// <summary>
        /// Gets if the box is a block box in normal flow, whose auto width is the available one.
        /// </summary>
        private Boolean FillsParent(String display)
        {
            if (display is not ("block" or "flow-root" or "list-item" or "flex" or "grid") || ReplacedElements.Contains(Element.LocalName) ||
                (Style.GetPropertyValue(PropertyNames.Float) is { Length: > 0 } value && !value.Isi(CssKeywords.None)) || IsVertical)
            {
                return false;
            }

            var parent = Parent;

            // the layout of e.g. a flex container decides on the size of its items
            return parent is null || (!parent.IsVertical && parent.GetDisplay() is "block" or "flow-root" or "list-item" or "inline-block" or "inline");
        }

        private String GetDisplay()
        {
            var display = Style.GetPropertyValue(PropertyNames.Display);
            return display.Length > 0 ? display.ToLowerInvariant() : "inline";
        }

        private ICssValue? GetValue(String name)
        {
            var value = Style.GetProperty(name)?.RawValue;
            return value is ICssMultipleValue { Count: 1 } multiple ? multiple[0] : value;
        }

        private Boolean IsAuto(String name)
        {
            var text = Style.GetPropertyValue(name);
            return text.Length == 0 || text.Isi(CssKeywords.Auto) || text.Isi(CssKeywords.None);
        }

        private Double? GetLength(String name, Double? available, Double? auto)
        {
            if (IsAuto(name))
            {
                return auto;
            }

            return GetValue(name) switch
            {
                CssLengthValue { Type: CssLengthValue.Unit.Px } px => px.Value,
                CssLengthValue { Type: CssLengthValue.Unit.Percent } percent => percent.Value * 0.01 * available,
                CssLengthValue { Value: 0.0 } => 0.0,
                _ => null,
            };
        }

        private Double? GetBorder(String width, String style)
        {
            var value = Style.GetPropertyValue(style);

            if (value.Length == 0 || value.Isi(CssKeywords.None) || value.Isi(CssKeywords.Hidden))
            {
                return 0.0;
            }

            // medium
            return GetLength(width, null, 3.0);
        }

        #endregion
    }
}
