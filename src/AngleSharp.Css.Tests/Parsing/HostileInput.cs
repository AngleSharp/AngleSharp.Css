#nullable disable
namespace AngleSharp.Css.Tests.Parsing
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.RenderTree;
    using AngleSharp.Css.TypedOm;
    using AngleSharp.Css.Values;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using System.Runtime.ExceptionServices;
    using System.Text;
    using System.Threading;
    using static CssConstructionFunctions;

    /// <summary>
    /// Small input that used to stop an application: by a stack overflow without any nesting
    /// (see DeepNesting for nested input), by time or memory growing much faster than the
    /// input, or by an exception. The sizes took (far) longer than the time limit before.
    /// </summary>
    [TestFixture]
    public class HostileInput
    {
        private const Int32 SmallStack = 256 * 1024;

        private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

        private static T Run<T>(Func<T> action)
        {
            var result = default(T);
            var error = default(Exception);
            var thread = new Thread(() =>
            {
                try
                {
                    result = action();
                }
                catch (Exception ex)
                {
                    error = ex;
                }
            }, SmallStack)
            {
                IsBackground = true,
            };
            thread.Start();

            if (!thread.Join(Limit))
            {
                Assert.Fail("The time limit was exceeded.");
            }

            if (error is not null)
            {
                ExceptionDispatchInfo.Capture(error).Throw();
            }

            return result;
        }

        private static String Repeat(String value, Int32 count) =>
            new StringBuilder(value.Length * count).Insert(0, value, count).ToString();

        private static ICssStyleDeclaration ComputedStyle(String css, String body = "<p>x</p>")
        {
            var document = ParseDocumentOnScreen("<!DOCTYPE html><style>" + css + "</style>" + body);
            return document.DefaultView.GetComputedStyle(document.QuerySelector("p"));
        }

        [Test]
        public void ManyRevertedPropertiesOfManyRulesAreRolledBack()
        {
            var names = String.Concat(Enumerable.Range(0, 20000).Select(i => "--a" + i + ":revert;"));
            var style = ComputedStyle(Repeat("p{top:1px}", 20000) + "p{" + names + "top:revert}");
            Assert.AreEqual("auto", style.GetPropertyValue("top"));
        }

        [TestCase("unset")]
        [TestCase("inherit")]
        [TestCase("revert")]
        [TestCase("revert-layer")]
        public void ManyRulesResettingAllPropertiesAreApplied(String keyword)
        {
            var names = String.Concat(Enumerable.Range(0, 5000).Select(i => "x-" + i + ":1;"));
            var style = ComputedStyle("p{" + names + "width:1px}" + Repeat("@layer{p{all:" + keyword + "}}", 5000) + Repeat("p{all:" + keyword + "}", 5000));
            Assert.AreNotEqual("1px", style.GetPropertyValue("height"));
        }

        [Test]
        public void ManyRulesResettingAllPropertiesKeepManyCustomProperties()
        {
            var names = String.Concat(Enumerable.Range(0, 40000).Select(i => "--a" + i + ":1;"));
            var style = ComputedStyle("p{" + names + "}" + Repeat("p{all:unset}", 40000));
            Assert.AreEqual("1", style.GetPropertyValue("--a0"));
        }

        [Test]
        public void ManyLayersRevertingAllPropertiesAreApplied()
        {
            var names = String.Concat(new DefaultDeclarationFactory().Names.Select(m => m + ":inherit;"));
            var style = ComputedStyle("body{color:red}p{" + names + "}" + Repeat("@layer{p{all:revert-layer}}", 10000) + "p{all:revert-layer}");
            Assert.AreEqual("rgba(255, 0, 0, 1)", style.GetPropertyValue("color"));
        }

        [Test]
        public void ManyRevertedLayersAreRolledBack()
        {
            var style = ComputedStyle(Repeat("@layer{p{border:revert-layer;margin:revert-layer}}", 10000));
            Assert.AreEqual("16px", style.GetPropertyValue("margin-top"));
        }

        [TestCase("1px + ", "1px", "10001px")]
        [TestCase("1px - ", "1px", "-9999px")]
        [TestCase("1 * ", "3px", "3px")]
        public void LongCalcChainIsComputed(String item, String last, String expected)
        {
            var width = Run(() => ComputedStyle("p { width: calc(" + Repeat(item, 10000) + last + ") }").GetPropertyValue("width"));
            Assert.AreEqual(expected, width);
        }

        [TestCase(" + ")]
        [TestCase(" - ")]
        [TestCase(" * ")]
        [TestCase(" / ")]
        public void LongCalcChainIsSerialized(String op)
        {
            var value = "calc(" + Repeat("1%" + op, 10000) + "1px)";
            Assert.AreEqual(value, Run(() => ParseDeclarations("width: " + value).GetPropertyValue("width")));
        }

        [TestCase("calc(10px - 3px - 2px)", "5px")]
        [TestCase("calc(10px - 3px + 2px)", "9px")]
        [TestCase("calc(100px / 5 / 2)", "10px")]
        [TestCase("calc(2px + 3 * 4px - 8px / 2)", "10px")]
        [TestCase("calc(2 * (3px + 4px) * 2)", "28px")]
        public void CalcIsLeftAssociative(String value, String expected)
        {
            Assert.AreEqual(expected, ComputedStyle("p { width: " + value + " }").GetPropertyValue("width"));
        }

        [TestCase(" + ")]
        [TestCase(" - ")]
        [TestCase(" * ")]
        [TestCase(" / ")]
        public void LongCalcChainIsReified(String op)
        {
            var value = Run(() => CssStyleValue.Parse("width", "calc(" + Repeat("1px" + op, 10000) + "1px)"));
            Assert.IsNotNull(value);
        }

        [Test]
        public void ReifiedCalcKeepsTheOrderOfItsOperands()
        {
            var sum = (CssMathSum)CssStyleValue.Parse("width", "calc(1px + 2em - 3px)");
            Assert.AreEqual("calc(1px + 2em - 3px)", sum.ToString());
        }

        [Test]
        public void LongLayerNameDoesNotOverflow()
        {
            var color = Run(() => ComputedStyle("@layer " + Repeat("a.", 20000) + "b { p { color: red } } @layer z { p { color: blue } }").GetPropertyValue("color"));
            Assert.AreEqual("rgba(0, 0, 255, 1)", color);
        }

        [TestCase("11 ", "x")]
        [TestCase("111 ", "!")]
        [TestCase("1", "x")]
        [TestCase("1.1 ", "x")]
        [TestCase(" ", "x")]
        public void InvalidNumbersInQuirksModeAreRejectedInTime(String item, String end)
        {
            var document = Run(() => ParseDocument("<style>p { margin: " + Repeat(item, 20000) + end + "; color: red }</style><p>x"));
            var rule = (ICssStyleRule)((ICssStyleSheet)document.StyleSheets[0]).Rules[0];
            Assert.AreEqual("", rule.Style.GetPropertyValue("margin"));
            Assert.AreEqual("rgba(255, 0, 0, 1)", rule.Style.GetPropertyValue("color"));
        }

        [TestCase("11", "11px")]
        [TestCase("1.5", "1.5px")]
        [TestCase("+.5", "0.5px")]
        [TestCase("-4", "-4px")]
        public void NumbersInQuirksModeAreStillLengths(String value, String expected)
        {
            var document = ParseDocument("<style>p { margin-left: " + value + " }</style><p>x");
            Assert.AreEqual(expected, ((ICssStyleRule)((ICssStyleSheet)document.StyleSheets[0]).Rules[0]).Style.GetPropertyValue("margin-left"));
        }

        [TestCase("url(", 100000)]
        [TestCase("url( ", 100000)]
        [TestCase(" ", 100000)]
        [TestCase("url(\"", 100000)]
        [TestCase("url(\"a\"  ", 50000)]
        public void IncompleteUrlsAreResolvedInTime(String item, Int32 count)
        {
            var window = ParseDocument("").DefaultView;
            Assert.IsNotNull(Run(() =>
            {
                var sheet = new CssStyleSheet(window, "https://example.com/styles/");
                sheet.ReplaceSync("p { --a: url(" + Repeat(item, count));
                return sheet.ToCss();
            }));
        }

        [TestCase("url(a.png)", "url(https://example.com/styles/a.png)")]
        [TestCase("url(\"a.png\")", "url(\"https://example.com/styles/a.png\")")]
        [TestCase("url( 'a.png' )", "url('https://example.com/styles/a.png')")]
        [TestCase("URL(a.png), x, url(b.png) y", "url(https://example.com/styles/a.png), x, url(https://example.com/styles/b.png) y")]
        [TestCase("url(data:x,y) url(#a) url() url(b)", "url(data:x,y) url(#a) url() url(https://example.com/styles/b)")]
        [TestCase("url(\"a(b.png\")", "url(\"https://example.com/styles/a(b.png\")")]
        public void CompleteUrlsAreResolved(String value, String expected)
        {
            var sheet = new CssStyleSheet(ParseDocument("").DefaultView, "https://example.com/styles/");
            sheet.ReplaceSync("p { --a: " + value + " }");
            Assert.AreEqual(expected, ((ICssStyleRule)sheet.Rules[0]).Style.GetPropertyValue("--a"));
        }

        [Test]
        public void ManySemicolonsOutsideOfRulesAreParsedInTime()
        {
            var sheet = Run(() => ParseStyleSheet(Repeat(";", 200000) + "a { color: red } b { color: blue }"));
            Assert.AreEqual("b", ((ICssStyleRule)sheet.Rules[sheet.Rules.Length - 1]).SelectorText);
        }

        [TestCase("", "or")]
        [TestCase("", "and")]
        [TestCase("all and ", "and")]
        public void LongMediaConditionIsParsedInTime(String start, String connector)
        {
            var condition = start + Repeat("(color) " + connector + " ", 60000) + "(color)";
            var sheet = Run(() => ParseStyleSheet("@media " + condition + " { a { color: red } }"));
            Assert.AreEqual(60001, ((CssMediaRule)sheet.Rules[0]).Media.Single().Features.Count());
        }

        [Test]
        public void VariablesReferringToALongOneAreLimitedTogether()
        {
            var doubling = String.Concat(Enumerable.Range(1, 17).Select(i => $"--a{i}: var(--a{i - 1}) var(--a{i - 1});"));
            var copies = String.Concat(Enumerable.Range(0, 500).Select(i => $"--b{i}: var(--a17);"));
            var total = Run(() =>
            {
                var style = ComputedStyle("p { --a0: red; " + doubling + copies + " color: var(--a0) }");
                Assert.AreEqual("rgba(255, 0, 0, 1)", style.GetPropertyValue("color"));
                return style.Where(m => m.Name.StartsWith("--b")).Sum(m => (Int64)(m.RawValue?.CssText.Length ?? 0));
            });
            Assert.Greater(total, 0);
            Assert.LessOrEqual(total, CssSubstitutionBudget.MaxTotalLength);
        }

        [TestCase("var(")]
        [TestCase("var(--a, ")]
        [TestCase("var(--a) var(")]
        public void IncompleteReferencesAreReifiedInTime(String item)
        {
            var text = Repeat(item, 100000);
            Assert.AreEqual(text.Trim(), Run(() => CssStyleValue.Parse("--x", text).ToString()).Trim());
        }

        [TestCase("regexp(\"(\")")]
        [TestCase("regexp()")]
        [TestCase("regexp(\"(a+)+$\")")]
        public void DocumentRuleWithBadPatternMatchesNothing(String function)
        {
            var url = Url.Create("http://example.com/" + Repeat("a", 60) + "!");
            var sheet = Run(() => ParseStyleSheet("@document " + function + " { a { color: red } } b { color: blue }"));
            Assert.AreEqual("b", ((ICssStyleRule)sheet.Rules[sheet.Rules.Length - 1]).SelectorText);
            Assert.IsFalse(Run(() => sheet.Rules.OfType<ICssDocumentRule>().Any(m => m.IsValid(url))));
        }

        [TestCase("(a) { & { color: red } }")]
        [TestCase("(a) { && { & { color: red } } }")]
        [TestCase("(a) { @media all { color: red } }")]
        public void RuleNestedInAnInvalidOneDoesNotApply(String css)
        {
            var style = Run(() => ComputedStyle(css + " p { width: 1px }"));
            Assert.AreEqual("", style.GetPropertyValue("color"));
            Assert.AreEqual("1px", style.GetPropertyValue("width"));
        }

        [Test]
        public void SameNestedSelectorRefersToItsOwnParent()
        {
            var css = ".x { &.a { color: red } } .y { &.a { color: blue } }";
            Assert.AreEqual("rgba(255, 0, 0, 1)", ComputedStyle(css, "<p class='x a'>x</p>").GetPropertyValue("color"));
            Assert.AreEqual("rgba(0, 0, 255, 1)", ComputedStyle(css, "<p class='y a'>x</p>").GetPropertyValue("color"));
        }

        [TestCase("&&")]
        [TestCase("&:is(&)")]
        [TestCase("&:is(&, &, &)")]
        [TestCase("&:not(.z &)")]
        public void SelectorRepeatingItsParentIsMatchedInTime(String selector)
        {
            var style = Run(() => ComputedStyle("p { " + Repeat(selector + " { ", 40) + "color: red" + Repeat(" }", 41)));
            Assert.AreEqual("rgba(255, 0, 0, 1)", style.GetPropertyValue("color"));
        }

        [TestCase("*")]
        [TestCase("& *")]
        [TestCase("& &")]
        [TestCase(":is(& *, & > *)")]
        public void NestedDescendantsAreMatchedInTime(String selector)
        {
            var body = Repeat("<div>", 60) + "<p>x</p>";
            var style = Run(() => ComputedStyle(".z { " + Repeat(selector + " { ", 30) + "color: red" + Repeat(" }", 31), body));
            Assert.AreEqual("", style.GetPropertyValue("color"));
        }

        [Test]
        public void NestedDescendantsMatchTheirAncestors()
        {
            var css = ".x { .y { .p { color: red } } & > .z { & .p { color: blue } } }";
            Assert.AreEqual("rgba(255, 0, 0, 1)", ComputedStyle(css, "<div class=x><b><div class=y><p class=p>x</p></div></b></div>").GetPropertyValue("color"));
            Assert.AreEqual("rgba(0, 0, 255, 1)", ComputedStyle(css, "<div class=x><div class=z><p class=p>x</p></div></div>").GetPropertyValue("color"));
            Assert.AreEqual("", ComputedStyle(css, "<div class=y><div class=z><p class=p>x</p></div></div>").GetPropertyValue("color"));
        }

        [TestCase("&&&&&&&&&&&&")]
        [TestCase(":is(&, &, &, &, &, &, &, &, &, &, &, &)")]
        [TestCase("& &, & > &, & + &, & ~ &, &.a, &.b, &.c")]
        public void WideNestedSelectorsAreRenderedAgainInTime(String selector)
        {
            var document = ParseDocument("<!DOCTYPE html><style>p { " + Repeat(selector + " { ", 12) + "color: red" + Repeat(" }", 13) + "</style><div><p>x</p></div>");
            Assert.IsNotNull(Run(() =>
            {
                document.DefaultView.Render();
                document.QuerySelector("div").ClassName = "b";
                return document.DefaultView.Render();
            }));
        }

        [TestCase("var(--a17)")]
        [TestCase("var(--a17) x")]
        [TestCase("var(--a17) var(--a17) var(--a17)")]
        public void LongVariableInEveryPropertyIsNotCopiedForEach(String value)
        {
            var css = new StringBuilder("--a0: red;");

            for (var i = 1; i <= 17; i++)
            {
                css.Append($"--a{i}: var(--a{i - 1}) var(--a{i - 1});");
            }

            foreach (var name in typeof(PropertyNames).GetFields().Select(m => (String)m.GetValue(null)))
            {
                css.Append(name).Append(':').Append(value).Append(';');
            }

            css.Append("--short: 1px; padding-left: var(--short)");
            ComputedStyle("p { " + css + " }");
            var before = GC.GetAllocatedBytesForCurrentThread();
            var style = ComputedStyle("p { " + css + " }");
            Assert.Less(GC.GetAllocatedBytesForCurrentThread() - before, 200L * 1024 * 1024);
            // is not affected by the others
            Assert.AreEqual("1px", style.GetPropertyValue("padding-left"));
        }

        [Test]
        public void LongVariableIsCountedOnceForAShorthand()
        {
            var url = "data:image/png;base64," + new String('A', 900 * 1024);
            var style = ComputedStyle("p { --image: url(" + url + "); background: var(--image) no-repeat; border-image: var(--image) 1; mask-image: var(--image) }");
            StringAssert.Contains(url, style.GetPropertyValue("background-image"));
            StringAssert.Contains(url, style.GetPropertyValue("border-image-source"));
            StringAssert.Contains(url, style.GetPropertyValue("mask-image"));
            Assert.AreEqual("no-repeat", style.GetPropertyValue("background-repeat"));
        }

        [TestCase("@scope (&) { ")]
        [TestCase("@scope (& &) { ")]
        [TestCase("@media all { && { ")]
        [TestCase("@layer { div { ")]
        [TestCase("div { ")]
        [TestCase("> div { ")]
        public void NestedGroupRulesAreMatchedInTime(String block)
        {
            var body = Repeat("<div>", 40) + "<p>x</p>";
            var css = "div { " + Repeat(block + "div { ", 12) + "color: red";
            Run(() => ComputedStyle(css, body));
        }

        [TestCase("a ")]
        [TestCase("a:")]
        [TestCase("a:b ")]
        [TestCase("a;")]
        [TestCase("a:b{}")]
        [TestCase("a{}")]
        [TestCase("a{}color:red;")]
        [TestCase("@media{}color:red;")]
        [TestCase("@a ")]
        [TestCase("@a{}")]
        [TestCase("@media ")]
        [TestCase("@scope{a:b}")]
        [TestCase("> &,")]
        public void NestedRulesAreParsedInTime(String text)
        {
            Run(() => ParseStyleSheet("p { " + Repeat(text, 40000)));
            Run(() => ParseStyleSheet("@scope { " + Repeat(text, 40000)));
        }

        [TestCase("{")]
        [TestCase("(")]
        [TestCase("{(")]
        [TestCase("{(}")]
        [TestCase("{}")]
        [TestCase(")")]
        [TestCase("{;")]
        [TestCase("--x:{")]
        [TestCase("url('")]
        public void BlocksInCustomPropertiesAreParsedInTime(String text)
        {
            var source = "p { --x: " + Repeat(text, 40000);
            var css = Run(() => ParseStyleSheet(source).ToCss());
            Assert.AreEqual(css, Run(() => ParseStyleSheet(css).ToCss()));
        }

        [TestCase("@page { ", "@top-left { ")]
        [TestCase("@page { ", "@top-left ")]
        [TestCase("@page { ", "@top-left { } ")]
        [TestCase("@page ", ":first")]
        [TestCase("@page ", "a,")]
        [TestCase("@page ", "/**/")]
        [TestCase("@font-feature-values x { ", "@swash { ")]
        [TestCase("@font-feature-values x { ", "@swash { } ")]
        public void ManyBlocksInADescriptorBlockAreParsedInTime(String start, String text)
        {
            Run(() => ParseStyleSheet(start + Repeat(text, 40000)).ToCss());
        }

        [Test]
        public void ManyDeclarationsBetweenNestedRulesAreSerializedInTime()
        {
            var sheet = Run(() => ParseStyleSheet("p { " + Repeat("a { width: 1px } color: red; ", 20000) + "}"));
            var text = Run(() => sheet.ToCss());
            Assert.AreEqual(40000, ((ICssStyleRule)ParseStyleSheet(text).Rules[0]).Rules.Length);
        }

        [TestCase("(")]
        [TestCase("not ")]
        [TestCase("not (")]
        [TestCase("style(")]
        [TestCase("style((")]
        [TestCase("style(--x:(")]
        [TestCase("(a:b) and ")]
        [TestCase("(width > 1px) or ")]
        [TestCase("a(b) and ")]
        [TestCase("((a) b")]
        [TestCase("/**/")]
        [TestCase("\"")]
        public void LongContainerConditionIsParsedInTime(String text)
        {
            Run(() => ParseStyleSheet("@container " + Repeat(text, 40000) + " { p { color: red } }"));
            Run(() => ParseStyleSheet("@container " + Repeat(text, 40000) + "(width > 1px)" + Repeat(")", 40000) + " { p { color: red } }"));
        }

        [TestCase("(width > 1px)")]
        [TestCase("none-of-them (width > 1px)")]
        [TestCase("(height > 1em)")]
        [TestCase("style(--x: var(--long))")]
        [TestCase("style(--long: var(--long))")]
        public void ContainersOfADeepDocumentAreFoundInTime(String condition)
        {
            var body = Repeat("<div>", 60) + Repeat("<p>x</p>", 400);
            var css = "body { container: a / inline-size; --long: " + Repeat("x ", 100000) + "} " + Repeat("@container " + condition + " { p { color: red } } ", 50);
            var document = Run(() => ParseDocumentOnScreen("<!DOCTYPE html><style>" + css + "</style><body>" + body));
            Run(() => document.DefaultView.Render());
        }

        [Test]
        public void ContainerUnitsInEveryPropertyAreComputedInTime()
        {
            var css = "div, p { container-type: inline-size; font-size: 90cqh; " + String.Concat(Enumerable.Range(0, 500).Select(i => "@layer { margin-left: 1cqmin; padding-left: calc(1cqh + 1cqw) } ")) + "}";
            var document = Run(() => ParseDocumentOnScreen("<!DOCTYPE html><style>" + css + "</style><body>" + Repeat("<div>", 60) + Repeat("<p>x</p>", 200)));
            Run(() => document.DefaultView.Render());
        }

        [Test]
        public void WidthOfADeepContainerDoesNotOverflow()
        {
            var css = "div { container-type: inline-size; padding-left: 0.01px } @container (width > 1200px) { p { color: red } }";
            var document = Run(() => ParseDocumentOnScreen("<!DOCTYPE html><style>" + css + "</style><body>" + Repeat("<div>", 400) + "<p>x</p>"));
            var style = Run(() => document.DefaultView.GetComputedStyle(document.QuerySelector("p")));
            Assert.AreEqual("rgba(255, 0, 0, 1)", style.GetPropertyValue("color"));
        }
    }
}
