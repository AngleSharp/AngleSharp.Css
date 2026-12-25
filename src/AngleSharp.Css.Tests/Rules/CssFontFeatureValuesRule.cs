namespace AngleSharp.Css.Tests.Rules
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using static CssConstructionFunctions;

    [TestFixture]
    public class CssFontFeatureValuesRuleTests
    {
        [Test]
        public void CssFontFeaturesValuesForSomeIntroExample()
        {
            var source = "@font-feature-values Font One {\n                    @styleset {\n                    nice-style: 12;\n                    }\n                }";
            var rule = ParseFontFeatureValuesRule(source);
            Assert.AreEqual("Font One", rule.FamilyName);
            Assert.AreEqual("@font-feature-values Font One { @styleset { nice-style: 12 } }", rule.CssText);
        }

        [TestCase("@annotation")]
        [TestCase("@character-variant")]
        [TestCase("@historical-forms")]
        [TestCase("@ornaments")]
        [TestCase("@styleset")]
        [TestCase("@stylistic")]
        [TestCase("@swash")]
        public void FeatureValuesAreKept(string feature)
        {
            var source = "@font-feature-values One, \"Two\" { font-display: swap; " + feature + " { a: 1 2; B: 3 } @swash { c: 4 } }";
            var sheet = new CssParser().ParseStyleSheet(source);

            Assert.AreEqual("One, \"Two\"", ((ICssFontFeatureValuesRule)sheet.Rules[0]).Family);
            Assert.AreEqual(source, sheet.ToCss());
        }

        [TestCase("@foo { a: 1 }")]
        [TestCase("@media all { a { width: 1px } }")]
        [TestCase("@styleset;")]
        [TestCase("a { b: c }")]
        [TestCase("width: 1px;")]
        public void WhatIsNotAllowedInFeatureValuesIsSkipped(string content)
        {
            var sheet = new CssParser().ParseStyleSheet("@font-feature-values One { " + content + " @swash { a: 1 } } b { width: 2px }");
            Assert.AreEqual(2, sheet.Rules.Length);
            Assert.AreEqual("@font-feature-values One { @swash { a: 1 } }", sheet.Rules[0].CssText);
        }

        [Test]
        public void FeatureValuesAreMinified()
        {
            var sheet = new CssParser().ParseStyleSheet("@font-feature-values A { font-display: swap; @swash { a: 1; b: 2 } @styleset { } } @font-feature-values B { @swash { } }");
            Assert.AreEqual("@font-feature-values A{font-display:swap;@swash{a:1;b:2}}", sheet.ToCss(new MinifyStyleFormatter()));
        }

        [Test]
        public void FeatureValuesCanBeReplaced()
        {
            var sheet = new CssParser().ParseStyleSheet("@font-feature-values A { @swash { a: 1 } }");
            sheet.Rules[0].CssText = "@font-feature-values B { @styleset { b: 2 } }";
            Assert.AreEqual("@font-feature-values B { @styleset { b: 2 } }", sheet.ToCss());
        }
    }
}
