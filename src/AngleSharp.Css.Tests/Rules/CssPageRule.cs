namespace AngleSharp.Css.Tests.Rules
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public class CssPageRuleTests
    {
        [Test]
        public void SemiColonsShouldNotMissInPageRule_Issue135()
        {
            var html = "<html><body><style>@page { margin-top: 25mm; margin-right: 25mm }</style></body></html>";
            var document = html.ToHtmlDocument(Configuration.Default.WithCss());
            var styleSheet = document.StyleSheets.OfType<ICssStyleSheet>().First();
            var css = styleSheet.ToCss();

            Assert.AreEqual("@page { margin-top: 25mm; margin-right: 25mm }", css);
        }

        [Test]
        public void PageRuleShouldRecombineShorthandDeclaration_Issue135()
        {
            var html = "<html><body><style>@page { margin: 25mm }</style></body></html>";
            var document = html.ToHtmlDocument(Configuration.Default.WithCss());
            var styleSheet = document.StyleSheets.OfType<ICssStyleSheet>().First();
            var css = styleSheet.ToCss();

            Assert.AreEqual("@page { margin: 25mm }", css);
        }

        [TestCase(":first", ":first")]
        [TestCase(":LEFT", ":left")]
        [TestCase(":right", ":right")]
        [TestCase(":blank:first", ":blank:first")]
        [TestCase("toc", "toc")]
        [TestCase("Toc:first", "Toc:first")]
        [TestCase("--x", "--x")]
        [TestCase("toc , index:blank,:left", "toc, index:blank, :left")]
        [TestCase("/* a */ :first /* b */", ":first")]
        [TestCase("a\\.b:first", "a\\.b:first")]
        public void PageSelectorIsKept(string selector, string expected)
        {
            var sheet = new CssParser().ParseStyleSheet("@page " + selector + " { margin: 1px }");
            var css = "@page " + expected + " { margin: 1px }";

            Assert.AreEqual(expected, ((ICssPageRule)sheet.Rules[0]).SelectorText);
            Assert.AreEqual(css, sheet.ToCss());
            Assert.AreEqual(css, new CssParser().ParseStyleSheet(css).ToCss());
        }

        [TestCase(":foo")]
        [TestCase(":first,")]
        [TestCase(",:first")]
        [TestCase("toc :first")]
        [TestCase(": first")]
        [TestCase(":")]
        [TestCase("1x")]
        public void PageRuleWithInvalidSelectorDoesNotApplyToAllPages(string selector)
        {
            var source = "@page " + selector + " { margin: 1px; @top-left { width: 1px } } b { width: 2px }";
            var tolerant = new CssParser(new CssParserOptions { IsToleratingInvalidSelectors = true });

            Assert.AreEqual("b { width: 2px }", new CssParser().ParseStyleSheet(source).ToCss());
            Assert.AreEqual(selector, ((ICssPageRule)tolerant.ParseStyleSheet(source).Rules[0]).SelectorText.Trim());
        }

        [TestCase("@page { margin: 1px }")]
        [TestCase("@page{ margin: 1px }")]
        [TestCase("@page /* x */ { margin: 1px }")]
        public void PageRuleWithoutSelectorIsKept(string source)
        {
            Assert.AreEqual("@page { margin: 1px }", new CssParser().ParseStyleSheet(source).ToCss());
        }

        [Test]
        public void PageSelectorCanBeChanged()
        {
            var sheet = new CssParser().ParseStyleSheet("@page :first { margin: 1px }");
            var page = (ICssPageRule)sheet.Rules[0];

            page.SelectorText = ":foo";
            Assert.AreEqual(":first", page.SelectorText);
            page.SelectorText = "toc:left";
            Assert.AreEqual("@page toc:left { margin: 1px }", sheet.ToCss());
            page.SelectorText = "";
            Assert.AreEqual("@page { margin: 1px }", sheet.ToCss());
        }

        [Test]
        public void PageSelectorsAreOrderedByTheirSpecificity()
        {
            Priority Get(string selector) => ((ICssPageRule)new CssParser().ParseStyleSheet("@page " + selector + " { }").Rules[0]).Selector.Specificity;

            Assert.IsTrue(Get(":first") > Get(":left:right"));
            Assert.IsTrue(Get("toc") > Get(":first:blank"));
            Assert.AreEqual(Get("toc"), Get(":left, toc"));
        }

        [Test]
        public void MarginBoxesAreKept()
        {
            var sheet = new CssParser().ParseStyleSheet("@page { @Top-Left { content: \"x\"; width: 1px } margin: 2px; @bottom-right-corner { content: \"y\" } } b { width: 3px }");
            var page = (ICssPageRule)sheet.Rules[0];

            Assert.AreEqual(2, sheet.Rules.Length);
            Assert.AreEqual(2, page.Rules.Length);
            Assert.AreEqual("2px", page.Style.GetMargin());

            var margin = (ICssMarginRule)page.Rules[0];
            Assert.AreEqual(CssRuleType.Margin, margin.Type);
            Assert.AreEqual("top-left", margin.Name);
            Assert.AreEqual("1px", margin.Style.GetWidth());
            Assert.AreSame(page, margin.Parent);

            Assert.AreEqual("@page { margin: 2px; @top-left { content: \"x\"; width: 1px } @bottom-right-corner { content: \"y\" } }", page.CssText);
            Assert.AreEqual(page.CssText, new CssParser().ParseStyleSheet(page.CssText).ToCss());
        }

        [TestCase("@top-left;")]
        [TestCase("@top-left x { width: 1px }")]
        [TestCase("@top-foo { width: 1px }")]
        [TestCase("@media all { @top-left { width: 1px } }")]
        public void WhatIsNoMarginBoxIsSkipped(string content)
        {
            var sheet = new CssParser().ParseStyleSheet("@page { " + content + " margin: 2px; @top-right { width: 3px } } b { width: 4px }");
            Assert.AreEqual(2, sheet.Rules.Length);
            Assert.AreEqual("@page { margin: 2px; @top-right { width: 3px } }", sheet.Rules[0].CssText);
        }

        [Test]
        public void MarginBoxesAreMinified()
        {
            var sheet = new CssParser().ParseStyleSheet("@page { @top-left { width: 1px } @top-right { } } @page { @top-left { } }");
            Assert.AreEqual("@page{@top-left{width:1px}}", sheet.ToCss(new MinifyStyleFormatter()));
        }

        [Test]
        public void MarginBoxesCanBeChanged()
        {
            var sheet = new CssParser().ParseStyleSheet("@page { margin: 1px }");
            var page = (ICssPageRule)sheet.Rules[0];

            page.Insert("@top-left { width: 2px }", 0);
            page.Insert("@top-right { width: 3px }", 1);
            Assert.AreEqual("@page { margin: 1px; @top-left { width: 2px } @top-right { width: 3px } }", sheet.ToCss());

            page.Rules[0].CssText = "@top-center { height: 4px }";
            page.RemoveAt(1);
            Assert.AreEqual("@page { margin: 1px; @top-center { height: 4px } }", sheet.ToCss());

            page.CssText = "@page { margin: 5px; @bottom-left { width: 5px } }";
            Assert.AreEqual("@page { margin: 5px; @bottom-left { width: 5px } }", sheet.ToCss());

            Assert.Throws<DomException>(() => page.Insert("a { width: 1px }", 0));
            Assert.Throws<DomException>(() => page.Insert("margin: 1px", 0));
            Assert.Throws<DomException>(() => page.Insert("@top-left { } } a { width: 1px", 0));
        }

        [Test]
        public void MarginBoxesDoNotStyleElements()
        {
            var document = "<style>@page { @top-left { color: red } }</style><p>x</p>".ToHtmlDocument(Configuration.Default.WithCss());
            var style = document.DefaultView!.GetComputedStyle(document.QuerySelector("p")!);
            Assert.AreNotEqual("rgba(255, 0, 0, 1)", style.GetColor());
        }
    }
}
