#nullable enable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Serializes a block that holds declarations as well as rules, in their order (CSSOM,
    /// serialize a CSS rule). A formatter only knows blocks of either declarations or rules.
    /// </summary>
    static class NestedBlock
    {
        /// <summary>
        /// Serializes the declarations, if any, followed by the rules.
        /// </summary>
        public static String ToCss(IStyleFormatter formatter, CssStyleDeclaration? style, IEnumerable<IStyleFormattable> rules) =>
            ToCss(formatter, style?.ToCssBlock(formatter), style is { Length: > 0 }, rules);

        /// <summary>
        /// Serializes the block of the declarations, if any, followed by the rules.
        /// </summary>
        /// <param name="formatter">The formatter to use.</param>
        /// <param name="leading">The block of the declarations, if there can be any.</param>
        /// <param name="hasLeading">If that block holds declarations.</param>
        /// <param name="rules">The rules in the block.</param>
        public static String ToCss(IStyleFormatter formatter, String? leading, Boolean hasLeading, IEnumerable<IStyleFormattable> rules)
        {
            var blocks = new List<String>();
            var run = new List<IStyleFormattable>();
            // the number of blocks is small, but they need to know what they hold
            var isDeclarations = new List<Boolean>();

            if (hasLeading && leading is not null)
            {
                Add(leading, true);
            }

            foreach (var rule in rules)
            {
                if (rule is CssStyleRule { Selector: NestedDeclarationsSelector } declarations)
                {
                    AddRun();
                    Add(declarations.Style.ToCssBlock(formatter), true);
                }
                else
                {
                    run.Add(rule);
                }
            }

            AddRun();

            return blocks.Count switch
            {
                0 => leading ?? formatter.BlockRules(run),
                1 => blocks[0],
                _ => Join(blocks, isDeclarations),
            };

            void AddRun()
            {
                if (run.Count > 0)
                {
                    Add(formatter.BlockRules(run), false);
                    run.Clear();
                }
            }

            void Add(String block, Boolean holdsDeclarations)
            {
                // the formatter may leave out what is empty
                if (block.Length > 0)
                {
                    blocks.Add(block);
                    isDeclarations.Add(holdsDeclarations);
                }
            }
        }

        /// <summary>
        /// Makes one block of the given ones, by leaving out the brackets between them.
        /// </summary>
        private static String Join(List<String> blocks, List<Boolean> isDeclarations)
        {
            var result = new StringBuilder();

            for (var i = 0; i < blocks.Count; i++)
            {
                var block = blocks[i];
                var start = i == 0 ? 0 : block.IndexOf(Symbols.CurlyBracketOpen) + 1;
                var end = block.Length;

                if (i < blocks.Count - 1 && block[end - 1] == Symbols.CurlyBracketClose)
                {
                    end = Math.Max(start, TrimEnd(block, end - 1));
                }

                result.Append(block, start, end - start);

                if (i < blocks.Count - 1 && isDeclarations[i] && end > start && block[end - 1] != Symbols.Semicolon)
                {
                    result.Append(Symbols.Semicolon);
                }
            }

            return result.ToString();
        }

        private static Int32 TrimEnd(String block, Int32 end)
        {
            while (end > 0 && block[end - 1].IsSpaceCharacter())
            {
                end--;
            }

            return end;
        }
    }
}
