namespace AngleSharp.Css.Tests.Styling
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System.Linq;

    /// <summary>
    /// The `all` shorthand resets every property but `direction`, `unicode-bidi`, and the custom
    /// ones (CSS Cascade 5, 3.2).
    /// </summary>
    [TestFixture]
    public class AllPropertyTests
    {
        private const string Red = "rgba(255, 0, 0, 1)";
        private const string Green = "rgba(0, 128, 0, 1)";
        private const string Lime = "rgba(0, 255, 0, 1)";
        private const string Black = "rgba(0, 0, 0, 1)";

        private static string Parse(string css) => new CssParser().ParseStyleSheet(css).ToCss();

        private static string Get(string css, string property, string body = "<div id=t>x</div>")
        {
            var document = $"<!doctype html><style>{css}</style><body>{body}".ToHtmlDocument(Configuration.Default.WithCss());
            return document.DefaultView!.GetComputedStyle(document.GetElementById("t")!).GetPropertyValue(property);
        }

        [TestCase("a { all: unset }", "a { all: unset }")]
        [TestCase("a { all: INITIAL !important }", "a { all: initial !important }")]
        [TestCase("a { all: inherit }", "a { all: inherit }")]
        [TestCase("a { all: revert }", "a { all: revert }")]
        [TestCase("a { all: revert-layer }", "a { all: revert-layer }")]
        [TestCase("a { color: red; all: unset; color: lime }", "a { all: unset; color: rgba(0, 255, 0, 1) }")]
        [TestCase("a { all: unset; color: red; all: revert }", "a { all: revert }")]
        [TestCase("a { margin: 1px; --x: 1; direction: rtl; all: unset }", "a { --x: 1; direction: rtl; all: unset }")]
        [TestCase("a { width: 1px !important; height: 2px; all: unset }", "a { width: 1px !important; all: unset }")]
        [TestCase("a { all: unset !important; all: initial }", "a { all: unset !important }")]
        [TestCase("a { all: unset !important; color: red; overflow: hidden; margin: 1px; --x: 1 }", "a { all: unset !important; --x: 1 }")]
        [TestCase("a { all: unset !important; color: red !important }", "a { all: unset !important; color: rgba(255, 0, 0, 1) !important }")]
        [TestCase("a { all: red }", "a { }")]
        [TestCase("a { all: unset unset }", "a { }")]
        public void DeclarationIsKept(string css, string expected)
        {
            Assert.AreEqual(expected, Parse(css));
            Assert.AreEqual(expected, Parse(expected));
        }

        [Test]
        public void DeclarationGivesTheValueOfTheOthers()
        {
            var style = ((ICssStyleRule)new CssParser().ParseStyleSheet("a { all: unset; width: 1px }").Rules[0]).Style;

            Assert.AreEqual("unset", style.GetAll());
            Assert.AreEqual("unset", style.GetColor());
            Assert.AreEqual("unset", style.GetMargin());
            Assert.AreEqual("1px", style.GetWidth());
            Assert.AreEqual("a { all: unset; width: 1px }", style.Parent!.CssText);
            Assert.AreEqual("", style.GetDirection());
            Assert.AreEqual("", style.GetPropertyValue("--x"));

            style.SetProperty("border-top-width", "1px");
            Assert.AreEqual("", style.GetBorder());
            Assert.AreEqual("", style.GetBorderWidth());
            Assert.AreEqual("unset", style.GetBorderColor());

            style.RemoveProperty("all");
            Assert.AreEqual("", style.GetColor());

            style.CssText = "color: red; all: initial";
            Assert.AreEqual("initial", style.GetColor());
        }

        [TestCase("initial", "color", Black)]
        [TestCase("initial", "display", "inline")]
        [TestCase("initial", "margin-left", "0px")]
        [TestCase("initial", "--x", "1")]
        [TestCase("initial", "direction", "rtl")]
        [TestCase("inherit", "color", Red)]
        [TestCase("inherit", "display", "block")]
        [TestCase("inherit", "margin-left", "7px")]
        [TestCase("inherit", "padding-top", "3px")]
        [TestCase("inherit", "--x", "1")]
        [TestCase("unset", "color", Red)]
        [TestCase("unset", "display", "inline")]
        [TestCase("unset", "margin-left", "0px")]
        [TestCase("unset", "direction", "rtl")]
        [TestCase("revert", "color", Red)]
        [TestCase("revert", "display", "block")]
        [TestCase("revert", "margin-left", "0px")]
        [TestCase("revert-layer", "color", Lime)]
        [TestCase("revert-layer", "display", "flex")]
        public void PropertiesAreReset(string keyword, string property, string expected)
        {
            var css = "body { color: red; margin: 7px; padding: 3px } @layer a { #t { color: lime; display: flex } } " +
                "#t { margin-left: 5px; color: blue; display: inline-block; --x: 1; direction: rtl } #t { all: " + keyword + " }";
            Assert.AreEqual(expected, Get(css, property));
        }

        [TestCase("#t { all: unset; color: lime }", "color", Lime)]
        [TestCase("#t { color: lime; all: unset }", "color", Red)]
        [TestCase("#t { all: unset } div { color: lime }", "color", Red)]
        [TestCase("div { all: unset } #t { color: lime }", "color", Lime)]
        [TestCase("#t { color: lime !important } #t { all: unset }", "color", Lime)]
        [TestCase("#t { all: unset !important } #t { color: lime }", "color", Red)]
        [TestCase("#t { all: unset !important; color: lime }", "color", Red)]
        [TestCase("#t { all: initial } #t { all: revert-layer }", "color", Red)]
        [TestCase("@layer a { #t { all: initial } } #t { all: revert-layer }", "color", Black)]
        [TestCase("@layer a { #t { all: initial } } #t { color: revert-layer }", "color", Black)]
        [TestCase("@layer a { #t { color: lime } } @layer b { #t { all: revert-layer } } #t { width: 1px }", "color", Lime)]
        [TestCase("#t { overflow: hidden } #t { all: unset }", "overflow-x", "visible")]
        [TestCase("#t { all: inherit } #t { overflow: hidden }", "overflow-x", "hidden")]
        [TestCase("#t { overflow-x: scroll } #t { all: unset; overflow: hidden }", "overflow-x", "hidden")]
        [TestCase("#t { all: inherit; margin-inline-start: 5px }", "margin-left", "5px")]
        [TestCase("#t { margin-inline-start: 5px } #t { all: unset }", "margin-left", "0px")]
        [TestCase("#t { margin-inline-start: 5px; all: unset; margin-left: 3px }", "margin-left", "3px")]
        [TestCase("#t { font-size: 40px; width: 1em; all: unset; width: 2em }", "width", "32px")]
        [TestCase("#t { border: 1px solid red } #t { all: revert }", "border-top-style", "none")]
        public void DeclarationTakesPartInTheCascade(string css, string property, string expected)
        {
            Assert.AreEqual(expected, Get("body { color: red; margin: 0 } " + css, property));
        }

        [TestCase("#t { all: unset; margin-left: 3px; margin-inline-start: 5px }", "margin-left", "3px")]
        [TestCase("#t { all: unset; margin-left: 3px; margin-inline-start: 5px }", "margin-right", "5px")]
        [TestCase("#t { all: unset; margin-inline-start: 5px; margin-right: 3px }", "margin-right", "3px")]
        [TestCase("#t { all: inherit; margin-inline-start: 5px }", "margin-right", "5px")]
        [TestCase("#t { all: inherit; margin-inline-start: 5px }", "margin-left", "7px")]
        [TestCase("#t { margin-inline-start: 5px } #t { all: inherit }", "margin-right", "7px")]
        [TestCase("#t { writing-mode: vertical-rl } #t { all: unset; margin-inline-start: 5px; margin-right: 3px }", "margin-right", "3px")]
        [TestCase("#t { writing-mode: vertical-rl } #t { margin-block-start: 5px; all: unset; margin-block-start: 6px }", "margin-top", "6px")]
        public void LogicalPropertiesAreResetInTheInheritedDirection(string css, string property, string expected)
        {
            Assert.AreEqual(expected, Get("body { margin: 7px; direction: rtl } " + css, property));
        }

        [TestCase("all: unset", "color", Red)]
        [TestCase("all: revert-layer", "color", Lime)]
        public void InlineDeclarationIsApplied(string style, string property, string expected)
        {
            Assert.AreEqual(expected, Get("body { color: red } div { color: lime }", property, $"<div id=t style='{style}'>x</div>"));
        }

        [TestCase("unset", "auto")]
        [TestCase("revert", "auto")]
        [TestCase("revert-layer", "20px")]
        public void PresentationalHintsAreReset(string keyword, string expected)
        {
            Assert.AreEqual(expected, Get("img { all: " + keyword + " }", "width", "<img id=t width=20>"));
        }

        [Test]
        public void HostIsReset()
        {
            var document = "<!doctype html><style>section { all: unset }</style><section id=t></section>".ToHtmlDocument(Configuration.Default.WithCss());
            var host = document.GetElementById("t")!;
            host.AttachShadow(ShadowRootMode.Open).InnerHtml = "<style>:host { color: green; display: flex !important }</style>";
            var style = document.DefaultView!.GetComputedStyle(host);
            Assert.AreNotEqual(Green, style.GetColor());
            Assert.AreEqual("flex", style.GetDisplay());
        }

        [Test]
        public void ComputedStyleDoesNotHaveTheShorthand()
        {
            var document = "<!doctype html><style>#t { all: initial }</style><div id=t>x</div>".ToHtmlDocument(Configuration.Default.WithCss());
            var collection = document.DefaultView!.GetStyleCollection(new DefaultRenderDevice());
            Assert.IsFalse(collection.ComputeDeclarations(document.GetElementById("t")!).Any(m => m.Name == "all"));
        }

        [Test]
        public void KeywordsAreSupported()
        {
            Assert.AreEqual(Lime, Get("@supports (all: revert) { div { color: lime } }", "color"));
        }
    }
}
