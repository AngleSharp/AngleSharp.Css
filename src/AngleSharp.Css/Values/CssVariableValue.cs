namespace AngleSharp.Css.Values
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Css.Parser.Tokens;
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;
    using System.Text;

    // A flat token stream keeps both dependency discovery and nested fallback
    // substitution off the CLR stack. Strings, URLs and comments are opaque.
    sealed class CssVariableValue
    {
        private readonly List<CssToken> _tokens = new();
        private readonly Dictionary<Int32, Reference> _references = new();

        public CssVariableValue(String text)
        {
            Text = text;
            var tokenizer = new CssTokenizer(new TextSource(text));
            var blocks = new Stack<Int32>();
            var ends = new Dictionary<Int32, Int32>();

            while (true)
            {
                var token = tokenizer.Get();

                if (token.Type == CssTokenType.EndOfFile)
                {
                    break;
                }

                var index = _tokens.Count;
                _tokens.Add(token);

                if (IsOpen(token.Type))
                {
                    blocks.Push(index);
                }
                else if (IsClose(token.Type) && blocks.Count > 0)
                {
                    var start = blocks.Pop();
                    IsValid &= Matches(_tokens[start].Type, token.Type);
                    ends[start] = index;
                }
            }

            // CSS syntax closes outstanding blocks at EOF. Keep the original
            // text for CSSOM serialization, including incomplete URL strings.
            while (blocks.Count > 0)
            {
                var start = blocks.Pop();
                ends[start] = _tokens.Count;
                _tokens.Add(new CssToken(CloseType(_tokens[start].Type), String.Empty)
                {
                    Position = new TextPosition(0, 0, text.Length + 1),
                });
            }

            for (var i = 0; i < _tokens.Count; i++)
            {
                var token = _tokens[i];

                if (token.Type == CssTokenType.Function && token.Data.Equals(FunctionNames.Var, StringComparison.OrdinalIgnoreCase))
                {
                    var name = SkipTrivia(i + 1);
                    var separator = SkipTrivia(name + 1);
                    var valid = ends.TryGetValue(i, out var end) &&
                        name < end && _tokens[name].Type == CssTokenType.Ident &&
                        _tokens[name].Data.StartsWith("--", StringComparison.Ordinal) &&
                        _tokens[name].Data.Length > 2 &&
                        (separator == end || _tokens[separator].Type == CssTokenType.Comma);

                    IsValid &= valid;

                    if (valid)
                    {
                        _references.Add(i, new Reference(_tokens[name].Data, end, separator < end ? separator + 1 : -1));
                    }
                }
            }
        }

        public String Text { get; }

        public Boolean IsValid { get; } = true;

        public Boolean HasReferences => _references.Count > 0;

        public IEnumerable<String> Dependencies
        {
            get
            {
                foreach (var reference in _references.Values)
                {
                    yield return reference.Name;
                }
            }
        }

        public String? Keyword
        {
            get
            {
                var index = SkipTrivia(0);
                return index < _tokens.Count && _tokens[index].Type == CssTokenType.Ident &&
                    SkipTrivia(index + 1) == _tokens.Count ? _tokens[index].Data : null;
            }
        }

        public String? Substitute(Func<String, ICssValue?> resolve) => Substitute(resolve, new CssSubstitutionBudget());

        /// <summary>
        /// Substitutes the references, which fails if the result is longer than the budget allows.
        /// </summary>
        public String? Substitute(Func<String, ICssValue?> resolve, CssSubstitutionBudget budget)
        {
            if (!IsValid)
            {
                return null;
            }

            if (!HasReferences)
            {
                return Text;
            }

            // substituted for every element using the value; the builder is taken while in use
            var result = t_builder ?? new StringBuilder();
            t_builder = null;
            result.Clear();
            Stack<Int32>? fallbacks = null;
            var cursor = 0;
            var text = Substitute(resolve, budget, result, ref fallbacks, ref cursor);
            budget.Spend(Math.Max(result.Length, text?.Length ?? 0));
            t_builder = result.Capacity <= MaxPooledCapacity ? result : null;
            return text;
        }

        // one per thread, as Substitute is called for many elements on several threads
        [ThreadStatic]
        private static StringBuilder? t_builder;

        private const Int32 MaxPooledCapacity = 4096;

        private String? Substitute(Func<String, ICssValue?> resolve, CssSubstitutionBudget budget, StringBuilder result, ref Stack<Int32>? fallbacks, ref Int32 cursor)
        {
            var maxLength = budget.Limit;

            for (var i = 0; i < _tokens.Count; i++)
            {
                if (fallbacks is { Count: > 0 } && fallbacks.Peek() == i)
                {
                    if (!Append(result, maxLength, cursor, Offset(i)) || !Separate(result, maxLength, CharAt(EndOffset(i))))
                    {
                        return null;
                    }

                    cursor = EndOffset(i);
                    fallbacks.Pop();
                }
                else if (_references.TryGetValue(i, out var reference))
                {
                    if (!Append(result, maxLength, cursor, Offset(i)))
                    {
                        return null;
                    }

                    var value = resolve(reference.Name);

                    if (value is not null)
                    {
                        var text = budget.GetText(reference.Name, value);

                        // just the reference, e.g. `color: var(--text)`: there is nothing to copy
                        if (i == 0 && Offset(i) == 0 && EndOffset(reference.End) == Text.Length)
                        {
                            return text.Length <= maxLength ? text.Trim() : null;
                        }

                        if (!Separate(result, maxLength, text.Length > 0 ? text[0] : Symbols.EndOfFile) || text.Length > maxLength - result.Length)
                        {
                            return null;
                        }

                        result.Append(text);
                        cursor = EndOffset(reference.End);
                        i = reference.End;

                        if (!Separate(result, maxLength, CharAt(cursor)))
                        {
                            return null;
                        }
                    }
                    else if (reference.Fallback >= 0)
                    {
                        cursor = Offset(reference.Fallback - 1) + 1;

                        if (!Separate(result, maxLength, CharAt(cursor)))
                        {
                            return null;
                        }

                        i = reference.Fallback - 1;
                        (fallbacks ??= new Stack<Int32>()).Push(reference.End);
                    }
                    else
                    {
                        return null;
                    }
                }
            }

            return Append(result, maxLength, cursor, Text.Length) ? result.ToString().Trim() : null;
        }

        private Boolean Append(StringBuilder result, Int32 maxLength, Int32 start, Int32 end)
        {
            var length = end - start;

            if (length > maxLength - result.Length)
            {
                return false;
            }

            result.Append(Text, start, length);
            return true;
        }

        private static Boolean Separate(StringBuilder result, Int32 maxLength, Char next)
        {
            if (result.Length > 0 && WouldMerge(result[result.Length - 1], next))
            {
                if (result.Length > maxLength - 4)
                {
                    return false;
                }

                // Substitution must not turn adjacent tokens into a new token
                // (for example, var(--number)px must not become a dimension).
                result.Append("/**/");
            }

            return true;
        }

        private Int32 Offset(Int32 index) => _tokens[index].Position.Position - 1;

        private Int32 EndOffset(Int32 index) => Math.Min(Offset(index) + 1, Text.Length);

        private Char CharAt(Int32 index) => index < Text.Length ? Text[index] : Symbols.EndOfFile;

        /// <summary>
        /// Whether the two characters could be part of the same token (e.g. a number and a unit,
        /// or the slash and asterisk of a comment), only then a separator is needed between them.
        /// </summary>
        private static Boolean WouldMerge(Char before, Char after) =>
            IsTokenCharacter(before) && IsTokenCharacter(after) || (before == Symbols.Solidus && after == Symbols.Asterisk);

        private static Boolean IsTokenCharacter(Char c) =>
            c != Symbols.EndOfFile && (c.IsLetter() || c.IsDigit() || c >= 0x80 || c is '-' or '_' or '.' or '%' or '#' or '@' or '+' or '\\');

        private Int32 SkipTrivia(Int32 index)
        {
            while (index < _tokens.Count && (_tokens[index].Type == CssTokenType.Whitespace || _tokens[index].Type == CssTokenType.Comment))
            {
                index++;
            }

            return index;
        }

        private static Boolean IsOpen(CssTokenType type) =>
            type == CssTokenType.Function || type == CssTokenType.RoundBracketOpen ||
            type == CssTokenType.SquareBracketOpen || type == CssTokenType.CurlyBracketOpen;

        private static Boolean IsClose(CssTokenType type) =>
            type == CssTokenType.RoundBracketClose || type == CssTokenType.SquareBracketClose ||
            type == CssTokenType.CurlyBracketClose;

        private static CssTokenType CloseType(CssTokenType type) =>
            type == CssTokenType.SquareBracketOpen ? CssTokenType.SquareBracketClose :
            type == CssTokenType.CurlyBracketOpen ? CssTokenType.CurlyBracketClose : CssTokenType.RoundBracketClose;

        private static Boolean Matches(CssTokenType open, CssTokenType close) => CloseType(open) == close;

        private readonly struct Reference
        {
            public Reference(String name, Int32 end, Int32 fallback)
            {
                Name = name;
                End = end;
                Fallback = fallback;
            }

            public String Name { get; }
            public Int32 End { get; }
            public Int32 Fallback { get; }
        }
    }
}
