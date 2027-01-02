#nullable enable
namespace AngleSharp.Css
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Values;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    static class DeclarationInfoExtensions
    {
        public static IEnumerable<String> GetMappings(this DeclarationInfo info) =>
            info.Longhands.Length > 0 ? info.Longhands : Enumerable.Repeat(info.Name, 1);

        public static ICssValue? Collapse(this DeclarationInfo info, IDeclarationFactory factory, ICssValue[] longhands)
        {
            var initial = true;
            var unset = true;
            var child = true;
            var inherit = true;
            var revert = true;

            foreach (var longhand in longhands)
            {
                initial = initial && longhand is CssInitialValue;
                unset = unset && longhand is CssUnsetValue;
                child = child && longhand is CssChildValue;
                inherit = inherit && longhand is CssInheritValue;
                revert = revert && longhand is CssRevertValue && ReferenceEquals(longhand, longhands[0]);
            }

            if (initial)
            {
                return new CssInitialValue(info.InitialValue);
            }
            else if (unset)
            {
                return new CssUnsetValue(info.InitialValue);
            }
            else if (inherit)
            {
                return CssInheritValue.Instance;
            }
            else if (revert)
            {
                return longhands[0];
            }
            else if (child)
            {
                return ((CssChildValue)longhands[0]).Parent;
            }

            return info.Aggregator?.Merge(longhands);
        }

        public static IEnumerable<T> NotNull<T>(this IEnumerable<T?> enumerable)
            where T : class => enumerable.Where(e => e is not null).Select(e => e!);

        public static ICssValue[]? Expand(this DeclarationInfo info, IDeclarationFactory factory, ICssValue value)
        {
            var longhands = info.Longhands;

            if (value is ICssRawValue || value is CssChildValue)
            {
                var child = new CssChildValue(value, shorthandName: info.Name);
                return Enumerable
                    .Repeat(child, longhands.Length)
                    .ToArray();
            }
            else if (value is CssInitialValue)
            {
                return longhands
                    .Select(name => new CssInitialValue(factory.Create(name)?.InitialValue))
                    .OfType<ICssValue>()
                    .ToArray();
            }
            else if (value is CssInheritValue or CssRevertValue)
            {
                return Enumerable
                    .Repeat(value, longhands.Length)
                    .ToArray();
            }
            else if (value is CssUnsetValue)
            {
                return longhands
                    .Select(name => new CssUnsetValue(factory.Create(name)?.InitialValue))
                    .OfType<ICssValue>()
                    .ToArray();
            }

            return info.Aggregator?.Split(value);
        }
    }
}
