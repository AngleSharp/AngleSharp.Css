#nullable enable
namespace AngleSharp.Css.Parser
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Parses the query of a @container rule.
    /// </summary>
    static class ContainerConditionParser
    {
        /// <summary>
        /// Parses the query.
        /// </summary>
        /// <returns>The condition, or null if the syntax is invalid.</returns>
        public static ContainerCondition? Parse(String text)
        {
            var source = new StringSource(text);
            source.SkipSpacesAndComments();
            var condition = ParseCondition(source, 0, false);
            source.SkipSpacesAndComments();
            return source.IsDone ? condition : null;
        }

        private static ContainerCondition? ParseCondition(StringSource source, Int32 depth, Boolean isStyle)
        {
            // Syntax (likewise for <style-query>):
            // <container-query> = not <query-in-parens> | <query-in-parens> [ [ and <query-in-parens> ]* | [ or <query-in-parens> ]* ]

            var pos = source.Index;

            if (source.IsIdentifier(CssKeywords.Not))
            {
                source.SkipSpacesAndComments();
                var inner = ParseInParens(source, depth, isStyle);

                if (inner is null)
                {
                    source.BackTo(pos);
                    return null;
                }

                return new ContainerCondition.Not(inner);
            }

            var first = ParseInParens(source, depth, isStyle);

            if (first is null)
            {
                return null;
            }

            var isOr = false;
            var conditions = default(List<ContainerCondition>);

            while (true)
            {
                pos = source.Index;
                source.SkipSpacesAndComments();

                if (conditions is null && source.IsIdentifier(CssKeywords.Or))
                {
                    isOr = true;
                }
                else if (!source.IsIdentifier(isOr ? CssKeywords.Or : CssKeywords.And))
                {
                    break;
                }

                source.SkipSpacesAndComments();
                var next = ParseInParens(source, depth, isStyle);

                if (next is null)
                {
                    source.BackTo(pos);
                    break;
                }

                conditions ??= new List<ContainerCondition> { first };
                conditions.Add(next);
            }

            return conditions is null ? first : new ContainerCondition.Group(conditions, isOr);
        }

        private static ContainerCondition? ParseInParens(StringSource source, Int32 depth, Boolean isStyle)
        {
            // Syntax:
            // <query-in-parens> = ( <container-query> ) | ( <size-feature> ) | style( <style-query> ) | <general-enclosed>

            var pos = source.Index;
            // each nested condition recurses, so beyond the limit it is not known
            var canNest = depth < ValueNesting.Limit;

            if (source.Current == Symbols.RoundBracketOpen)
            {
                if (canNest)
                {
                    source.SkipCurrentAndSpaces();

                    if (Close(source, ParseCondition(source, depth + 1, isStyle)) is { } condition)
                    {
                        return condition;
                    }

                    source.BackTo(pos);
                }

                if (isStyle)
                {
                    source.SkipCurrentAndSpaces();

                    if (Close(source, ParseStyleFeature(source)) is { } feature)
                    {
                        return feature;
                    }

                    source.BackTo(pos);
                }
                else if (source.ParseMediaFeature() is { } medium)
                {
                    foreach (var feature in medium.Features)
                    {
                        if (feature is MediaFeature size)
                        {
                            return new ContainerCondition.Size(size);
                        }
                    }
                }

                source.BackTo(pos);
            }
            else if (source.ParseIdent() is { } name && source.Current == Symbols.RoundBracketOpen)
            {
                var start = source.Index;

                if (!isStyle && canNest && name.Isi("style"))
                {
                    source.SkipCurrentAndSpaces();
                    var content = source.Index;
                    var condition = Close(source, ParseCondition(source, depth + 1, true));

                    if (condition is null)
                    {
                        source.BackTo(content);
                        condition = Close(source, ParseStyleFeature(source));
                    }

                    if (condition is not null)
                    {
                        return condition;
                    }
                }

                source.BackTo(start);
            }
            else
            {
                source.BackTo(pos);
                return null;
            }

            source.Next();

            if (SkipContent(source) && source.Current == Symbols.RoundBracketClose)
            {
                source.Next();
                return new ContainerCondition.Unknown();
            }

            source.BackTo(pos);
            return null;
        }

        private static ContainerCondition? Close(StringSource source, ContainerCondition? condition)
        {
            if (condition is not null)
            {
                source.SkipSpacesAndComments();

                if (source.Current == Symbols.RoundBracketClose)
                {
                    source.Next();
                    return condition;
                }
            }

            return null;
        }

        private static ContainerCondition? ParseStyleFeature(StringSource source)
        {
            // Syntax:
            // <style-feature> = <custom-property-name> [ : <declaration-value> ]?

            var name = source.ParseCustomIdent();
            var value = default(String);

            if (name is null)
            {
                return null;
            }

            source.SkipSpacesAndComments();

            if (source.Current == Symbols.Colon)
            {
                source.SkipCurrentAndSpaces();
                var start = source.Index;

                if (!SkipContent(source))
                {
                    return null;
                }

                value = source.Content.Substring(start, source.Index - start).Trim();
            }

            // the browsers support no other properties
            return name.StartsWith("--", StringComparison.Ordinal) ? new ContainerCondition.Style(name, value) : new ContainerCondition.Unknown();
        }

        /// <summary>
        /// Goes to the bracket closing the current one, where strings, escapes, and comments
        /// are skipped, and other brackets have to be balanced.
        /// </summary>
        private static Boolean SkipContent(StringSource source)
        {
            var open = new Stack<Char>();

            while (!source.IsDone)
            {
                var c = source.Current;

                switch (c)
                {
                    case Symbols.DoubleQuote:
                    case Symbols.SingleQuote:
                        while (source.Next() != c)
                        {
                            if (source.IsDone)
                            {
                                return false;
                            }
                            else if (source.Current == Symbols.ReverseSolidus)
                            {
                                source.Next();
                            }
                        }

                        break;
                    case Symbols.ReverseSolidus:
                        source.Next();
                        break;
                    case Symbols.Solidus when source.Peek() == Symbols.Asterisk:
                        source.SkipSpacesAndComments();
                        continue;
                    case Symbols.RoundBracketOpen:
                        open.Push(Symbols.RoundBracketClose);
                        break;
                    case Symbols.SquareBracketOpen:
                        open.Push(Symbols.SquareBracketClose);
                        break;
                    case Symbols.CurlyBracketOpen:
                        open.Push(Symbols.CurlyBracketClose);
                        break;
                    case Symbols.RoundBracketClose:
                    case Symbols.SquareBracketClose:
                    case Symbols.CurlyBracketClose:
                        if (open.Count == 0)
                        {
                            return c == Symbols.RoundBracketClose;
                        }
                        else if (open.Pop() != c)
                        {
                            return false;
                        }

                        break;
                }

                source.Next();
            }

            return false;
        }
    }
}
