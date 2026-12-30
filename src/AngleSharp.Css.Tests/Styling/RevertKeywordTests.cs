namespace AngleSharp.Css.Tests.Styling
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// The keywords rolling back the cascade: `revert` to the user agent's styles, and
    /// `revert-layer` to the previous cascade layer (CSS Cascade 5, 7.3).
    /// </summary>
    [TestFixture]
    public class RevertKeywordTests
    {
        private const string Red = "rgba(255, 0, 0, 1)";
        private const string Green = "rgba(0, 128, 0, 1)";
        private const string Black = "rgba(0, 0, 0, 1)";

        private static async Task<string> GetAsync(string css, string property, string body)
        {
            var context = BrowsingContext.New(Configuration.Default.WithCss());
            var document = await context.OpenAsync(req => req.Content($"<!doctype html><style>{css}</style>{body}"));
            return document.DefaultView!.GetComputedStyle(document.GetElementById("t")!).GetPropertyValue(property);
        }

        [TestCase("a { color: revert }")]
        [TestCase("a { color: revert-layer !important }")]
        [TestCase("a { margin: revert }")]
        [TestCase("a { --x: revert }")]
        [TestCase("a { overflow: revert-layer }")]
        [TestCase("a { order: revert }")]
        public void KeywordsAreKept(string css)
        {
            Assert.AreEqual(css, new CssParser().ParseStyleSheet(css).ToCss());
        }

        [Test]
        public void KeywordsAreGivenToTheLonghands()
        {
            var style = new CssParser().ParseDeclaration("margin: Revert; border: revert-layer")!;
            Assert.AreEqual("revert", style.GetPropertyValue("margin-left"));
            Assert.AreEqual("revert-layer", style.GetPropertyValue("border-top-width"));
        }

        [TestCase("a { color: revert red }")]
        [TestCase("a { margin: 1px revert }")]
        public void KeywordsAreOnlyValidOnTheirOwn(string css)
        {
            Assert.AreEqual("a { }", new CssParser().ParseStyleSheet(css).ToCss());
        }

        // the user agent has `div { display: block }`
        [TestCase("#t { display: inline } #t { display: revert }", "block")]
        [TestCase("#t { display: revert } #t { display: flex }", "flex")]
        [TestCase("#t { display: revert } div { display: inline }", "block")]
        [TestCase("#t { display: inline !important } #t { display: revert }", "inline")]
        [TestCase("#t { display: inline !important } #t { display: revert !important }", "block")]
        [TestCase("@layer a { #t { display: inline } } #t { display: revert }", "block")]
        [TestCase("@layer a { #t { display: revert } } @layer b { #t { display: revert-layer } }", "block")]
        [TestCase("#t { display: revert-layer }", "block")]
        public async Task DisplayIsRolledBack(string css, string expected)
        {
            Assert.AreEqual(expected, await GetAsync(css, "display", "<div id=t>x</div>"));
        }

        // nothing is left: behaves as unset
        [TestCase("div { color: green } p { color: red } p { color: revert }", "color", Green)]
        [TestCase("div { width: 5px } p { width: 3px } p { width: revert }", "width", "auto")]
        [TestCase("div { --x: 1 } p { --x: 2 } p { --x: revert }", "--x", "1")]
        [TestCase("p { --x: 2 } p { --x: revert }", "--x", "")]
        [TestCase("@property --x { syntax: \"<number>\"; inherits: false; initial-value: 7 } div { --x: 1 } p { --x: revert }", "--x", "7")]
        public async Task WithoutAnotherDeclarationTheValueIsUnset(string css, string property, string expected)
        {
            Assert.AreEqual(expected, await GetAsync(css, property, "<div><p id=t>x</p></div>"));
        }

        [TestCase("@layer a { p { color: green } } @layer b { p { color: red } p { color: revert-layer } }", Green)]
        [TestCase("@layer a { p { color: green } } @layer b { p { color: revert-layer } p { color: red } }", Red)]
        [TestCase("@layer a { p { color: green } } p { color: red } p { color: revert-layer }", Green)]
        [TestCase("@layer a { p { color: green } } @layer b { p { color: revert-layer } } @layer c { p { color: revert-layer } }", Green)]
        [TestCase("@layer a { p { color: red } } @layer b { p { color: revert } } @layer c { p { color: revert-layer } }", Black)]
        [TestCase("@layer a { p { color: green } @layer x { p { color: red } } } p { color: revert-layer }", Green)]
        [TestCase("@layer a { p { color: green } } p { @layer b { color: red; color: revert-layer } }", Green)]
        // the important declarations have the reversed order
        [TestCase("@layer a { p { color: revert-layer !important } } @layer b { p { color: green !important } }", Green)]
        [TestCase("@layer a { p { color: revert-layer !important } } @layer b { p { color: red } } p { color: green }", Green)]
        [TestCase("@layer a { p { color: green } } @layer b { p { color: revert-layer !important; } #t { color: red } }", Green)]
        public async Task LayersAreRolledBack(string css, string expected)
        {
            Assert.AreEqual(expected, await GetAsync(css, "color", "<p id=t>x</p>"));
        }

        [TestCase("p { color: green }", "color: revert-layer", Green)]
        [TestCase("p { color: red }", "color: revert", Black)]
        [TestCase("p { color: green }", "color: red; color: revert-layer !important", Green)]
        public async Task InlineStyleIsALayerOnItsOwn(string css, string style, string expected)
        {
            Assert.AreEqual(expected, await GetAsync(css, "color", $"<p id=t style='{style}'>x</p>"));
        }

        [TestCase("img { width: revert-layer }", "20px")]
        [TestCase("img { width: revert }", "auto")]
        public async Task PresentationalHintsAreRevertedAsAuthorStyles(string css, string expected)
        {
            Assert.AreEqual(expected, await GetAsync(css, "width", "<img id=t width=20>"));
        }

        // the user agent has `p { margin: 1em 0 }`
        [TestCase("* { margin: 0 } p { margin-block: revert }", "margin-top", "16px")]
        [TestCase("p { margin-block-start: revert }", "margin-top", "16px")]
        [TestCase("p { margin-inline-start: revert; margin-left: 5px }", "margin-left", "5px")]
        [TestCase("p { margin-left: 5px; margin-inline-start: revert }", "margin-left", "0px")]
        [TestCase("p { margin-left: 5px !important; margin-inline-start: revert }", "margin-left", "5px")]
        [TestCase("p { margin-inline-start: 5px } p { margin-left: revert }", "margin-left", "0px")]
        [TestCase("p { direction: rtl; margin-right: 5px; margin-inline-start: revert }", "margin-right", "0px")]
        [TestCase("body { direction: rtl } p { margin: 5px } p { margin-inline: revert }", "margin-right", "0px")]
        [TestCase("@layer a { p { margin-left: 5px } } p { margin-inline-start: revert-layer }", "margin-left", "5px")]
        [TestCase("@layer a { p { width: 10px } } p { inline-size: revert-layer }", "width", "10px")]
        [TestCase("@layer a { p { margin-left: 1px } } @layer b { p { margin-inline-start: 2px } } p { margin-left: revert-layer }", "margin-left", "2px")]
        public async Task LogicalPropertiesShareTheRollbackWithThePhysicalOnes(string css, string property, string expected)
        {
            Assert.AreEqual(expected, await GetAsync(css, property, "<p id=t>x</p>"));
        }

        [TestCase("p { margin-inline-start: 5px } p { margin-left: revert }", "margin-right", "5px")]
        [TestCase("p { margin-left: 5px; margin-inline-start: revert }", "margin-left", "5px")]
        [TestCase("p { margin-right: 5px; margin-inline-start: revert }", "margin-right", "0px")]
        [TestCase("@layer a { p { margin-inline-start: 5px } } @layer b { p { margin-right: 3px } } p { margin-left: revert-layer }", "margin-right", "3px")]
        [TestCase("@layer a { p { margin-right: 5px } } p { margin-inline-start: revert-layer }", "margin-right", "5px")]
        [TestCase("p { direction: ltr } p { margin-left: 5px; margin-inline-start: revert }", "margin-left", "0px")]
        public async Task LogicalPropertiesAreRolledBackInTheInheritedDirection(string css, string property, string expected)
        {
            Assert.AreEqual(expected, await GetAsync("body { direction: rtl } " + css, property, "<p id=t>x</p>"));
        }

        [TestCase("p { margin: 1px } p { margin: revert }", "margin-top", "16px")]
        [TestCase("p { margin: 1px } p { margin-top: revert }", "margin-left", "1px")]
        [TestCase("@layer a { p { margin: 2px } } p { margin: 1px; margin-left: revert-layer }", "margin-left", "2px")]
        [TestCase("@layer a { p { overflow: hidden } } p { overflow: auto; overflow: revert-layer }", "overflow-x", "hidden")]
        [TestCase("@layer a { p { overflow: hidden } } p { overflow-x: scroll; overflow-x: revert-layer }", "overflow-x", "hidden")]
        [TestCase("p { overflow: hidden } p { overflow-x: revert }", "overflow-x", "visible")]
        [TestCase("p { color: red } p { color: var(--none, revert) }", "color", Black)]
        public async Task ShorthandsAreRolledBack(string css, string property, string expected)
        {
            Assert.AreEqual(expected, await GetAsync(css, property, "<p id=t>x</p>"));
        }

        [TestCase(":host { color: red } :host { color: revert }", "", Black)]
        [TestCase(":host { color: green }", "section { color: revert-layer }", Green)]
        [TestCase("@layer a { :host { color: green } } :host { color: revert-layer }", "", Green)]
        [TestCase(":host { color: revert !important }", "section { color: red }", Black)]
        public void HostIsRolledBack(string shadowCss, string css, string expected)
        {
            var document = $"<!doctype html><style>{css}</style><section id=t></section>".ToHtmlDocument(Configuration.Default.WithCss());
            var host = document.GetElementById("t")!;
            host.AttachShadow(ShadowRootMode.Open).InnerHtml = $"<style>{shadowCss}</style><b>x</b>";
            Assert.AreEqual(expected, document.DefaultView!.GetComputedStyle(host).GetColor());
        }

        [TestCase("b { color: green }", "section::part(x) { color: revert-layer }", Green)]
        [TestCase("b { color: red }", "section::part(x) { color: revert }", Black)]
        public void PartIsRolledBack(string shadowCss, string css, string expected)
        {
            var document = $"<!doctype html><style>{css}</style><section id=t></section>".ToHtmlDocument(Configuration.Default.WithCss());
            var root = document.GetElementById("t")!.AttachShadow(ShadowRootMode.Open);
            root.InnerHtml = $"<style>{shadowCss}</style><b part=x>x</b>";
            Assert.AreEqual(expected, document.DefaultView!.GetComputedStyle(root.QuerySelector("b")!).GetColor());
        }

        [Test]
        public void AnimatedKeywordsAreIgnored()
        {
            var config = Configuration.Default.WithCss().With(new KeywordAnimation());
            var document = "<style>p { color: green }</style><p id=t>x</p>".ToHtmlDocument(config);
            Assert.AreEqual(Green, document.DefaultView!.GetComputedStyle(document.GetElementById("t")!).GetColor());
        }

        private sealed class KeywordAnimation : IAnimatedValueProvider
        {
            public IReadOnlyDictionary<string, string> GetAnimatedValues(IElement element, ICssStyleDeclaration style) =>
                new Dictionary<string, string> { { "color", "revert-layer" } };
        }

        [Test]
        public void KeywordsAreSupported()
        {
            var css = "@supports (color: revert) { @supports (color: revert-layer) { p { color: green } } }";
            Assert.AreEqual(Green, GetAsync(css, "color", "<p id=t>x</p>").Result);
        }
    }
}
