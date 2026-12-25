namespace AngleSharp.Css.Tests.Extensions
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static CssConstructionFunctions;

    [TestFixture]
    public class NestingTests
    {
        [Test]
        public void SimpleSelectorNestingImplicit()
        {
            var source = @"<!doctype html><head><style>.foo {
  color: green;
  .bar {
    font-size: 1.4rem;
  }
}</style></head><body class='foo'><div class='bar'>Larger and green";
            var document = ParseDocument(source);
            var window = document.DefaultView!;
            var element = document.QuerySelector(".bar");
            var style = window.GetComputedStyle(element!);

            Assert.AreEqual("22.4px", style.GetFontSize());
        }

        [Test]
        public void SimpleSelectorNestingImplicitDeclarations()
        {
            var source = @"<!doctype html><head><style>.foo {
  color: green;
  .bar {
    font-size: 1.4rem;
  }
}</style></head><body class='foo'><div class='bar'>Larger and green";
            var document = ParseDocument(source);
            var window = document.DefaultView!;
            var device = document.Context.GetService<IRenderDevice>()!;
            var element = document.QuerySelector(".bar");
            var styleCollection = window.GetStyleCollection(device);
            var style = styleCollection.GetDeclarations(element!);

            Assert.AreEqual("1.4rem", style.GetFontSize());
        }


        [Test]
        public void SimpleSelectorNestingImplicitDeclarationsWordBreak()
        {
            var source = @"<!doctype html><head><style>.foo {
  color: green;
  .bar {
    word-break: break-word;
  }
}</style></head><body class='foo'><div class='bar'>Larger and green";
            var document = ParseDocument(source);
            var window = document.DefaultView!;
            var device = document.Context.GetService<IRenderDevice>()!;
            var element = document.QuerySelector(".bar")!;
            var styleCollection = window.GetStyleCollection(device);
            var style = styleCollection.GetDeclarations(element);

            Assert.AreEqual("break-word", style.GetWordBreak());
        }

        [Test]
        public void SimpleSelectorNestingExplicit()
        {
            var source = @"<!doctype html><head><style>.foo {
  color: green;
  & .bar {
    font-size: 1.4rem;
  }
}</style></head><body class='foo'><div class='bar'>Larger and green";
            var document = ParseDocument(source);
            var window = document.DefaultView!;
            var element = document.QuerySelector(".bar");
            var style = window.GetComputedStyle(element!);

            Assert.AreEqual("22.4px", style.GetFontSize());
        }

        [Test]
        public void SimpleSelectorNestingOverwritten()
        {
            var source = @"<!doctype html><head><style>.foo .bar {
  font-size: 1rem;
}

