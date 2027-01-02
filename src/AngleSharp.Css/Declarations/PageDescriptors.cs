namespace AngleSharp.Css.Declarations
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// The descriptors of @page. They are no properties, i.e., they are not registered in the
    /// declaration factory, and unknown in all other rules.
    /// </summary>
    static class PageDescriptors
    {
        private static readonly Dictionary<String, DeclarationInfo> Infos = new(StringComparer.OrdinalIgnoreCase)
        {
            { PageSizeDeclaration.Name, new(PageSizeDeclaration.Name, PageSizeDeclaration.Converter, PageSizeDeclaration.Flags, PageSizeDeclaration.InitialValue) },
            { PageMarksDeclaration.Name, new(PageMarksDeclaration.Name, PageMarksDeclaration.Converter, PageMarksDeclaration.Flags, PageMarksDeclaration.InitialValue) },
            { PageBleedDeclaration.Name, new(PageBleedDeclaration.Name, PageBleedDeclaration.Converter, PageBleedDeclaration.Flags, PageBleedDeclaration.InitialValue) },
            { PageOrientationDeclaration.Name, new(PageOrientationDeclaration.Name, PageOrientationDeclaration.Converter, PageOrientationDeclaration.Flags, PageOrientationDeclaration.InitialValue) },
        };

        /// <summary>
        /// Gets the descriptor with the given name, or null if there is none.
        /// </summary>
        public static DeclarationInfo? Get(String name) => Infos.TryGetValue(name, out var info) ? info : null;
    }
}
