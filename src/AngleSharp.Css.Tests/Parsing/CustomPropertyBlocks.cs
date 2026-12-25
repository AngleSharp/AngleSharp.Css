namespace AngleSharp.Css.Tests.Parsing
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System;
    using static CssConstructionFunctions;

    /// <summary>
    /// The value of a custom property may hold blocks (CSS Syntax 3, consume a declaration).
    /// </summary>
    [TestFixture]
    public class CustomPropertyBlocks
    {
        [TestCase("{ a: b }")]
        [TestCase("{}")]
        [TestCase("{a:b;c:d}")]
        [TestCase("{ a: { b: c; } d: e }")]
        [TestCase("foo { a: b } bar")]
        [TestCase("[;]")]
        [TestCase("(a;b)")]
        [TestCase("f({;})")]
        [TestCase("(url(\"a\") ; b)")]
        [TestCase("{ url(a;b{) }")]
        [TestCase("{ \"}\" /* } */ \\} }")]
        public void BlocksAreKept(String value)
        {
            foreach (var end in new[] { "", ";", "; width: 1px" })
            {
                var sheet = new CssParser().ParseStyleSheet(".a { --x: " + value + end + " } .b { width: 2px }");

                Assert.AreEqual(2, sheet.Rules.Length);
                var style = ((ICssStyleRule)sheet.Rules[0]).Style;
                Assert.AreEqual(value, style.GetPropertyValue("--x"));
                Assert.AreEqual(end.Contains("width") ? "1px" : "", style.GetWidth());
                Assert.AreEqual(sheet.ToCss(), new CssParser().ParseStyleSheet(sheet.ToCss()).ToCss());
            }
        }

        [Test]
        public void BlockCanBeImportant()
        {
            var style = ParseDeclarations("--x: { a: b !important } !important; --y: { a: b !important }");
            Assert.AreEqual("{ a: b !important }", style.GetPropertyValue("--x"));
            Assert.AreEqual("important", style.GetPropertyPriority("--x"));
            Assert.AreEqual("{ a: b !important }", style.GetPropertyValue("--y"));
            Assert.AreNotEqual("important", style.GetPropertyPriority("--y"));
        }

        [TestCase(".a { --x: (a } .b { width: 2px }", "(a)")]
        [TestCase(".a { --x: { ( }; } .b { width: 2px }", "{ ( )}")]
        [TestCase(".a { --x: a) b } .b { width: 2px }", "a) b")]
        [TestCase(".b { width: 2px } .a { --x: { a: [b", "{ a: [b]}")]
        public void UnbalancedBracketsDoNotAffectOtherRules(String source, String expected)
        {
            var sheet = new CssParser().ParseStyleSheet(source);

            Assert.AreEqual(2, sheet.Rules.Length);

            foreach (ICssStyleRule rule in sheet.Rules)
            {
                var isCustom = rule.SelectorText == ".a";
                Assert.AreEqual(isCustom ? expected : "2px", rule.Style.GetPropertyValue(isCustom ? "--x" : "width"));
            }
        }

        [Test]
        public void NestedRuleAfterABlockIsStillARule()
        {
            var sheet = new CssParser().ParseStyleSheet(".a { --x: { a: b }; .n { width: 1px } a:hover { width: 2px } }");
            Assert.AreEqual(2, ((ICssStyleRule)sheet.Rules[0]).Rules.Length);
        }

        [Test]
        public void BlockIsComputedAndSubstituted()
        {
            var document = ParseDocument("<!doctype html><style>p { --y: 1px; --x: { a: var(--y) } }</style><p>x</p>");
            var style = document.DefaultView!.GetComputedStyle(document.QuerySelector("p")!);
            Assert.AreEqual("{ a: 1px }", style.GetPropertyValue("--x"));
        }
    }
}
