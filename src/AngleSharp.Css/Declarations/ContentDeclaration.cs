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

            private static readonly HashSet<String> StringPositions = new(StringComparer.Ordinal)
            {
                CssKeywords.First,
                CssKeywords.Start,
                CssKeywords.Last,
                CssKeywords.FirstExcept,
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

                        var n = ParseNamedString(source);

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

            /// <summary>
            /// Parses string(name) or string(name, position), see CSS Generated Content for Paged Media.
            /// </summary>
            private static StringContentMode ParseNamedString(StringSource source)
            {
                var start = source.Index;

                if (!source.IsFunction(FunctionNames.String))
                {
                    return null;
                }

                var name = source.ParseCustomName();
                var position = default(String);
                var f = source.SkipGetSkip();

                if (f == Symbols.Comma)
                {
                    position = source.ParseNormalizedIdent();
                    f = source.SkipGetSkip();

                    if (position is null || !StringPositions.Contains(position))
                    {
                        name = null;
                    }
                }

                if (name is null || f != Symbols.RoundBracketClose)
                {
                    source.BackTo(start);
                    return null;
                }

                return new StringContentMode(name, position);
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
            /// The value of a named string (see string-set) on the page, which only the
            /// layout of the pages knows.
            /// </summary>
            private sealed class StringContentMode : ContentMode
            {
                private readonly String _name;
                private readonly String _position;

                public StringContentMode(String name, String position)
                {
                    _name = name;
                    _position = position;
                }

                public override String GetCssText() =>
                    FunctionNames.String.CssFunction(_position is null ? _name : String.Concat(_name, ", ", _position));

                public override String Stringify(IElement element) => String.Empty;

                public override Boolean Equals(ICssValue other) =>
                    other is StringContentMode o && _name.Is(o._name) && _position.Is(o._position);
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
