namespace AngleSharp.Css.Values
{
    using AngleSharp.Css.Dom;
    using System;
    using System.Linq;
    using AngleSharp.Text;

    sealed class CssComputeContext : ICssComputeContext, ILocalComputeContext, IInheritingComputeContext, IFontComputeContext, ISubstitutingComputeContext, IContainerComputeContext
    {
        private readonly IRenderDevice _device;
        private readonly IBrowsingContext? _context;
        private readonly CssCustomPropertyResolver _variables;
        private readonly ICssProperties? _parent;
        private readonly Func<ContainerScope?>? _getContainers;
        private Double? _fontSize;
        private Double? _lineHeight;
        private Double? _containerInline;
        private Double? _containerBlock;
        // the font size and the line height may resolve a custom property differently (see ResolveFor)
        private CssSubstitutionBudget? _budget;
        private CssSubstitutionBudget? _fontSizeBudget;
        private CssSubstitutionBudget? _lineHeightBudget;

        public CssComputeContext(IRenderDevice device, IBrowsingContext? context, ICssProperties properties, ICssProperties? parent = null, CssPropertyRegistry? registry = null, Func<ContainerScope?>? getContainers = null)
        {
            _device = device ?? new DefaultRenderDevice();
            _context = context;
            _parent = parent;
            _getContainers = getContainers;
            Properties = properties;
            Registry = registry;
            // the resolver computes registered custom properties against this context, but only
            // once it is constructed (resolving them before gives the specified values)
            _variables = new CssCustomPropertyResolver(properties, parent, registry, this);
        }

        /// <summary>
        /// Gets the registered custom properties (@property), if any.
        /// </summary>
        public CssPropertyRegistry? Registry { get; }

        public ICssProperties Properties { get; }

        public IRenderDevice Device => _device;

        public IBrowsingContext? Context => _context;

        public IValueConverter? Converter => null;

        // the resolver is created last, i.e., while it substitutes nothing can be resolved here
        public ICssValue? Resolve(String name) => _variables?.Resolve(name);

        /// <summary>
        /// Resolves a custom property for the given property of the element. The font size and
        /// the line height cannot use one that depends on them, see
        /// CssCustomPropertyResolver.ResolveForFontSize and ResolveForLineHeight.
        /// </summary>
        internal ICssValue? ResolveFor(String propertyName, String name) =>
            propertyName.Is(PropertyNames.FontSize) ? ResolveForFontSize(name) :
            propertyName.Is(PropertyNames.LineHeight) ? ResolveForLineHeight(name) :
            Resolve(name);

        private ICssValue? ResolveForFontSize(String name) => _variables?.ResolveForFontSize(name);

        private ICssValue? ResolveForLineHeight(String name) => _variables?.ResolveForLineHeight(name);

        public String? Substitute(CssVariableValue value, String propertyName)
        {
            // while the resolver is created nothing is known yet, which must not be remembered
            if (_variables is null)
            {
                return value.Substitute(Resolve);
            }

            return propertyName.Is(PropertyNames.FontSize) ?
                (_fontSizeBudget ??= new CssSubstitutionBudget()).Substitute(value, ResolveForFontSize) :
                propertyName.Is(PropertyNames.LineHeight) ?
                (_lineHeightBudget ??= new CssSubstitutionBudget()).Substitute(value, ResolveForLineHeight) :
                (_budget ??= new CssSubstitutionBudget()).Substitute(value, Resolve);
        }

        public ICssValue? InheritedValue(String name) => _parent is CssStyleDeclaration parent
            ? parent.GetDeclaration(name)?.RawValue
            : _parent?.FirstOrDefault(m => m.Name == name)?.RawValue;

        /// <summary>
        /// Gets if a container unit was computed, i.e., if the style depends on the size of an
        /// ancestor beyond its computed style.
        /// </summary>
        public Boolean HasReadContainer { get; private set; }

        /// <summary>
        /// Each axis has its own query container, the nearest ancestor that has containment for
        /// it. Without one the small viewport is taken (CSS Conditional 5, container relative
        /// lengths), as when the size of the container is not known without a layout.
        /// </summary>
        public Double? GetContainerSize(CssLengthValue.Unit unit)
        {
            HasReadContainer = true;

            return unit switch
            {
                CssLengthValue.Unit.Cqw => GetContainerSize(ContainerCondition.Axes.Width),
                CssLengthValue.Unit.Cqh => GetContainerSize(ContainerCondition.Axes.Height),
                CssLengthValue.Unit.Cqi => ContainerInline,
                CssLengthValue.Unit.Cqb => ContainerBlock,
                CssLengthValue.Unit.Cqmin => ContainerInline is { } x && ContainerBlock is { } y ? Math.Min(x, y) : null,
                CssLengthValue.Unit.Cqmax => ContainerInline is { } x && ContainerBlock is { } y ? Math.Max(x, y) : null,
                _ => null,
            };
        }

