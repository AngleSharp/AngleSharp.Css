namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Values;
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Maps the flow-relative (logical) properties, e.g. padding-inline-start, to the physical
    /// ones they stand for in the writing mode and direction of the element (CSS Logical
    /// Properties 1 §4). A logical property and its physical counterpart share one cascade: the
    /// one declared later wins, unless only the other one is important.
    /// </summary>
    static class LogicalProperties
    {
        private static readonly Dictionary<String, SideMapping> Sides = CreateSides();

        private static readonly Dictionary<String, SizeMapping> Sizes = new(StringComparer.OrdinalIgnoreCase)
        {
            { PropertyNames.InlineSize, new SizeMapping("", true) },
            { PropertyNames.BlockSize, new SizeMapping("", false) },
            { PropertyNames.MinInlineSize, new SizeMapping("min-", true) },
            { PropertyNames.MinBlockSize, new SizeMapping("min-", false) },
            { PropertyNames.MaxInlineSize, new SizeMapping("max-", true) },
            { PropertyNames.MaxBlockSize, new SizeMapping("max-", false) },
        };

        /// <summary>
        /// Checks if the property with the given name stands for a physical one.
        /// </summary>
        public static Boolean IsLogical(String name) => Sides.ContainsKey(name) || Sizes.ContainsKey(name);

        /// <summary>
        /// Applies the logical properties of the given (cascaded) declarations, which are in
        /// cascade order, to their physical counterparts.
        /// </summary>
        public static void Apply(CssStyleDeclaration declarations, ICssComputeContext context)
        {
            List<ICssProperty>? logical = null;
            var locals = declarations.GetLocalDeclarations();

            // logical properties are not inherited, so only the local declarations matter
            foreach (var property in locals)
            {
                if (Sides.ContainsKey(property.Name) || Sizes.ContainsKey(property.Name))
                {
                    (logical ??= new List<ICssProperty>()).Add(property);
                }
            }

            // most elements have none (and the order of thousands of custom properties is not needed)
            if (logical is null)
            {
                return;
            }

            var order = new Dictionary<String, Int32>(StringComparer.OrdinalIgnoreCase);

            foreach (var property in locals)
            {
                order[property.Name] = order.Count;
            }

            var flow = new Flow(declarations);

            foreach (var property in logical)
            {
                var physical = flow.GetPhysicalName(property.Name)!;
                var existing = order.TryGetValue(physical, out var physicalIndex) ? declarations.GetProperty(physical) : null;

                if (existing is null || (property.IsImportant == existing.IsImportant ? order[property.Name] > physicalIndex : property.IsImportant))
                {
                    var info = context.Context.GetDeclarationInfo(physical);
                    // a value from a shorthand with var() is picked from it by the logical name
                    var value = property.RawValue is CssChildValue ? property.Compute(context).RawValue : property.RawValue;

                    if (existing is not null)
                    {
                        declarations.RemoveProperty(existing);
                    }

                    declarations.AddProperty(new CssProperty(physical, info.Converter, info.Flags, value, property.IsImportant));
                }
            }
        }

        private static Dictionary<String, SideMapping> CreateSides()
        {
            var sides = new Dictionary<String, SideMapping>(StringComparer.OrdinalIgnoreCase);

            AddGroup("margin-", "margin-", "");
            AddGroup("padding-", "padding-", "");
            AddGroup("inset-", "", "");
            AddGroup("scroll-margin-", "scroll-margin-", "");
            AddGroup("scroll-padding-", "scroll-padding-", "");
            AddGroup("border-", "border-", "-width");
            AddGroup("border-", "border-", "-style");
            AddGroup("border-", "border-", "-color");

            return sides;

            void AddGroup(String logicalPrefix, String physicalPrefix, String suffix)
            {
                foreach (var side in new[] { "block-start", "block-end", "inline-start", "inline-end" })
                {
                    sides[logicalPrefix + side + suffix] = new SideMapping(physicalPrefix, side, suffix);
                }
            }
        }

        /// <summary>
        /// The writing mode and direction the given declarations have.
        /// </summary>
        public readonly record struct Flow
        {
            private readonly Boolean _isVertical;
            private readonly Boolean _isBlockFromLeft;
            private readonly Boolean _isInlineReversed;

            public Flow(CssStyleDeclaration declarations)
            {
                var writingMode = declarations.GetPropertyValue(PropertyNames.WritingMode);
                _isVertical = writingMode.StartsWith("vertical", StringComparison.OrdinalIgnoreCase) ||
                    writingMode.StartsWith("sideways", StringComparison.OrdinalIgnoreCase) ||
                    writingMode.StartsWith("tb", StringComparison.OrdinalIgnoreCase);
                _isBlockFromLeft = writingMode.EndsWith("-lr", StringComparison.OrdinalIgnoreCase);
                _isInlineReversed = declarations.GetPropertyValue(PropertyNames.Direction).Isi(CssKeywords.Rtl) != writingMode.Isi("sideways-lr");
            }

            /// <summary>
            /// Gets the physical property the logical one stands for, or null for another property.
            /// </summary>
            public String? GetPhysicalName(String name)
            {
                if (Sides.TryGetValue(name, out var side))
                {
                    return side.Prefix + MapSide(side.Side) + side.Suffix;
                }

                return Sizes.TryGetValue(name, out var size) ? size.Prefix + (size.IsInline != _isVertical ? "width" : "height") : null;
            }

            // the inline axis runs left to right (top to bottom when vertical) unless reversed by rtl
            private String MapSide(String side) => side switch
            {
                "block-start" => !_isVertical ? "top" : _isBlockFromLeft ? "left" : "right",
                "block-end" => !_isVertical ? "bottom" : _isBlockFromLeft ? "right" : "left",
                "inline-start" => _isVertical ? (_isInlineReversed ? "bottom" : "top") : (_isInlineReversed ? "right" : "left"),
                _ => _isVertical ? (_isInlineReversed ? "top" : "bottom") : (_isInlineReversed ? "left" : "right"),
            };
        }

        private readonly struct SideMapping
        {
            public SideMapping(String prefix, String side, String suffix)
            {
                Prefix = prefix;
                Side = side;
                Suffix = suffix;
            }

            public String Prefix { get; }
            public String Side { get; }
            public String Suffix { get; }
        }

        private readonly struct SizeMapping
        {
            public SizeMapping(String prefix, Boolean isInline)
            {
                Prefix = prefix;
                IsInline = isInline;
            }

            public String Prefix { get; }
            public Boolean IsInline { get; }
        }
    }
}
