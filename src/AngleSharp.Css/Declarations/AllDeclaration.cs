#nullable disable
namespace AngleSharp.Css.Declarations
{
    using AngleSharp;
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Css.Values;
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// The shorthand of all properties, which is kept as one declaration. The cascade gives its
    /// keyword to the properties (see StyleCascade).
    /// </summary>
    static class AllDeclaration
    {
        public static String Name = PropertyNames.All;

        public static IValueConverter Converter = new KeywordConverter();

        public static ICssValue InitialValue = null;

        public static PropertyFlags Flags = PropertyFlags.Shorthand;

        /// <summary>
        /// Gets the names of the properties that need a declaration to not have the value of the
        /// parent, or to have it, if nothing is declared.
        /// </summary>
        public static IEnumerable<String> GetNames(Boolean inherited) => inherited ? Names.Inherited : Names.Others;

        /// <summary>
        /// Checks if the shorthand stands for the property with the given name, which has to be a
        /// known one: the number of these is limited.
        /// </summary>
        public static Boolean Covers(String name, IBrowsingContext context) =>
            Covers(name) && context.GetDeclarationInfo(name).Flags != PropertyFlags.Unknown;

        private static Boolean Covers(String name) =>
            !name.StartsWith("--", StringComparison.Ordinal) && !name.Is(PropertyNames.Direction) && !name.Is(PropertyNames.UnicodeBidi);

        // separate, as the factory uses this class
        private static class Names
        {
            private static readonly DefaultDeclarationFactory Factory = new();

            private static readonly DeclarationInfo[] Longhands = Factory.Names
                .Where(m => Covers(m) && !m.Is(Name) && !LogicalProperties.IsLogical(m))
                .Select(Factory.Create)
                .Where(m => m.Longhands.Length == 0)
                .ToArray();

            public static readonly String[] Inherited = Longhands.Where(IsInherited).Select(m => m.Name).ToArray();

            public static readonly String[] Others = Longhands.Where(m => !IsInherited(m)).Select(m => m.Name).ToArray();

            private static Boolean IsInherited(DeclarationInfo info) => (info.Flags & PropertyFlags.Inherited) == PropertyFlags.Inherited;
        }

        private sealed class KeywordConverter : IValueConverter
        {
            public ICssValue Convert(StringSource source)
            {
                var ident = source.ParseIdent();
                return ident.Isi(CssKeywords.Initial) ? new CssInitialValue(null) :
                    ident.Isi(CssKeywords.Inherit) ? CssInheritValue.Instance :
                    ident.Isi(CssKeywords.Unset) ? new CssUnsetValue(null) :
                    CssRevertValue.From(ident);
            }
        }
    }
}
