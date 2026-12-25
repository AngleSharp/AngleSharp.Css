#nullable disable
namespace AngleSharp.Css.Tests.Styling
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System;
    using static CssConstructionFunctions;

    /// <summary>
    /// The rules in @starting-style only give what transitions start from (CSS Transitions 2, 3.3).
    /// </summary>
    [TestFixture]
    public class StartingStyleTests
    {
        private static ICssStyleDeclaration Start(String css, out IDocument document, String pseudo = null)
        {
            document = ParseDocumentOnScreen("<!DOCTYPE html><style>" + css + "</style><div><p id=t class=a>x</p></div>");
            return document.DefaultView.ComputeStartingStyle(document.GetElementById("t"), pseudo);
        }

        [TestCase("p { opacity: 1 } @starting-style { p { opacity: 0 } }", "0")]
        [TestCase("p { opacity: 1; @starting-style { opacity: 0 } }", "0")]
        [TestCase("@starting-style { @media all { p { opacity: 0 } } }", "0")]
        [TestCase("@media all { @starting-style { p { opacity: 0 } } }", "0")]
        // the rules take part in the cascade like any other
        [TestCase("@starting-style { p { opacity: 0 } } p { opacity: 1 }", "1")]
        [TestCase("@starting-style { #t { opacity: 0 } } p { opacity: 1 }", "0")]
        [TestCase("p { opacity: 1 } div { --o: 0.5; } @starting-style { p { opacity: var(--o) } }", "0.5")]
        public void StartingStyleIsComputed(String css, String expected)
        {
            var style = Start(css, out var document);
            Assert.AreEqual(expected, style.GetOpacity());
            // no other style has them
            var element = document.GetElementById("t");
            var isDeclared = css.Contains("opacity: 1");
            Assert.AreEqual(isDeclared ? "1" : "", document.DefaultView.GetComputedStyle(element).GetOpacity());
        }

        [TestCase("p { opacity: 1 }")]
        [TestCase("p { opacity: 1 } @starting-style { div { opacity: 0 } }")]
        [TestCase("@media print { @starting-style { p { opacity: 0 } } }")]
        public void ThereIsNoStartingStyleWithoutAMatchingRule(String css)
        {
            Assert.IsNull(Start(css, out _));
        }

        [Test]
        public void ParentIsNotStarting()
        {
            var style = Start("div { color: blue } @starting-style { div { color: red } p { opacity: 0 } }", out _);
            Assert.AreEqual("rgba(0, 0, 255, 1)", style.GetColor());
        }

        [Test]
        public void PseudoElementHasAStartingStyle()
        {
            var style = Start("p::before { content: 'x'; opacity: 1; @starting-style { opacity: 0 } }", out _, "::before");
            Assert.AreEqual("0", style.GetOpacity());
        }

        [Test]
        public void StyleCollectionDoesNotListTheRules()
        {
            var document = ParseDocumentOnScreen("<style>@starting-style { p { opacity: 0 } } @container x { p { opacity: 0 } } i { color: red }</style>");
            var device = document.Context.GetService<IRenderDevice>();
            var styles = new StyleCollection(new[] { (ICssStyleSheet)document.StyleSheets[0] }, device);
            var count = 0;

            foreach (var rule in styles)
            {
                Assert.AreEqual("i", rule.SelectorText);
                count++;
            }

            Assert.AreEqual(1, count);
        }
    }
}
