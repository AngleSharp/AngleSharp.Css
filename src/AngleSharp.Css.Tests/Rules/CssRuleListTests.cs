namespace AngleSharp.Css.Tests.Rules
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static CssConstructionFunctions;

    [TestFixture]
    public class CssRuleListTests
    {
        private static String GetSelectors(ICssRuleList rules) =>
            String.Join(" ", Enumerable.Range(0, rules.Length).Select(i => ((ICssStyleRule)rules[i]).SelectorText));

        [TestCase("a{} b{} i{}")]
        [TestCase("/* 1 */ a{} /* 2 */ /* 3 */ b{} i{} /* 4 */")]
        public void RulesAreFoundByTheirIndexWithoutTheComments(String source)
        {
            var sheet = ParseStyleSheet(source);

            Assert.AreEqual(3, sheet.Rules.Length);
            Assert.AreEqual("a b i", GetSelectors(sheet.Rules));
            Assert.AreEqual(3, sheet.Rules.Count());
            Assert.Throws<DomException>(() => _ = sheet.Rules[3]);
            Assert.Throws<DomException>(() => _ = sheet.Rules[-1]);
        }

        [TestCase("a{} b{} i{}")]
        [TestCase("/* 1 */ a{} /* 2 */ /* 3 */ b{} i{} /* 4 */")]
        public void RulesAreFoundAfterInsertingAndRemoving(String source)
        {
            var sheet = ParseStyleSheet(source);
            Assert.AreEqual("a b i", GetSelectors(sheet.Rules));

            sheet.Insert("u{}", 1);
            Assert.AreEqual("a u b i", GetSelectors(sheet.Rules));
            sheet.Insert("p{}", 4);
            Assert.AreEqual("a u b i p", GetSelectors(sheet.Rules));
            sheet.Insert("q{}", 0);
            Assert.AreEqual("q a u b i p", GetSelectors(sheet.Rules));
            sheet.RemoveAt(2);
            Assert.AreEqual("q a b i p", GetSelectors(sheet.Rules));
            sheet.RemoveAt(4);
            Assert.AreEqual("q a b i", GetSelectors(sheet.Rules));
            Assert.Throws<DomException>(() => sheet.Insert("s{}", 5));
            // is ignored
            sheet.RemoveAt(4);
            Assert.AreEqual("q a b i", GetSelectors(sheet.Rules));
        }
    }
}
