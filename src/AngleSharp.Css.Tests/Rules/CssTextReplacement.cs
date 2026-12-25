namespace AngleSharp.Css.Tests.Rules
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System;
    using static CssConstructionFunctions;

    /// <summary>
    /// Setting the text of a rule replaces what it holds, instead of merging it.
    /// </summary>
    [TestFixture]
    public class CssTextReplacementTests
    {
        [TestCase("a { width: 1px !important; height: 2px }", "b { width: 3px }")]
        [TestCase("a { width: 1px; & c { height: 2px } }", "b { & d { left: 3px } }")]
        [TestCase("@page :first { width: 1px; @top-left { height: 2px } }", "@page { @top-right { left: 3px } }")]
        [TestCase("@position-try --a { width: 1px }", "@position-try --b { height: 2px }")]
        [TestCase("@font-face { font-family: x; font-display: swap }", "@font-face { font-family: y; size-adjust: 90% }")]
        [TestCase("@viewport { width: 1px }", "@viewport { height: 2px }")]
        [TestCase("a { width: 1px }", "b { }")]
        public void TextOfARuleIsReplaced(String source, String replacement)
        {
            var sheet = new CssParser().ParseStyleSheet(source);
            var expected = new CssParser().ParseStyleSheet(replacement).ToCss();

            sheet.Rules[0].CssText = replacement;
            Assert.AreEqual(expected, sheet.ToCss());
        }

        [Test]
        public void TextOfAKeyframeIsReplaced()
        {
            var sheet = new CssParser().ParseStyleSheet("@keyframes x { from { width: 1px; height: 2px } }");
            var rule = ((ICssKeyframesRule)sheet.Rules[0]).Rules[0];

            rule.CssText = "50% { width: 3px }";
            Assert.AreEqual("50% { width: 3px }", rule.CssText);
            Assert.Throws<DomException>(() => rule.CssText = "foo { width: 3px }");
            Assert.AreEqual("50% { width: 3px }", rule.CssText);
        }

        [Test]
        public void ReplacedDeclarationsNoLongerApply()
        {
            var document = ParseDocument("<!doctype html><style>p { width: 1px; height: 2px }</style><p>x</p>");
            var element = document.QuerySelector("p")!;
            var rule = ((ICssStyleSheet)document.StyleSheets[0]!).Rules[0];

            Assert.AreEqual("2px", document.DefaultView!.GetComputedStyle(element).GetHeight());
            rule.CssText = "p { width: 3px }";
            Assert.AreEqual("3px", document.DefaultView!.GetComputedStyle(element).GetWidth());
            Assert.AreNotEqual("2px", document.DefaultView!.GetComputedStyle(element).GetHeight());

            // the new declarations belong to the rule
            ((ICssStyleRule)rule).Style.SetWidth("4px");
            Assert.AreEqual("4px", document.DefaultView!.GetComputedStyle(element).GetWidth());
        }
    }
}
