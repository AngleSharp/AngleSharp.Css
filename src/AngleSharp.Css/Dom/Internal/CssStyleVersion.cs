namespace AngleSharp.Css.Dom
{
    using AngleSharp.Dom;
    using System;
    using System.Runtime.CompilerServices;
    using System.Threading;

    /// <summary>
    /// The versions of what a cascade could find beyond what the DOM tells (its mutations) and
    /// the signature of a style collection sees (see StyleCollection.HasSameRules). A render
    /// tree reuses the styles of a former render only while they are the same (see
    /// RenderStyleCache), and a change only outdates the styles of what it belongs to:
    /// - a style sheet, for the declarations of its rules, the rules nested in a style rule,
    ///   the selector of a nested rule, and the conditions of rules (which advance the sheets
    ///   importing it, too),
    /// - a document, for an inline style changed without its style attribute changing, and
    ///   for the pseudo-classes forced on its elements.
    /// </summary>
    static class CssStyleVersion
    {
        // an @import chain is not followed beyond (or around)
        private const Int32 MaxImportDepth = 64;

        private static readonly ConditionalWeakTable<IDocument, Counter> Documents = new();
        private static readonly Counter Properties = new();

        /// <summary>
        /// Gets the version of the properties of all rules and inline styles that were changed
        /// themselves instead of being replaced: the explicit styles share these with the rules,
        /// so comparing them with a former one does not tell (see RenderStyleCache).
        /// </summary>
        public static Int64 OfProperties => Properties.Value;

        /// <summary>
        /// Marks a property as changed itself.
        /// </summary>
        public static void AdvanceProperties() => Properties.Advance();

        /// <summary>
        /// Gets the current version of the document.
        /// </summary>
        public static Int64 Of(IDocument document) =>
            Documents.TryGetValue(document, out var counter) ? counter.Value : 0;

        /// <summary>
        /// Gets the current version of the style sheet.
        /// </summary>
        public static Int64 Of(ICssStyleSheet sheet) => sheet is CssStyleSheet css ? css.Version : 0;

        /// <summary>
        /// Marks the styles computed for the document as outdated.
        /// </summary>
        public static void Advance(IDocument? document)
        {
            if (document is not null)
            {
                Documents.GetValue(document, _ => new Counter()).Advance();
            }
        }

        /// <summary>
        /// Marks the styles computed with the style sheet (or a sheet importing it) as outdated.
        /// </summary>
        public static void Advance(ICssStyleSheet? sheet)
        {
            for (var depth = 0; sheet is not null && depth < MaxImportDepth; depth++)
            {
                (sheet as CssStyleSheet)?.AdvanceVersion();
                sheet = sheet.OwnerRule?.Owner;
            }
        }

        /// <summary>
        /// Marks the styles computed with the style sheet of the rule as outdated.
        /// </summary>
        public static void Advance(ICssRule? rule) => Advance(rule?.Owner);

        private sealed class Counter
        {
            private Int64 _value;

            public Int64 Value => Interlocked.Read(ref _value);

            public void Advance() => Interlocked.Increment(ref _value);
        }
    }
}
