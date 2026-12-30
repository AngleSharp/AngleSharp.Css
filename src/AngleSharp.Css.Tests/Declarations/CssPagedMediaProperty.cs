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
        [TestCase("revert")]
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
