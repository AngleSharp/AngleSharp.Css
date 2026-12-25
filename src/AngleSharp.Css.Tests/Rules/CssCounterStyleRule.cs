namespace AngleSharp.Css.Tests.Rules
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using static CssConstructionFunctions;

    [TestFixture]
    public class CssCounterStyleRuleTests
    {
        [Test]
        public void CssCounterStyleThumbsIntroExample()
        {
            var source = "@counter-style thumbs {\n                  system: cyclic;\n                  symbols: \"\"\\1F44D\"\";\n                  suffix: \"\" \"\";\n                }";
            var rule = ParseCounterStyleRule(source);
            Assert.AreEqual("thumbs", rule.StyleName);
        }

        [Test]
        public void CounterStyleKeepsItsNameAndDescriptors()
        {
            const string source = "@counter-style thumbs { system: extends decimal; symbols: \"x\" \"y\"; additive-symbols: 10 \"a\", 1 \"b\"; negative: \"-\"; prefix: \"<\"; suffix: \" \"; range: 1 infinite; pad: 3 \"0\"; speak-as: auto; fallback: decimal }";
            var sheet = new CssParser().ParseStyleSheet(source);
            var rule = (ICssCounterStyleRule)sheet.Rules[0];

            Assert.AreEqual("thumbs", rule.Name);
            Assert.AreEqual("extends decimal", rule.System);
            Assert.AreEqual("\"x\" \"y\"", rule.Symbols);
            Assert.AreEqual("10 \"a\", 1 \"b\"", rule.AdditiveSymbols);
            Assert.AreEqual("\"-\"", rule.Negative);
            Assert.AreEqual("\"<\"", rule.Prefix);
            Assert.AreEqual("\" \"", rule.Suffix);
            Assert.AreEqual("1 infinite", rule.Range);
            Assert.AreEqual("3 \"0\"", rule.Pad);
            Assert.AreEqual("auto", rule.SpeakAs);
            Assert.AreEqual("decimal", rule.Fallback);
            Assert.AreEqual(source, sheet.ToCss());
        }

        [Test]
        public void CounterStyleIsMinified()
        {
            var sheet = new CssParser().ParseStyleSheet("@counter-style a { system: cyclic; symbols: \"x\" } @counter-style b { }");
            Assert.AreEqual("@counter-style a{system:cyclic;symbols:\"x\"}", sheet.ToCss(new MinifyStyleFormatter()));
        }

        [Test]
        public void CounterStyleOnlyKeepsOtherDescriptorsIfUnknownOnesAreIncluded()
        {
            const string source = "@counter-style a { system: cyclic; foo: 1 }";
            var all = new CssParser(new CssParserOptions { IsIncludingUnknownDeclarations = true });

            Assert.AreEqual("@counter-style a { system: cyclic }", new CssParser().ParseStyleSheet(source).ToCss());
            Assert.AreEqual(source, all.ParseStyleSheet(source).ToCss());
        }

        [Test]
        public void CounterStyleCanBeChanged()
        {
            var sheet = new CssParser().ParseStyleSheet("@counter-style a { system: cyclic }");
            var rule = (ICssCounterStyleRule)sheet.Rules[0];

            rule.Name = "b";
            rule.Symbols = "\"x\"";
            Assert.AreEqual("@counter-style b { system: cyclic; symbols: \"x\" }", rule.CssText);

            rule.CssText = "@counter-style c { suffix: \"y\" }";
            Assert.AreEqual("@counter-style c { suffix: \"y\" }", sheet.ToCss());
        }
    }
}