.foo {
  color: green;
  .bar {
    font-size: 1.4rem;
  }
}</style></head><body class='foo'><div class='bar'>Larger and green";
            var document = ParseDocument(source);
            var window = document.DefaultView!;
            var element = document.QuerySelector(".bar");
            var style = window.GetComputedStyle(element!);

            Assert.AreEqual("22.4px", style.GetFontSize());
        }

        [Test]
        public void CombinedSelectorNesting()
        {
            var source = @"<!doctype html><head><style>.foo {
  color: red;
  &.bar {
    color: green;
  }
}</style></head><body><div class='foo bar'>green";
            var document = ParseDocument(source);
            var window = document.DefaultView!;
            var element = document.QuerySelector(".bar");
            var style = window.GetComputedStyle(element!);

            Assert.AreEqual("rgba(0, 128, 0, 1)", style.GetColor());
        }

        [Test]
        public void ReversedSelectorNesting()
        {
            var source = @"<!doctype html><head><style>li {
  color: red;
  .list & {
    color: green;
  }
}</style></head><body><ul class='list'><li>green";
            var document = ParseDocument(source);
            var window = document.DefaultView!;
            var element = document.QuerySelector("li");
            var style = window.GetComputedStyle(element!);

            Assert.AreEqual("rgba(0, 128, 0, 1)", style.GetColor());
        }

        // the IE hacks of old style sheets, found on www.florian-rappl.de: a declaration starting
        // with `*` looks like a nested rule, whose prelude ends at `;` or `}` and is dropped,
        // instead of taking the rest of the style sheet with it
        [TestCase("a{color:red;*zoom:1}b{color:blue}", "a { color: rgba(255, 0, 0, 1) }", "b { color: rgba(0, 0, 255, 1) }")]
        [TestCase("a{*zoom:1;color:red}b{color:blue}", "a { color: rgba(255, 0, 0, 1) }", "b { color: rgba(0, 0, 255, 1) }")]
        [TestCase("a{*display:inline;*zoom:1;color:red;}b{color:blue}", "a { color: rgba(255, 0, 0, 1) }", "b { color: rgba(0, 0, 255, 1) }")]
        public void InvalidNestedRuleIsDroppedUpToItsSemicolon(string css, string first, string second)
        {
            var sheet = ParseStyleSheet(css);

            Assert.AreEqual(2, sheet.Rules.Length);
            Assert.AreEqual(first, sheet.Rules[0].CssText);
            Assert.AreEqual(second, sheet.Rules[1].CssText);
        }
    
        // declarations directly in a nested conditional group rule apply to the elements of the
        // style rule (the tractor store: .e_HomePage { @media (min-width: 500px) { display: grid } })
        [TestCase(".foo { color: red; @media (min-width: 500px) { color: green } }", "rgba(0, 128, 0, 1)")]
        [TestCase(".foo { color: red; @media (max-width: 499px) { color: blue } }", "rgba(255, 0, 0, 1)")]
        [TestCase(".foo{color:red;@media(max-width:499px){color:blue}@media(min-width:500px){color:green}}", "rgba(0, 128, 0, 1)")]
        [TestCase(".foo { @supports (display: grid) { color: green } }", "rgba(0, 128, 0, 1)")]
        [TestCase(".bar { color: red } .foo { @media (min-width: 500px) { color: green } }", "rgba(0, 128, 0, 1)")]
        public void NestedConditionalGroupRuleWithDeclarations(string css, string color)
        {
            var source = $"<!doctype html><head><style>{css}</style></head><body><div class='foo bar'>text";
            var document = ParseDocumentOnScreen(source);
            var style = document.DefaultView!.GetComputedStyle(document.QuerySelector("div")!);

            Assert.AreEqual(color, style.GetColor());
        }

        [Test]
        public void NestedConditionalGroupRuleWithNestedStyleRule()
        {
            var source = @"<!doctype html><head><style>.foo {
  @media (min-width: 500px) {
    .bar { color: green }
  }
}</style></head><body><div class='foo'><span class='bar'>green</span></div><span class='bar'>not";
            var document = ParseDocumentOnScreen(source);
            var window = document.DefaultView!;
            var elements = document.QuerySelectorAll(".bar");

            Assert.AreEqual("rgba(0, 128, 0, 1)", window.GetComputedStyle(elements[0]).GetColor());
            Assert.AreNotEqual("rgba(0, 128, 0, 1)", window.GetComputedStyle(elements[1]).GetColor());
        }

        [Test]
        public void NestedConditionalGroupRuleInNestedStyleRule()
        {
            var source = @"<!doctype html><head><style>.foo {
  .bar {
    @media (min-width: 500px) { color: green }
  }
}</style></head><body><div class='foo'><span class='bar'>green</span></div><span class='bar'>not";
            var document = ParseDocumentOnScreen(source);
            var window = document.DefaultView!;
            var elements = document.QuerySelectorAll(".bar");

            Assert.AreEqual("rgba(0, 128, 0, 1)", window.GetComputedStyle(elements[0]).GetColor());
            Assert.AreNotEqual("rgba(0, 128, 0, 1)", window.GetComputedStyle(elements[1]).GetColor());
        }

        private const String Red = "rgba(255, 0, 0, 1)";
        private const String Blue = "rgba(0, 0, 255, 1)";

        // a = .foo, b = .foo > b.bar, p = .foo > p.baz, c = .foo > i > b.bar, o = .foo + p.bar
        private const String Elements = "<div class=foo id=a><b class=bar id=b>b</b><p class=baz id=p>p</p><i><b class=bar id=c>c</b></i></div><p class=bar id=o>o</p>";

        /// <summary>
        /// Gets the ids of the elements whose own color is the given one.
        /// </summary>
        private static String Colored(String css, String color)
        {
            var document = ParseDocumentOnScreen("<!doctype html><style>" + css + "</style>" + Elements);
            var styles = document.DefaultView!.GetStyleCollection(document.Context.GetService<IRenderDevice>()!);
            return String.Concat(document.QuerySelectorAll("[id]").Where(m => styles.ComputeExplicitStyle(m).GetColor() == color).Select(m => m.Id));
        }

        [TestCase("p { color: red }", "p")]
        [TestCase("p.baz { color: red }", "p")]
        [TestCase("b { color: red } p { color: red }", "bpc")]
        [TestCase("b:first-child, p { color: red }", "bpc")]
        [TestCase("b:first-child{color:red}", "bc")]
        [TestCase("i { b { color: red } }", "c")]
        [TestCase("i b { color: red }", "c")]
        [TestCase("> .bar { color: red }", "b")]
        [TestCase("> b { color: red }", "b")]
        [TestCase("+ .bar { color: red }", "o")]
        [TestCase("~ p { color: red }", "o")]
        [TestCase("> i { > b { color: red } }", "c")]
        [TestCase(".bar { color: red }", "bc")]
        [TestCase(".bar, & > .baz { color: red }", "bpc")]
        [TestCase("> .bar, .baz { color: red }", "bp")]
        [TestCase("[title='&, >'], p { color: red }", "p")]
        [TestCase(":is(p, i > b) { color: red }", "pc")]
        [TestCase("i { &:not(.zz) { b { color: red } } }", "c")]
        [TestCase("i { .bar { &:not(.zz) { color: red } } }", "c")]
        [TestCase("/* > */ p { color: red }", "p")]
        public void NestedSelectorIsRelativeToItsParent(String nested, String ids)
        {
            Assert.AreEqual(ids, Colored(".foo { " + nested + " }", Red));
            // whatever follows is still there
            Assert.AreEqual("a", Colored(".foo { " + nested + " color: blue; }", Blue));
            Assert.AreEqual("o", Colored(".foo { " + nested + " } #o#o { color: blue }", Blue));
        }

        [TestCase("@media (orientation: landscape) { color: red }", "a")]
        [TestCase("@media (orientation: portrait) { color: red }", "")]
        [TestCase("@media all { p { color: red } }", "p")]
        [TestCase("@media all { > .bar { color: red } }", "b")]
        [TestCase("@supports (color: red) { color: red; p { color: red } }", "ap")]
        [TestCase("@supports (color: nope) { color: red }", "")]
        [TestCase("@layer { color: red }", "a")]
        [TestCase("@layer x { color: red; .bar { color: red } }", "abc")]
        [TestCase("@layer x.y { &:not(.zz) { color: red } }", "a")]
        [TestCase("@media all { @layer x { @supports (color: red) { color: red } } }", "a")]
        [TestCase("i { @layer x { b { color: red } } }", "c")]
        [TestCase("@scope (.bar) { color: red }", "bco")]
        [TestCase("@scope (& > .bar) { color: red }", "b")]
        [TestCase("@scope (& > .bar) { & { color: red } }", "b")]
        [TestCase("@scope (&) { :scope { color: red } }", "a")]
        [TestCase("@scope (&) { > .bar { color: red } }", "b")]
        [TestCase("@scope (&) { b { color: red } }", "bc")]
        [TestCase("@scope (&) to (i) { b { color: red } }", "b")]
        [TestCase("@scope (&) to (& > i) { b { color: red } }", "b")]
        [TestCase("@scope (&) to (> i) { b { color: red } }", "b")]
        [TestCase("@scope (&) { @media all { color: red; > .bar { color: red } } }", "ab")]
        [TestCase("i { @scope (&:not(.zz)) { b { color: red } } }", "c")]
        // there is no such container, and no transition that starts
        [TestCase("@container (width > 1px) { color: red }", "")]
        [TestCase("@starting-style { color: red }", "")]
        // not allowed in a style rule
        [TestCase("@layer x;", "")]
        [TestCase("@font-face { font-family: x }", "")]
        [TestCase("@unknown x;", "")]
        [TestCase("@unknown { color: red }", "")]
        public void NestedGroupRuleAppliesToItsParent(String nested, String ids)
        {
            Assert.AreEqual(ids, Colored(".foo { " + nested + " }", Red));
            Assert.AreEqual("o", Colored(".foo { " + nested + " } #o#o { color: blue }", Blue));

            // the declarations before and after it are still there
            var sheet = ParseStyleSheet(".foo { width: 1px; " + nested + " height: 2px }");
            var rule = (ICssStyleRule)sheet.Rules[0];
            Assert.AreEqual("1px", rule.Style.GetWidth());
            // the ones after a rule are in a rule of their own, unless the rule was dropped
            var last = rule.Rules.Length > 0 ? (ICssStyleRule)rule.Rules[rule.Rules.Length - 1] : rule;
            Assert.AreEqual("2px", last.Style.GetHeight());
        }

        [Test]
        public void RulesInADescriptorBlockDoNotEndTheSurroundingRule(
            [Values("@font-face", "@page", "@counter-style x", "@font-feature-values x", "@position-try --x", "@view-transition", "@property --x", "@keyframes x { from")] String rule,
            [Values("&{width:1px;height:1px;}", "& { width: 1px }", "a{width:1px;height:1px}", ".a > b{width:1px;}", "a:hover{width:1px;}", "{width:1px;}", "&{b{width:1px;}height:1px;}", "@media all{&{width:1px;}}", "@media all;", "&;", "*{}")] String nested,
            [Values("@media all", "@layer x", "@scope (.foo)", "@supports (color: red)")] String group)
        {
            var close = rule.StartsWith("@keyframes") ? "}}" : "}";

            foreach (var end in new[] { "", "margin: 3px;", "margin: 3px" })
            {
                var sheet = ParseStyleSheet(group + " { " + rule + " { margin: 2px; " + nested + end + close + " .foo { color: red } } b { color: blue }");

                Assert.AreEqual(2, sheet.Rules.Length, sheet.ToCss());
                var rules = ((ICssGroupingRule)sheet.Rules[0]).Rules;
                Assert.AreEqual(".foo", ((ICssStyleRule)rules[rules.Length - 1]).SelectorText);
                Assert.AreEqual("b", ((ICssStyleRule)sheet.Rules[1]).SelectorText);
                StringAssert.DoesNotContain("1px", sheet.ToCss());
            }
        }

        [TestCase("&{width:1px;}")]
        [TestCase("a{width:1px}")]
        [TestCase("a:hover{width:1px}")]
        [TestCase("{width:1px}")]
        [TestCase("@top-left{width:1px}")]
        public void DeclarationsContinueAfterARuleInADescriptorBlock(String nested)
        {
            var sheet = ParseStyleSheet("@page { " + nested + " margin: 3px } @font-face { " + nested + " font-family: x } b { color: blue }");

            Assert.AreEqual(3, sheet.Rules.Length);
            Assert.AreEqual("3px", ((ICssPageRule)sheet.Rules[0]).Style.GetMargin());
            Assert.AreEqual("x", ((ICssFontFaceRule)sheet.Rules[1]).Family);
        }

        [TestCase(".foo { & { color: blue } color: red }")]
        [TestCase(".foo { color: blue; &.foo { width: 1px } color: red; & { width: 2px } }")]
        [TestCase(".foo { color: red; @media all { & { color: blue } color: red } }")]
        [TestCase(".foo { @media all { color: blue } color: red }")]
        [TestCase(".foo { @layer x { color: blue } color: red }")]
        [TestCase(".foo { @scope (&) { :scope { color: blue } } color: red }")]
        [TestCase("@scope (.foo) { :where(:scope) { color: blue } color: red }")]
        [TestCase(".foo { & { color: blue; & { color: blue } color: red } }")]
        public void DeclarationsAfterANestedRuleWinOverIt(String source)
        {
            Assert.AreEqual("a", Colored(source, Red));
            // also when parsed again from what is serialized
            Assert.AreEqual("a", Colored(ParseStyleSheet(source).ToCss(), Red));
            Assert.AreEqual("a", Colored(ParseStyleSheet(source).ToCss(new MinifyStyleFormatter()), Red));
        }

        [Test]
        public void DeclarationsStillLoseAgainstANestedRuleOfHigherSpecificity()
        {
            Assert.AreEqual("a", Colored(".foo { &#a { color: red } color: blue }", Red));
        }

        [Test]
        public void DeclarationsAfterANestedRuleAreSerializedInOrder()
        {
            const String Source = ".foo { color: red; & .a { color: blue } width: 1px; height: 1px; @media all { color: red; & .b { color: blue } width: 2px } margin: 0 }";
            var sheet = ParseStyleSheet(Source);
            var rule = (ICssStyleRule)sheet.Rules[0];

            Assert.AreEqual(1, rule.Style.Length);
            Assert.AreEqual(4, rule.Rules.Length);
            Assert.AreEqual(3, ((ICssMediaRule)rule.Rules[2]).Rules.Length);

            var text = sheet.ToCss();
            var parts = new[] { "color: ", ".a", "width: 1px", "height: 1px", "@media", ".b", "width: 2px", "margin: 0" };
            var position = -1;

            foreach (var part in parts)
            {
                var next = text.IndexOf(part, StringComparison.Ordinal);
                Assert.Greater(next, position, part + " in " + text);
                position = next;
            }

            Assert.AreEqual(text, ParseStyleSheet(text).ToCss());
            Assert.AreEqual(ParseStyleSheet(Source).ToCss(new MinifyStyleFormatter()), ParseStyleSheet(text).ToCss(new MinifyStyleFormatter()));
        }

        [TestCase("@media all { color: red }", CssRuleType.Media)]
        [TestCase("@supports (color: red) { color: red }", CssRuleType.Supports)]
        [TestCase("@layer x { color: red }", CssRuleType.Layer)]
        [TestCase("@scope (.x) { color: red }", CssRuleType.Scope)]
        [TestCase("@container x (width > 1px) { color: red }", CssRuleType.Container)]
        [TestCase("@starting-style { color: red }", CssRuleType.StartingStyle)]
        public void NestedGroupRuleIsInTheRulesOfItsParent(String nested, CssRuleType type)
        {
            var parent = (ICssStyleRule)ParseStyleSheet(".foo { " + nested + " }").Rules[0];

            Assert.AreEqual(1, parent.Rules.Length);
            var group = (ICssGroupingRule)parent.Rules[0];
            Assert.AreEqual(type, group.Type);
            Assert.AreSame(parent, group.Parent);
            Assert.AreEqual(1, group.Rules.Length);
            Assert.AreSame(group, group.Rules[0].Parent);
            Assert.AreEqual("red", ((ICssStyleRule)group.Rules[0]).Style.GetColor() == Red ? "red" : "");
        }

        [TestCase(".foo { @layer x { color: red } @layer y { color: blue } }", Blue)]
        [TestCase(".foo { @layer x { &.foo.foo { color: red } } @layer y { color: blue } }", Blue)]
        [TestCase(".foo { @layer x { color: blue } color: red } .foo { @layer y { color: blue } }", Red)]
        [TestCase("@layer y, x; .foo { @layer x { color: red } @layer y { color: blue } }", Red)]
        [TestCase(".foo { @layer y { width: 1px } } @layer x { .foo { color: red } } @layer y { .foo { color: blue } }", Red)]
        [TestCase("@layer x { .foo { @layer y { color: blue } color: red } }", Red)]
        [TestCase("@layer x.y, x.z; @layer x { .foo { @layer z { color: red } @layer y { color: blue } } }", Red)]
        [TestCase(".foo { @layer x { color: red !important } @layer y { color: blue !important } }", Red)]
        public void NestedLayersTakePartInTheirOrder(String css, String color)
        {
            Assert.AreEqual("a", Colored(css, color));
        }

        [TestCase("#none, .foo { p { color: red } } .foo > .baz.baz { color: blue }", Red)]
        [TestCase(".foo { p { color: red } } .foo p { color: blue }", Blue)]
        [TestCase("p { .foo & { color: red } } .foo p { color: blue }", Blue)]
        [TestCase("p { .foo.foo & { color: red } } .foo p { color: blue }", Red)]
        public void NestedSelectorHasTheSpecificityOfItsParent(String css, String color)
        {
            StringAssert.Contains("p", Colored(css, color));
        }

        [TestCase("@scope (.foo) { color: red }", "a")]
        [TestCase("@scope (.foo) { & > .bar { color: red } }", "b")]
        [TestCase("@scope (.foo) { > .bar { color: red } }", "b")]
        [TestCase("@scope (.foo) { b { color: red } }", "bc")]
        [TestCase("@scope (.foo) { @media all { .bar { color: red } } }", "bc")]
        [TestCase("@scope (.foo) { i { b { color: red } } }", "c")]
        public void ScopeHoldsDeclarationsAndRelativeSelectors(String css, String ids)
        {
            Assert.AreEqual(ids, Colored(css, Red));
            Assert.AreEqual("o", Colored(css + " #o#o { color: blue }", Blue));
        }

        [TestCase(".foo { @media all { color: red } }")]
        [TestCase(".foo { width: 1px; @media all { color: red; p { color: red } } p { color: red } }")]
        [TestCase(".foo { &>.bar { color: red } b:first-child, p { color: red } }")]
        [TestCase(".foo { @layer x { color: red } @supports (color: red) { p { color: red } } }")]
        [TestCase(".foo { @scope (&) to (& > i) { & { color: red } .bar { color: red } } }")]
        [TestCase(".foo { @container x (width > 1px) { color: red } @starting-style { color: red } }")]
        [TestCase(".foo { i { b { color: red } } }")]
        public void NestedRulesAreSerialized(String css)
        {
            var expected = css.Replace("red", Red).Replace("(color: " + Red + ")", "(color: red)");
            var sheet = ParseStyleSheet(css);
            Assert.AreEqual(expected, sheet.Rules[0].CssText);

            foreach (var formatter in new IStyleFormatter[] { CssStyleFormatter.Instance, new MinifyStyleFormatter(), new PrettyStyleFormatter() })
            {
                Assert.AreEqual(expected, ParseStyleSheet(sheet.ToCss(formatter)).Rules[0].CssText);
            }

            Assert.AreEqual(Colored(css, Red), Colored(sheet.ToCss(), Red));
        }

        [Test]
        public void NestedRulesAreFormatted()
        {
            var sheet = ParseStyleSheet(".foo { width: 1px; p { height: 2px } i { } @media all { height: 3px } }");
            Assert.AreEqual(".foo{width:1px;p{height:2px}@media all{height:3px}}", sheet.ToCss(new MinifyStyleFormatter()));
            StringAssert.Contains("\n\tp {\n\t\theight: 2px;\n\t}", sheet.ToCss(new PrettyStyleFormatter()));
        }

        [Test]
        public void NestedRulesFollowTheRuleTheyAreIn()
        {
            var document = ParseDocumentOnScreen("<!doctype html><style>.foo { color: green } .zz { @media all { width: 1px } }</style>" + Elements);
            var sheet = (ICssStyleSheet)document.StyleSheets[0]!;
            var first = (ICssStyleRule)sheet.Rules[0];
            var second = (ICssStyleRule)sheet.Rules[1];
            String Color(String id) => document.DefaultView!.GetComputedStyle(document.GetElementById(id)!).GetColor();

            first.CssText = ".foo { &.foo > .bar { color: red } p { color: blue } }";
            Assert.AreEqual(2, first.Rules.Length);
            Assert.AreSame(first, first.Rules[0].Parent);
            Assert.AreEqual(Red, Color("b"));
            Assert.AreEqual(Blue, Color("p"));

            first.SelectorText = "i";
            Assert.AreNotEqual(Blue, Color("p"));

            ((ICssGroupingRule)second.Rules[0]).Insert("&.bar { color: red }", 1);
            Assert.AreNotEqual(Red, Color("o"));
            second.SelectorText = "p";
            Assert.AreEqual(Red, Color("o"));

            ((ICssStyleRule)((ICssGroupingRule)second.Rules[0]).Rules[1]).SelectorText = "&.baz";
            Assert.AreEqual(Red, Color("p"));
            Assert.AreNotEqual(Red, Color("o"));
        }

        [TestCase(".foo::before { @media all { color: red } }")]
        [TestCase(".foo { &::before { color: red } }")]
        [TestCase(".foo { @media all { &::before { color: red } } }")]
        [TestCase(".foo { @layer x { &::before { color: red } } }")]
        public void NestedRulesApplyToPseudoElements(String css)
        {
            var document = ParseDocumentOnScreen("<!doctype html><style>" + css + "</style>" + Elements);
            var element = document.GetElementById("a")!;
            Assert.AreEqual(Red, document.DefaultView!.GetComputedStyle(element, "::before").GetColor());
            Assert.AreNotEqual(Red, document.DefaultView!.GetComputedStyle(element).GetColor());
        }

        [TestCase("a:b { color: red }")]
        [TestCase("(x) { color: red }")]
        [TestCase("colr red;")]
        [TestCase("1px { color: red }")]
        public void InvalidNestedRuleIsDropped(String nested)
        {
            Assert.AreEqual(".foo { width: 1px; p { width: 2px } }", ParseStyleSheet(".foo { " + nested + " width: 1px; p { width: 2px } }").Rules[0].CssText);
        }

        [Test]
        public void DeclarationsInRulesNestedInHostApply()
        {
            var document = ParseDocumentOnScreen("<!doctype html><div id=h></div>");
            var host = document.GetElementById("h")!;
            host.AttachShadow().InnerHtml = "<style>:host { @media all { color: red } @media print { color: blue } }</style><p>x</p>";
            Assert.AreEqual(Red, document.DefaultView!.GetComputedStyle(host).GetColor());
        }
    }
}