        private Double? ContainerInline => _containerInline ??= GetContainerSize(ContainerCondition.Axes.Inline);

        private Double? ContainerBlock => _containerBlock ??= GetContainerSize(ContainerCondition.Axes.Block);

        private Double? GetContainerSize(ContainerCondition.Axes axis)
        {
            var container = _getContainers?.Invoke()?.FindContainer(String.Empty, axis);
            var isWidth = axis switch
            {
                ContainerCondition.Axes.Width => true,
                ContainerCondition.Axes.Height => false,
                _ => (axis == ContainerCondition.Axes.Inline) != (container?.IsVertical ?? IsVertical),
            };
            var size = isWidth ? container?.GetContentWidth() : container?.GetContentHeight();

            if (size is null)
            {
                var viewport = isWidth ? _device.RenderWidth : _device.RenderHeight;
                // a device without a size cannot resolve it, as for the viewport units
                return viewport > 0 ? viewport : null;
            }

            return size;
        }

        private Boolean IsVertical
        {
            get
            {
                var declared = Properties is CssStyleDeclaration properties ? properties.GetDeclaration(PropertyNames.WritingMode)?.Compute(this).RawValue : null;
                var mode = (declared is null or ICssSpecialValue ? InheritedValue(PropertyNames.WritingMode) : declared)?.CssText;
                return ContainerScope.IsVerticalMode(mode);
            }
        }

        public Double ParentFontSize => ToPixels(InheritedValue(PropertyNames.FontSize)) ?? DefaultFontSize;

        public Double FontSize
        {
            get
            {
                if (!_fontSize.HasValue)
                {
                    // The font size of the element is computed against the font size of the parent.
                    var declared = Properties is CssStyleDeclaration properties
                        ? properties.GetDeclaration(PropertyNames.FontSize)
                        : Properties.FirstOrDefault(m => m.Name == PropertyNames.FontSize);
                    var computed = declared?.Compute(this).RawValue;
                    _fontSize = computed is CssInitialValue ? DefaultFontSize : ToPixels(computed) ?? ParentFontSize;
                }

                return _fontSize.Value;
            }
        }

        public Double RootFontSize => _parent is null ? FontSize : (_parent as CssStyleDeclaration)?.RootFontSize ?? DefaultFontSize;

        // rem in the font-size of the root refers to the initial font size (CSS Values 4, 6.1.1)
        public Double FontSizeRemBase => _parent is null ? DefaultFontSize : RootFontSize;

        public Double ParentLineHeight => ToLineHeight(InheritedValue(PropertyNames.LineHeight), ParentFontSize) ?? CssLengthValue.NormalLineHeight * ParentFontSize;

        public Double LineHeight
        {
            get
            {
                if (!_lineHeight.HasValue)
                {
                    var declared = Properties is CssStyleDeclaration properties
                        ? properties.GetDeclaration(PropertyNames.LineHeight)
                        : Properties.FirstOrDefault(m => m.Name == PropertyNames.LineHeight);
                    // an inherited number is multiplied with the font size of this element
                    _lineHeight = ToLineHeight(declared?.Compute(this).RawValue, FontSize) ??
                        ToLineHeight(InheritedValue(PropertyNames.LineHeight), FontSize) ??
                        CssLengthValue.NormalLineHeight * FontSize;
                }

                return _lineHeight.Value;
            }
        }

        public Double RootLineHeight => _parent is null ? LineHeight : (_parent as CssStyleDeclaration)?.RootLineHeight ?? CssLengthValue.NormalLineHeight * DefaultFontSize;

        // as for rem, on the root itself they refer to the initial values
        public Double LineHeightRlhBase => _parent is null ? CssLengthValue.NormalLineHeight * DefaultFontSize : RootLineHeight;

        public Boolean IsRootVertical => _parent is null ? IsVertical : (_parent as CssStyleDeclaration)?.IsRootVertical ?? false;

        private static Double? ToLineHeight(ICssValue? value, Double fontSize) => value switch
        {
            CssInitialValue => CssLengthValue.NormalLineHeight * fontSize,
            CssConstantValue<CssLengthValue> constant => ToLineHeight(constant.Value, fontSize),
            CssLengthValue length when Double.IsNaN(length.Value) => CssLengthValue.NormalLineHeight * fontSize,
            CssLengthValue { Type: CssLengthValue.Unit.None } number => number.Value * fontSize,
            CssNumberValue number => number.Value * fontSize,
            _ => ToPixels(value),
        };

        private Double DefaultFontSize => _device.FontSize > 0 ? _device.FontSize : 16.0;

        private static Double? ToPixels(ICssValue? value) =>
            value is CssLengthValue length && length.Type == CssLengthValue.Unit.Px ? length.Value : null;
    }

}
