#nullable disable
namespace AngleSharp.Css.Declarations
{
    using AngleSharp.Css.Converters;
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Css.Values;
    using AngleSharp.Dom;
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    static class ContentDeclaration
    {
        public static String Name = PropertyNames.Content;

        public static IValueConverter Converter = new ContentValueConverter();

        public static ICssValue InitialValue = InitialValues.ContentDecl;

        public static PropertyFlags Flags = PropertyFlags.None;

        /// <summary>
        /// Whether <paramref name="style"/>'s own computed <c>content</c> actually generates content
        /// - used by <see cref="RenderTree.RenderTreeBuilder"/> to decide whether a <c>::before</c>/
        /// <c>::after</c> pseudo-element gets a render-tree node at all (per spec, <c>none</c> and the
        /// initial/unset <c>normal</c> - the only values <see cref="ContentValueConverter"/> parses to
        /// zero modes for - generate no box).
        /// </summary>
        public static Boolean HasContent(ICssStyleDeclaration style) =>
            (style as CssStyleDeclaration)?.GetProperty(Name)?.RawValue is ContentValueConverter.ContentValue value && value.HasContent;

        /// <summary>
        /// Resolves <paramref name="style"/>'s own computed <c>content</c> into its final text against
        /// <paramref name="element"/> (e.g. resolving <c>attr()</c> against a live attribute) - used by
        /// <see cref="RenderTree.RenderTreeBuilder"/> to synthesize a <c>::before</c>/<c>::after</c>
        /// pseudo-element's single generated-content child. Returns an empty string for anything not
        /// itself a parsed <see cref="ContentValueConverter.ContentValue"/> (unset, <c>none</c>, or a
        /// value that failed to parse), matching <see cref="HasContent"/>'s own "no box" gate.
        /// </summary>
        public static String Stringify(ICssStyleDeclaration style, IElement element) =>
            (style as CssStyleDeclaration)?.GetProperty(Name)?.RawValue is ContentValueConverter.ContentValue value ? value.Stringify(element) : String.Empty;

        sealed class ContentValueConverter : IValueConverter
        {
            private static readonly Dictionary<String, ContentMode> ContentModes = new(StringComparer.OrdinalIgnoreCase)
            {
                { CssKeywords.OpenQuote, new OpenQuoteContentMode() },
                { CssKeywords.NoOpenQuote, new NoOpenQuoteContentMode() },
                { CssKeywords.CloseQuote, new CloseQuoteContentMode() },
                { CssKeywords.NoCloseQuote, new NoCloseQuoteContentMode() },
            };

            private static readonly Argument Name = source => source.ParseCustomName();
            private static readonly Argument Text = source => source.ParseString()?.CssString();
            // the one of several values assigned on the page
            private static readonly Argument Position = OneOf(CssKeywords.First, CssKeywords.Start, CssKeywords.Last, CssKeywords.FirstExcept);

            private static readonly Argument AttributeType = OneOf("url", "string");

            private static readonly ContentFunction Element = new(FunctionNames.Element, 1, Name, Position);

            /// <summary>
            /// The functions whose text only the layout of the pages knows, see CSS Generated Content
            /// (for Paged Media).
            /// </summary>
            private static readonly ContentFunction[] Functions =
            {
                new(FunctionNames.String, 1, Name, Position),
                new(FunctionNames.TargetCounter, 2, ParseTarget, Name, Name),
                new(FunctionNames.TargetCounters, 3, ParseTarget, Name, Text, Name),
                new(FunctionNames.TargetText, 1, ParseTarget, OneOf(CssKeywords.Content, CssKeywords.Before, CssKeywords.After, CssKeywords.FirstLetter)),
                new(FunctionNames.Leader, 1, source => Text(source) ?? OneOf(CssKeywords.Dotted, CssKeywords.Solid, CssKeywords.Space)(source)),
            };

            public ICssValue Convert(StringSource source)
            {
                var modes = default(ICssValue[]);

                if (source.IsIdentifier(CssKeywords.Normal))
                {
                    modes = new ICssValue[] { new NormalContentMode() };
                }
                else if (source.IsIdentifier(CssKeywords.None))
                {
                    modes = new ICssValue[] { };
                }
                else if (Element.Parse(source) is { } running)
                {
                    // cannot be combined with other content
                    modes = new ICssValue[] { running };
                }
                else
                {
                    var ms = new List<ICssValue>();

                    while (!source.IsDone)
                    {
                        var t = source.ParseString();

                        if (t != null)
                        {
                            ms.Add(new TextContentMode(t));
                            source.SkipSpacesAndComments();
                            continue;
                        }

                        var u = source.ParseUri();

                        if (u != null)
                        {
                            ms.Add(new UrlContentMode(u));
                            source.SkipSpacesAndComments();
                            continue;
                        }

                        var c = source.ParseCounter();

                        if (c.HasValue)
                        {
                            ms.Add(new CounterContentMode(c.Value));
                            source.SkipSpacesAndComments();
                            continue;
                        }

                        var a = source.ParseAttr();

                        if (a != null)
                        {
                            ms.Add(new AttributeContentMode(a.Attribute));
                            source.SkipSpacesAndComments();
                            continue;
                        }

                        var n = ParseFunction(source);

                        if (n != null)
                        {
                            ms.Add(n);
                            source.SkipSpacesAndComments();
                            continue;
                        }

                        var m = source.ParseStatic(ContentModes);

                        if (m.HasValue)
                        {
                            ms.Add(m.Value);
                            source.SkipSpacesAndComments();
                            continue;
                        }

                        return null;

                    }

                    modes = ms.ToArray();
                }

                if (modes != null)
                {
                    return new ContentValue(modes);
                }

                return null;
            }

            private static FunctionContentMode ParseFunction(StringSource source)
            {
                foreach (var function in Functions)
                {
                    if (function.Parse(source) is { } mode)
                    {
                        return mode;
                    }
                }

                return null;
            }

            /// <summary>
            /// Parses the link to an element, i.e., a string, a url, or the attribute with one.
            /// </summary>
            private static String ParseTarget(StringSource source)
            {
                if (!source.IsFunction(FunctionNames.Attr))
                {
                    return Text(source) ?? source.ParseUri()?.CssText;
                }

                var text = source.ParseCustomName();
                source.SkipSpacesAndComments();

                if (AttributeType(source) is { } type)
                {
                    text = text is null ? null : String.Concat(text, " ", type);
                }

                var end = source.SkipGetSkip();

                if (end == Symbols.Comma)
                {
                    // the fallback, or the type as in older drafts, e.g., attr(href, url)
                    var last = Text(source) ?? AttributeType(source);
                    text = text is null || last is null ? null : String.Concat(text, ", ", last);
                    end = source.SkipGetSkip();
                }

                return text is not null && end == Symbols.RoundBracketClose ? FunctionNames.Attr.CssFunction(text) : null;
            }

            private static Argument OneOf(params String[] keywords) => source =>
            {
                var start = source.Index;
                var ident = source.ParseNormalizedIdent();

                if (ident is not null && Array.IndexOf(keywords, ident) >= 0)
                {
                    return ident;
                }

                source.BackTo(start);
                return null;
            };

            /// <summary>
            /// Parses an argument of a function to its CSS text, or null if it is invalid.
            /// </summary>
            private delegate String Argument(StringSource source);

            /// <summary>
            /// A function with arguments separated by commas, of which the last ones are optional.
            /// </summary>
            private sealed class ContentFunction
            {
                private readonly String _name;
                private readonly Int32 _required;
                private readonly Argument[] _arguments;

                public ContentFunction(String name, Int32 required, params Argument[] arguments)
                {
                    _name = name;
                    _required = required;
                    _arguments = arguments;
                }

                /// <summary>
                /// Parses the function, or gets null and leaves the source where it is.
                /// </summary>
                public FunctionContentMode Parse(StringSource source)
                {
                    var start = source.Index;

                    if (!source.IsFunction(_name))
                    {
                        return null;
                    }

                    var values = new List<String>();

                    foreach (var argument in _arguments)
                    {
                        var value = argument(source);

                        if (value is null)
                        {
                            break;
                        }

                        values.Add(value);
                        var end = source.SkipGetSkip();

                        if (end == Symbols.RoundBracketClose && values.Count >= _required)
                        {
                            return new FunctionContentMode(_name.CssFunction(String.Join(", ", values)));
                        }
                        else if (end != Symbols.Comma)
                        {
                            break;
                        }
                    }

                    source.BackTo(start);
                    return null;
                }
            }

            internal sealed class ContentValue : ICssValue, IEquatable<ContentValue>
            {
                private readonly ICssValue[] _modes;

                public ContentValue(ICssValue[] modes)
                {
                    _modes = modes;
                }

                /// <summary>
                /// Whether this value actually generates content (i.e. was not <c>none</c>, nor the
                /// initial/unset <c>normal</c> - both of which parse to zero modes).
                /// </summary>
                public Boolean HasContent => _modes.Length > 0;

                /// <summary>
                /// Resolves every mode's own text contribution against <paramref name="element"/> and
                /// concatenates them - the same per-mode <see cref="ContentMode.Stringify(IElement)"/>
                /// this converter's modes already implement (e.g. <see cref="AttributeContentMode"/>
                /// reading a live attribute), just not previously reachable from outside this type.
                /// </summary>
                public String Stringify(IElement element) => String.Concat(_modes.OfType<ContentMode>().Select(mode => mode.Stringify(element)));

                public String CssText => _modes.Length == 0 ? CssKeywords.None : _modes.Join(" ");

                public ICssValue Compute(ICssComputeContext context)
                {
                    var modes = _modes.Select(mode => mode.Compute(context)).ToArray();
                    return new ContentValue(modes);
                }
                public Boolean Equals(ContentValue other)
                {
                    var l = _modes.Length;

                    if (l == other._modes.Length)
                    {
                        for (var i = 0; i < l; i++)
                        {
                            var a = _modes[i];
                            var b = other._modes[i];

                            if (!a.Equals(b))
                            {
                                return false;
                            }
                        }

                        return true;
                    }

                    return false;
                }

                Boolean IEquatable<ICssValue>.Equals(ICssValue other) => other is ContentValue value && Equals(value);
            }

            private abstract class ContentMode : ICssValue
            {
                public String CssText => GetCssText();

                public abstract String Stringify(IElement element);

                public abstract String GetCssText();

                ICssValue ICssValue.Compute(ICssComputeContext context) => this;

                public virtual Boolean Equals(ICssValue other) => Object.ReferenceEquals(this, other);
            }

            /// <summary>
            /// Computes to none for the :before and :after pseudo-elements.
            /// </summary>
            private sealed class NormalContentMode : ContentMode
            {
                public override String GetCssText() => CssKeywords.Normal;

                public override String Stringify(IElement element) => String.Empty;
            }

            /// <summary>
            /// The value is replaced by the open quote string from the quotes
            /// property.
            /// </summary>
            private sealed class OpenQuoteContentMode : ContentMode
            {
                public override String GetCssText() => CssKeywords.OpenQuote;

                public override String Stringify(IElement element) => String.Empty;
            }

            /// <summary>
            /// The value is replaced by the close string from the quotes
            /// property.
            /// </summary>
            private sealed class CloseQuoteContentMode : ContentMode
            {
                public override String GetCssText() => CssKeywords.CloseQuote;

                public override String Stringify(IElement element) => String.Empty;
            }

            /// <summary>
            /// Introduces no content, but increments the level of nesting for
            /// quotes.
            /// </summary>
            private sealed class NoOpenQuoteContentMode : ContentMode
            {
                public override String GetCssText() => CssKeywords.NoOpenQuote;

                public override String Stringify(IElement element) => String.Empty;
            }

            /// <summary>
            /// Introduces no content, but decrements the level of nesting for
            /// quotes.
            /// </summary>
            private sealed class NoCloseQuoteContentMode : ContentMode
            {
                public override String GetCssText() => CssKeywords.NoCloseQuote;

                public override String Stringify(IElement element) => String.Empty;
            }

            /// <summary>
            /// Text content.
            /// </summary>
            private sealed class TextContentMode : ContentMode
            {
                private readonly String _text;

                public TextContentMode(String text)
                {
                    _text = text;
                }

                public override String GetCssText() => _text.CssString();

                public override String Stringify(IElement element) => _text;

                public override Boolean Equals(ICssValue other)
                {
                    if (other is TextContentMode o)
                    {
                        return _text.Equals(o._text);
                    }

                    return false;
                }
            }

            /// <summary>
            /// The generated text is the value of all counters with the given name
            /// in scope at this pseudo-element, from outermost to innermost
            /// separated by the specified string.
            /// </summary>
            private sealed class CounterContentMode : ContentMode
            {
                private readonly CssCounterDefinitionValue _counter;

                public CounterContentMode(CssCounterDefinitionValue counter)
                {
                    _counter = counter;
                }

                public override String GetCssText() => _counter.CssText;

                public override String Stringify(IElement element) => String.Empty;

                public override Boolean Equals(ICssValue other)
                {
                    if (other is CounterContentMode o)
                    {
                        return _counter.Equals(o._counter);
                    }

                    return false;
                }
            }

            /// <summary>
            /// The text (or the element) of a function, which only the layout of the pages knows.
            /// </summary>
            private sealed class FunctionContentMode : ContentMode
            {
                private readonly String _text;

                public FunctionContentMode(String text)
                {
                    _text = text;
                }

                public override String GetCssText() => _text;

                public override String Stringify(IElement element) => String.Empty;

                public override Boolean Equals(ICssValue other) => other is FunctionContentMode o && _text.Is(o._text);
            }

            /// <summary>
            /// Returns the value of the element's attribute X as a string. If
            /// there is no attribute X, an empty string is returned.
            /// </summary>
            private sealed class AttributeContentMode : ContentMode
            {
                private readonly String _attribute;

                public AttributeContentMode(String attribute)
                {
                    _attribute = attribute;
                }

                public override String GetCssText() => FunctionNames.Attr.CssFunction(_attribute);

                public override String Stringify(IElement element) => element.GetAttribute(_attribute) ?? String.Empty;

                public override Boolean Equals(ICssValue other)
                {
                    if (other is AttributeContentMode o)
                    {
                        return _attribute.Equals(o._attribute);
                    }

                    return false;
                }
            }

            /// <summary>
            /// The value is a URI that designates an external resource (such as an
            /// image). If the resource or image can't be displayed, it is either
            /// ignored or some placeholder shows up.
            /// </summary>
            private sealed class UrlContentMode : ContentMode
            {
                private readonly CssUrlValue _url;

                public UrlContentMode(CssUrlValue url)
                {
                    _url = url;
                }

                public override String GetCssText() => _url.CssText;

                public override String Stringify(IElement element) => String.Empty;

                public override Boolean Equals(ICssValue other)
                {
                    if (other is UrlContentMode o)
                    {
                        return _url.Equals(o._url);
                    }

                    return false;
                }
            }
        }
    }
}
