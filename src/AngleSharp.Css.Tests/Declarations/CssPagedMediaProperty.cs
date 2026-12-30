namespace AngleSharp.Css.Tests.Declarations
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Css.Values;
    using AngleSharp.Dom;
    using AngleSharp.Text;
    using NUnit.Framework;

    [TestFixture]
    public class CssPagedMediaPropertyTests
    {
        private static string Parse(string source) => new CssParser().ParseStyleSheet(source).ToCss();

        [TestCase("A4", "a4")]
        [TestCase("jis-b5", "jis-b5")]
        [TestCase("landscape", "landscape")]
        [TestCase("A4 landscape", "a4 landscape")]
        [TestCase("portrait letter", "letter portrait")]
        [TestCase("auto", "auto")]
        [TestCase("210mm", "210mm")]
        [TestCase("210mm 297mm", "210mm 297mm")]
        [TestCase("calc(100mm + 1cm) 10in", "calc(100mm + 1cm) 10in")]
        [TestCase("A4 !important", "a4 !important")]
        [TestCase("inherit", "inherit")]
        public void PageSizeIsKept(string value, string expected)
        {
            var css = "@page { size: " + expected + " }";

            Assert.AreEqual(css, Parse("@page { size: " + value + " }"));
            Assert.AreEqual(css, Parse(css));
        }

        [TestCase("foo")]
        [TestCase("A4 A4")]
        [TestCase("portrait landscape")]
        [TestCase("210mm landscape")]
        [TestCase("1mm 2mm 3mm")]
        [TestCase("-1mm")]
        [TestCase("50%")]
        [TestCase("auto landscape")]
        public void InvalidPageSizeIsDropped(string value)
        {
            Assert.AreEqual("@page { margin: 1px }", Parse("@page { margin: 1px; size: " + value + " }"));
        }

        [TestCase("a { size: a4 }", "a { }")]
        [TestCase("@page { @top-left { size: a4 } }", "@page { @top-left { } }")]
        public void PageSizeIsOnlyKnownInPageRules(string source, string expected)
        {
            Assert.AreEqual(expected, Parse(source));
        }

        [Test]
        public void PageSizeCanBeChanged()
        {
            var sheet = new CssParser().ParseStyleSheet("@page { SIZE: a4; margin: 1px }");
            var page = (ICssPageRule)sheet.Rules[0];

            Assert.AreEqual("a4", page.Style.GetPropertyValue("size"));

            page.Style.SetProperty("size", "a3 landscape");
            page.Style.SetProperty("size", "foo");
            Assert.AreEqual("a3 landscape", page.Style.GetPropertyValue("size"));

            page.Style.SetProperty("size", "a3 landscape", "important");
            Assert.AreEqual("important", page.Style.GetPropertyPriority("size"));

            page.Style.CssText = "size: letter; margin: 2px";
            Assert.AreEqual("@page { size: letter; margin: 2px }", sheet.ToCss());

            page.CssText = "@page wide { size: legal }";
            Assert.AreEqual("@page wide { size: legal }", sheet.ToCss());

            page.Style.RemoveProperty("size");
            Assert.AreEqual("@page wide { }", sheet.ToCss());
        }

        [Test]
        public void PageSizeOfTheDeclarationFactoryIsPreferred()
        {
            var factory = new DefaultDeclarationFactory();
            factory.Register("size", new DeclarationInfo("size", new AnyIdentifier()));
            var config = Configuration.Default.WithCss().WithOnly<IDeclarationFactory>(factory);
            var document = "<style>@page { size: tabloid }</style>".ToHtmlDocument(config);

            Assert.AreEqual("@page { size: tabloid }", ((ICssStyleSheet)document.StyleSheets[0]!).ToCss());
        }

        private sealed class AnyIdentifier : IValueConverter
        {
            public ICssValue? Convert(StringSource source) =>
                source.ParseIdent() is { } ident ? new CssIdentifierValue(ident) : null;
        }

        [TestCase("marks", "none", "none")]
        [TestCase("marks", "CROP", "crop")]
        [TestCase("marks", "cross", "cross")]
        [TestCase("marks", "cross crop", "crop cross")]
        [TestCase("bleed", "auto", "auto")]
        [TestCase("bleed", "3mm", "3mm")]
        [TestCase("bleed", "-1pt !important", "-1pt !important")]
        [TestCase("bleed", "calc(1mm + 2mm)", "calc(1mm + 2mm)")]
        [TestCase("bleed", "inherit", "inherit")]
        [TestCase("page-orientation", "upright", "upright")]
        [TestCase("page-orientation", "Rotate-Left", "rotate-left")]
        [TestCase("page-orientation", "rotate-right", "rotate-right")]
        public void PageDescriptorIsKept(string name, string value, string expected)
        {
            var css = "@page :first { " + name + ": " + expected + " }";

            Assert.AreEqual(css, Parse("@page :first { " + name + ": " + value + " }"));
            Assert.AreEqual(css, Parse(css));
        }

        [TestCase("marks: none crop")]
        [TestCase("marks: crop crop")]
        [TestCase("marks: foo")]
        [TestCase("bleed: 10%")]
        [TestCase("bleed: 1mm 2mm")]
        [TestCase("bleed: none")]
        [TestCase("page-orientation: landscape")]
        [TestCase("page-orientation: upright rotate-left")]
        public void InvalidPageDescriptorIsDropped(string declaration)
        {
            Assert.AreEqual("@page { margin: 1px }", Parse("@page { margin: 1px; " + declaration + " }"));
        }

        [TestCase("marks: crop")]
        [TestCase("bleed: 3mm")]
        [TestCase("page-orientation: upright")]
        public void PageDescriptorIsOnlyKnownInPageRules(string declaration)
        {
            Assert.AreEqual("a { }", Parse("a { " + declaration + " }"));
            Assert.AreEqual("@page { @top-left { } }", Parse("@page { @top-left { " + declaration + " } }"));
        }

        [Test]
        public void BreakModesAreKept([Values("break-before", "break-after")] string name, [Values("recto", "verso", "region", "avoid-region", "all")] string value)
        {
            Assert.AreEqual("a { " + name + ": " + value + " }", Parse("a { " + name + ": " + value.ToUpperInvariant() + " }"));
        }

        [TestCase("page-break-before: recto")]
        [TestCase("break-inside: recto")]
        [TestCase("break-inside: all")]
        public void BreakModeOfOtherPropertyIsDropped(string declaration)
        {
            Assert.AreEqual("a { }", Parse("a { " + declaration + " }"));
        }

        [TestCase("element(Header)", "element(Header)")]
        [TestCase("ELEMENT( header , First-Except )", "element(header, first-except)")]
        [TestCase("target-counter(attr(href), page)", "target-counter(attr(href), page)")]
        [TestCase("target-counter( attr( href  url ) , page , Lower-Roman )", "target-counter(attr(href url), page, Lower-Roman)")]
        [TestCase("target-counter(attr(href, URL), page)", "target-counter(attr(href, url), page)")]
        [TestCase("target-counter(attr(href url, '#a'), page)", "target-counter(attr(href url, \"#a\"), page)")]
        [TestCase("target-counter('#a', page)", "target-counter(\"#a\", page)")]
        [TestCase("target-counter(url(#a), page)", "target-counter(url(\"#a\"), page)")]
        [TestCase("target-counters(attr(href), section, '.', decimal)", "target-counters(attr(href), section, \".\", decimal)")]
        [TestCase("target-text(attr(href))", "target-text(attr(href))")]
        [TestCase("target-text(attr(href), FIRST-letter)", "target-text(attr(href), first-letter)")]
        [TestCase("leader(dotted)", "leader(dotted)")]
        [TestCase("leader('. ')", "leader(\". \")")]
        [TestCase("\"p. \" leader(space) target-counter(attr(href), page) counter(page)", "\"p. \" leader(space) target-counter(attr(href), page) counter(page)")]
        public void PagedContentIsKept(string value, string expected)
        {
            var css = "a::after { content: " + expected + " }";

            Assert.AreEqual(css, Parse("a::after { content: " + value + " }"));
            Assert.AreEqual(css, Parse(css));
        }

        [TestCase("element()")]
        [TestCase("element(a, b)")]
        [TestCase("element(a) \"x\"")]
        [TestCase("\"x\" element(a)")]
        [TestCase("target-counter(attr(href))")]
        [TestCase("target-counter(page, attr(href))")]
        [TestCase("target-counter(attr(href), page, decimal, x)")]
        [TestCase("target-counter(attr(href foo), page)")]
        [TestCase("target-counter(attr(), page)")]
        [TestCase("target-counter(attr(, url), page)")]
        [TestCase("target-counter(attr(href,), page)")]
        [TestCase("target-counter(attr(href, foo), page)")]
        [TestCase("target-counter(attr(href), page,)")]
        [TestCase("target-counter(attr(href), page")]
        [TestCase("target-counters(attr(href), section)")]
        [TestCase("target-text(attr(href), last)")]
        [TestCase("leader()")]
        [TestCase("leader(dashed)")]
        [TestCase("leader(dotted, solid)")]
        public void InvalidPagedContentIsDropped(string value)
        {
            var decl = new CssParser().ParseDeclaration("color: red; content: " + value)!;
            Assert.AreEqual("", decl.GetPropertyValue("content"));
        }

        [Test]
        public void PagedContentIsComputedWithoutText()
        {
            var source = "<style>a::after { content: \"p. \" leader(dotted) target-counter(attr(href), page) }</style><a href='#x'>x</a>";
            var document = source.ToHtmlDocument(Configuration.Default.WithCss());
            var style = document.DefaultView!.GetComputedStyle(document.QuerySelector("a")!, "::after");

            Assert.AreEqual("\"p. \" leader(dotted) target-counter(attr(href), page)", style.GetPropertyValue("content"));
        }

        [TestCase("auto", "auto")]
        [TestCase("AUTO", "auto")]
        [TestCase("Wide", "Wide")]
        [TestCase("a\\.b", "a\\.b")]
        [TestCase("inherit", "inherit")]
        public void PageIsKept(string value, string expected)
        {
            Assert.AreEqual("a { page: " + expected + " }", Parse("a { page: " + value + " }"));
        }

        [TestCase("wide tall")]
        [TestCase("1px")]
        [TestCase("\"wide\"")]
        public void InvalidPageIsDropped(string value)
        {
            Assert.AreEqual("a { }", Parse("a { page: " + value + " }"));
        }

        [TestCase("chapter content()", "chapter content(text)")]
        [TestCase("chapter content( )", "chapter content(text)")]
        [TestCase("Chapter content(before)", "Chapter content(before)")]
        [TestCase("a content(), b \"x\" attr(title)", "a content(text), b \"x\" attr(title)")]
        [TestCase("none", "none")]
        [TestCase("NONE", "none")]
        public void StringSetIsKept(string value, string expected)
        {
            Assert.AreEqual("h1 { string-set: " + expected + " }", Parse("h1 { string-set: " + value + " }"));
        }

        [Test]
        public void StringSetWithNoneAsNameIsDropped()
        {
            Assert.AreEqual("h1 { }", Parse("h1 { string-set: none content() }"));
        }

        [TestCase("string(Chapter)", "string(Chapter)")]
        [TestCase("string( chapter , LAST )", "string(chapter, last)")]
        [TestCase("string(chapter, first-except)", "string(chapter, first-except)")]
        [TestCase("\"- \" string(chapter, start) \" -\"", "\"- \" string(chapter, start) \" -\"")]
        public void NamedStringIsKeptInContent(string value, string expected)
        {
            var css = "@page { @top-center { content: " + expected + " } }";

            Assert.AreEqual(css, Parse("@page { @top-center { content: " + value + " } }"));
            Assert.AreEqual(css, Parse(css));
        }

        [TestCase("string()")]
        [TestCase("string(chapter, foo)")]
        [TestCase("string(chapter last)")]
        [TestCase("string(chapter,)")]
        [TestCase("string(chapter")]
        [TestCase("string(\"x\")")]
        [TestCase("string(chapter, foo) open-quote")]
        [TestCase("string(inherit) open-quote")]
        public void InvalidNamedStringIsDropped(string value)
        {
            var decl = new CssParser().ParseDeclaration("color: red; content: " + value)!;
            Assert.AreEqual("", decl.GetPropertyValue("content"));
        }

        [Test]
        public void PageAndStringSetAreComputedAndNotInherited()
        {
            var source = "<style>div { page: Wide; string-set: Title content() }</style><div><p>x</p></div>";
            var document = source.ToHtmlDocument(Configuration.Default.WithCss());
            var div = document.DefaultView!.GetComputedStyle(document.QuerySelector("div")!);
            var p = document.DefaultView!.GetComputedStyle(document.QuerySelector("p")!);

            Assert.AreEqual("Wide", div.GetPropertyValue("page"));
            Assert.AreEqual("Title content(text)", div.GetPropertyValue("string-set"));
            Assert.AreNotEqual("Wide", p.GetPropertyValue("page"));
        }
    }
}
