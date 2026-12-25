#nullable disable
namespace AngleSharp.Css.Tests.Styling
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.RenderTree;
    using AngleSharp.Css.Values;
    using AngleSharp.Dom;
    using AngleSharp.Html.Dom;
    using AngleSharp.Html.Parser;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    /// <summary>
    /// Rendering a document again keeps the styles of the elements that did not change (see
    /// RenderStyleCache), which must give the same render tree as styling everything again.
    /// </summary>
    [TestFixture]
    public class IncrementalRenderTests
    {
        private const String Sheet = @"
            .a .b { color: red } .a > .c { margin-left: 3px }
            .s + .t { padding-top: 2px } .s ~ div .u { border-top: 1px solid blue }
            .x:not(.y) { font-weight: 700 } :is(.p .q) { text-decoration: underline }
            .n { .m { color: green } & > .k { color: purple } }
            .ng { @layer z { > .gk { color: gray } } @scope (& > .sc) { span { color: pink } } u { color: aqua } }
            .h:has(.hh) { background-color: yellow } [data-x] span { letter-spacing: 1px }
            #idd .c2 { word-spacing: 2px } li:first-child { font-style: italic } li + li { margin-top: 1px }
            p:empty { display: none } .w { width: inherit } input:checked + label { color: orange }
            .vw { width: 10vw } @media (min-width: 900px) { .mq { color: teal } }
            .r { font-size: 2rem } div::before { content: attr(data-before) }
            .pc:hover { color: navy } .fc:first-child { color: maroon }
            .root { padding-left: var(--z, 1px) } .hidden { display: none }
            #pop:popover-open + span { color: coral } dialog:modal ~ span { color: gold }
            .fw:focus-within > span { color: tan } a:focus + span { color: plum } :link > b { color: lime }
            .cq { container-type: inline-size; width: 400px } @container (width > 300px) { .ci { color: teal } }
            .lh { width: 2lh; height: 2rlh; margin-top: 10vi } .cu { padding-left: 10cqw } .ci { @container style(--mode: on) { margin-left: 5px } } .cl { color: red; b { color: blue } color: tomato }";

        private const String Body = @"
            <div id=root class=root>
              <div id=d1><span id=s1 class=b>b</span><span id=s2 class=c>c</span><p id=pe class=q></p></div>
              <div id=d2 class=s></div><div id=d3 class=t><div><span id=u class=u>u</span></div></div>
              <span id=x class=x>x</span>
              <div id=n class=n><div id=m class=m><span class=k id=k>k</span></div><span class=k id=k2>k2</span></div>
              <div id=ng class=ng><span class=gk id=gk>g</span><div class=sc id=sc><span id=scs>s</span></div><i><u id=gu>u</u></i></div>
              <div id=h class=h><span id=hh>hh</span></div>
              <div id=dx><span id=sx>sx</span></div>
              <div id=ic><span class=c2 id=c2>c2</span></div>
              <ul id=ul><li id=l1>1</li><li id=l2>2</li></ul>
              <div id=w1 style='width: 10px'><div class=w id=w2><div class=w id=w3>w</div></div></div>
              <input type=checkbox id=cb><label id=lb>l</label>
              <div class='vw mq' id=vw>v</div>
              <span class=r id=r>r</span>
              <div id=pc class=pc><span id=pcs>p</span></div>
              <div><span id=fc class=fc>f</span></div>
              <table id=tb><tr><td id=td>t</td></tr></table>
              <div id=pop popover>p</div><span id=afterpop>a</span>
              <dialog id=dlg>d</dialog><span id=afterdlg>a</span>
              <div class=fw><a id=fa href='#f'>f</a><span id=afterfa>a</span></div>
              <a id=ln><b id=lnb>b</b></a>
              <div id=cq class=cq><p id=cp><span class=ci id=ci>c</span><i><u class=cu id=cu>c</u></i></p></div><div id=cl>c</div>
              <div id=lhp><span class=lh id=lh>l</span></div>
            </div>";

        private static IEnumerable<TestCaseData> Changes()
        {
            yield return Change("inline inherited value", d => E(d, "root").GetStyle().SetProperty("color", "blue"));
            yield return Change("inline value inherited explicitly", d => E(d, "w1").GetStyle().SetProperty("width", "20px"));
            yield return Change("inline value not inherited", d => E(d, "d1").GetStyle().SetProperty("margin-top", "4px"));
            yield return Change("style attribute", d => E(d, "d1").SetAttribute("style", "font-size: 30px"));
            yield return Change("style attribute removed", d => E(d, "w1").RemoveAttribute("style"));
            yield return Change("inline declaration changed directly", d => E(d, "w1").GetStyle().GetProperty("width").Value = "3em");
            yield return Change("class of an ancestor", d => E(d, "d1").ClassList.Add("a"));
            yield return Change("class of a preceding sibling", d => E(d, "d2").ClassList.Remove("s"));
            yield return Change("class in :not()", d => E(d, "x").ClassList.Add("y"));
            yield return Change("class in :is()", d => E(d, "d1").ClassList.Add("p"));
            yield return Change("class of a nesting rule", d => E(d, "n").ClassList.Remove("n"));
            yield return Change("class of a rule with group rules", d => E(d, "ng").ClassList.Remove("ng"));
            yield return Change("class of a rule in a nested layer", d => E(d, "gk").ClassList.Remove("gk"));
            yield return Change("class of a nested scope", d => E(d, "sc").ClassList.Remove("sc"));
            yield return Change("class of a nested rule", d => E(d, "m").ClassList.Remove("m"));
            yield return Change("line height of a parent", d => E(d, "lhp").GetStyle().SetProperty("line-height", "30px"));
            yield return Change("line height of the root", d => d.DocumentElement.SetAttribute("style", "line-height: 40px"));
            yield return Change("writing mode of the root", d => d.DocumentElement.SetAttribute("style", "writing-mode: vertical-rl"));
            yield return Change("size of a container", d => E(d, "cq").GetStyle().SetProperty("width", "200px"));
            yield return Change("type of a container", d => E(d, "cq").ClassList.Remove("cq"));
            yield return Change("custom property of a style query", d => E(d, "cq").GetStyle().SetProperty("--mode", "on"));
            yield return Change("condition of a container rule", d => Sheet0(d).Rules.OfType<ICssContainerRule>().First().ConditionText = "(width > 500px)");
            yield return Change("class of a rule with declarations after a nested one", d => E(d, "cl").ClassList.Add("cl"));
            yield return Change("class in :has()", d => E(d, "hh").ClassList.Add("hh"));
            yield return Change("attribute of an ancestor", d => E(d, "dx").SetAttribute("data-x", "1"));
            yield return Change("id of an ancestor", d => E(d, "ic").Id = "idd", repeatable: false);
            yield return Change("class hiding a subtree", d => E(d, "d3").ClassList.Add("hidden"));
            yield return Change("child inserted first", d => E(d, "ul").Prepend(d.CreateElement("li")));
            yield return Change("child removed", d => E(d, "l1").Remove(), repeatable: false);
            yield return Change("element moved", d => E(d, "root").AppendChild(E(d, "d2")));
            yield return Change("text of an empty element", d => E(d, "pe").TextContent = "now");
            yield return Change("checkedness", d => ((IHtmlInputElement)E(d, "cb")).IsChecked = true);
            yield return Change("forced hover", d => E(d, "pc").SetPseudoClass("hover"));
            yield return Change("forced structural state", d => E(d, "fc").SetPseudoClass("first-child", false));
            yield return Change("font size of the root", d => d.DocumentElement.GetStyle().SetProperty("font-size", "20px"));
            yield return Change("attribute read by attr()", d => E(d, "d1").SetAttribute("data-before", "B"));
            yield return Change("attribute of a table", d => E(d, "tb").SetAttribute("border", "1"));
            yield return Change("popover shown", d => ((IHtmlElement)E(d, "pop")).ShowPopover(), repeatable: false);
            yield return Change("dialog shown as a modal", d => ((IHtmlDialogElement)E(d, "dlg")).ShowModal(), repeatable: false);
            yield return Change("focus", d => ((IHtmlElement)E(d, "fa")).DoFocus(), repeatable: false);
            yield return Change("element becoming a link", d => E(d, "ln").SetAttribute("href", "#x"));
            yield return Change("rule inserted", d => Sheet0(d).Insert(".b { color: lime }", Sheet0(d).Rules.Length));
            yield return Change("declaration of a rule", d => StyleRule(d, ".x:not(.y)").Style.SetProperty("font-weight", "300"));
            yield return Change("declaration of a rule changed directly", d => StyleRule(d, ".r").Style.GetProperty("font-size").Value = "3rem");
            yield return Change("priority of a declaration changed directly", d => StyleRule(d, "#idd .c2").Style.GetProperty("word-spacing").IsImportant ^= true);
            yield return Change("inline declaration added without the attribute", d => ((CssStyleDeclaration)E(d, "d1").GetStyle()).AddProperty(
                new CssProperty("margin-left", ValueConverters.LengthConverter, PropertyFlags.None, new CssLengthValue(9, CssLengthValue.Unit.Px))));
            yield return Change("selector of a rule", d => StyleRule(d, ".a .b").SelectorText = "#root .b", repeatable: false);
            yield return Change("declaration of a nested rule", d => ((ICssStyleRule)StyleRule(d, ".n").Rules[0]).Style.SetProperty("color", "olive"));
            yield return Change("condition of a media rule", d => Sheet0(d).Rules.OfType<ICssMediaRule>().First().Media.MediaText = "(max-width: 900px)");
            yield return Change("registered property", d => d.DefaultView.RegisterProperty(new PropertyDefinition
            {
                Name = "--z",
                Syntax = "<length>",
                Inherits = true,
                InitialValue = "3px",
            }), repeatable: false);
        }

        private static TestCaseData Change(String name, Action<IDocument> change, Boolean repeatable = true) =>
            new TestCaseData(change, repeatable).SetName("KeptStylesFollow: " + name);

        [TestCaseSource(nameof(Changes))]
        public void RenderingAfterAChangeGivesTheSameTreeAsRenderingAnew(Action<IDocument> change, Boolean repeatable)
        {
            var document = Parse();
            AssertSameAsFresh(document, "initial");
            change(document);
            AssertSameAsFresh(document, "after the change");

            if (repeatable)
            {
                // and once more, i.e., with what was kept the second time
                change(document);
                AssertSameAsFresh(document, "after the change again");
            }
        }

        [Test]
        public void RenderingAfterAllChangesInARowGivesTheSameTreeAsRenderingAnew()
        {
            var document = Parse();
            AssertSameAsFresh(document, "initial");

            foreach (var data in Changes())
            {
                ((Action<IDocument>)data.Arguments[0])(document);
                AssertSameAsFresh(document, data.TestName);
            }
        }

        [Test]
        public void ChangingTheDeviceRestylesTheDocument()
        {
            var device = new DefaultRenderDevice { ViewPortWidth = 800, ViewPortHeight = 600 };
            var document = Parse(device);
            AssertSameAsFresh(document, "initial");
            device.ViewPortWidth = 1000;
            AssertSameAsFresh(document, "wider");
        }

        [Test]
        public void RenderingASubtreeAgainKeepsWhatDidNotChange()
        {
            var document = Parse();
            var window = document.DefaultView;
            var tree = window.Render();
            var parent = Find(tree, "root");

            E(document, "w1").GetStyle().SetProperty("width", "25px");
            var node = window.Render(E(document, "w1"), parent);

            AppContext.SetSwitch(RenderStyleCache.DisableSwitch, true);

            try
            {
                Assert.AreEqual(Describe(Find(window.Render(), "w1")), Describe(node));
            }
            finally
            {
                AppContext.SetSwitch(RenderStyleCache.DisableSwitch, false);
            }
        }

        [Test]
        public void ChangingAValueNotInheritedOnlyStylesTheElement()
        {
            var html = new StringBuilder("<style>.item { color: red }</style><div id=top>");

            for (var i = 0; i < 50; i++)
            {
                html.Append("<div class=item><span>x</span></div>");
            }

            html.Append("</div>");
            var document = Parse(html.ToString());
            var window = document.DefaultView;
            var builder = RenderTreeBuilder.GetInstance(window);
            var parent = Find(window.Render(), "top").Parent;

            E(document, "top").GetStyle().SetProperty("margin-left", "7px");
            window.Render(E(document, "top"), parent);

            Assert.AreEqual(1, builder.ElementsMatched);
            Assert.AreEqual(1, builder.StylesComputed);

            // an inherited value is computed where it is declared, but the items hide it from
            // the elements in them, and nothing is matched again
            E(document, "top").GetStyle().SetProperty("color", "blue");
            window.Render(E(document, "top"), parent);

            Assert.AreEqual(1, builder.ElementsMatched);
            Assert.AreEqual(51, builder.StylesComputed);
            AssertSameAsFresh(document, "an inherited value the items declare");

            // the elements only pass on some inherited values, i.e., are not computed again
            E(document, "top").GetStyle().SetProperty("cursor", "pointer");
            var span = Find(window.Render(), "top").Children.First().Children.OfType<ElementRenderNode>().First();

            Assert.AreEqual(1, builder.StylesComputed);
            Assert.AreEqual("pointer", span.ComputedStyle.GetPropertyValue("cursor"));
            AssertSameAsFresh(document, "an inherited value passed on");

            // but others are looked at when computing them
            E(document, "top").GetStyle().SetProperty("font-size", "30px");
            window.Render();

            Assert.AreEqual(101, builder.StylesComputed);
            AssertSameAsFresh(document, "the font size");
        }

        [Test]
        public void TogglingAClassOnlyMatchesTheElementsItMayChange()
        {
            var html = new StringBuilder("<style>.on { margin-left: 2px } .on > b { color: red }</style><div id=top>");

            for (var i = 0; i < 50; i++)
            {
                html.Append("<div id=d").Append(i).Append("><b>x</b><i>y</i></div>");
            }

            html.Append("</div>");
            var document = Parse(html.ToString());
            var window = document.DefaultView;
            var builder = RenderTreeBuilder.GetInstance(window);
            window.Render();

            E(document, "d7").ClassList.Add("on");
            window.Render();

            // the element and its children (.on > b), but none of the others
            Assert.AreEqual(3, builder.ElementsMatched);
            Assert.AreEqual("rgba(255, 0, 0, 1)", Find(window.Render(), "d7").Children.OfType<ElementRenderNode>().First().ComputedStyle.GetPropertyValue("color"));
        }

        private static IEnumerable<TestCaseData> ChangesOfAnotherDocument()
        {
            yield return Other("rule inserted", d => Sheet0(d).Insert(".b { color: lime }", 0));
            yield return Other("declaration of a rule", d => StyleRule(d, ".x:not(.y)").Style.SetProperty("font-weight", "300"));
            yield return Other("declaration of a rule changed directly", d => StyleRule(d, ".r").Style.GetProperty("font-size").Value = "3rem");
            yield return Other("selector of a rule", d => StyleRule(d, ".a .b").SelectorText = "#root .b");
            yield return Other("condition of a media rule", d => Sheet0(d).Rules.OfType<ICssMediaRule>().First().Media.MediaText = "(max-width: 900px)");
            yield return Other("inline declaration changed directly", d => E(d, "w1").GetStyle().GetProperty("width").Value = "3em");
            yield return Other("forced structural state", d => E(d, "fc").SetPseudoClass("first-child", false));
        }

        private static TestCaseData Other(String name, Action<IDocument> change) =>
            new TestCaseData(change).SetName("KeptStylesStay: " + name + " in another document");

        [TestCaseSource(nameof(ChangesOfAnotherDocument))]
        public void ChangingAnotherDocumentKeepsTheStyles(Action<IDocument> change)
        {
            var document = Parse();
            var other = Parse();
            var window = document.DefaultView;
            var builder = RenderTreeBuilder.GetInstance(window);
            window.Render();
            other.DefaultView.Render();
            // the elements matched every time (e.g. for :hover)
            window.Render();
            var matched = builder.ElementsMatched;
            var computed = builder.StylesComputed;

            change(other);
            window.Render();

            Assert.AreEqual(matched, builder.ElementsMatched);
            Assert.AreEqual(computed, builder.StylesComputed);

            // while the same change of the document itself is seen
            change(document);
            AssertSameAsFresh(document, "changed itself");
        }

        [Test]
        public void PopoversAndDialogsRemovedAreNotHeld()
        {
            var document = Parse();
            var window = document.DefaultView;
            var cache = RenderTreeBuilder.GetInstance(window).StyleCache;
            window.Render();
            var followed = cache.CandidateCount;

            for (var i = 0; i < 20; i++)
            {
                var popover = document.CreateElement("div");
                popover.SetAttribute("popover", "");
                var holder = document.CreateElement("section");
                holder.AppendChild(document.CreateElement("dialog"));
                document.Body.AppendChild(popover);
                document.Body.AppendChild(holder);
                window.Render();
                popover.Remove();
                holder.Remove();
                AssertSameAsFresh(document, "removed " + i);
            }

            Assert.AreEqual(followed, cache.CandidateCount);

            E(document, "pop").RemoveAttribute("popover");
            window.Render();
            Assert.AreEqual(followed - 1, cache.CandidateCount);
        }

        [Test]
        public void PopoversMovedOrMadeAgainAreStillFollowed()
        {
            var document = Parse();
            var window = document.DefaultView;
            var pop = (IHtmlElement)E(document, "pop");
            AssertSameAsFresh(document, "initial");

            // moved: removed, and then added
            E(document, "afterpop").Before(pop);
            E(document, "afterpop").Before(pop);
            AssertSameAsFresh(document, "moved");
            pop.ShowPopover();
            AssertSameAsFresh(document, "shown after the move");

            pop.HidePopover();
            pop.RemoveAttribute("popover");
            AssertSameAsFresh(document, "no popover");
            pop.SetAttribute("popover", "");
            pop.ShowPopover();
            AssertSameAsFresh(document, "a popover again, shown");
        }

        [Test]
        public void VolatileRulesOnlyMatchTheirCandidatesAgain()
        {
            var html = new StringBuilder("<style>.b { color: red } .h:hover { color: blue } .o:hover .i, .i { color: green } .i.j { color: gray }</style><div id=top class=o>");

            for (var i = 0; i < 50; i++)
            {
                html.Append("<b class=h id=h").Append(i).Append(">x</b><i class='i j'>y</i>");
            }

            var document = Parse(html.Append("</div>").ToString());
            var window = document.DefaultView;
            var builder = RenderTreeBuilder.GetInstance(window);
            window.Render();
            window.Render();

            Assert.AreEqual(0, builder.ElementsMatched);
            Assert.AreEqual(0, builder.StylesComputed);

            // the state is not followed by the DOM, but the element has other matches
            E(document, "h7").SetPseudoClass("hover");
            Assert.AreEqual("rgba(0, 0, 255, 1)", Find(window.Render(), "h7").ComputedStyle.GetPropertyValue("color"));
            Assert.AreEqual(1, builder.StylesComputed);

            // the same rule matches, but by the selector of its list with a higher specificity
            E(document, "top").SetPseudoClass("hover");
            AssertSameAsFresh(document, "hovered parent");

            E(document, "h7").SetPseudoClass("hover", false);
            E(document, "top").SetPseudoClass("hover", false);
            AssertSameAsFresh(document, "not hovered any more");
        }

        [Test]
        public void AnElementBecomingACandidateOfAVolatileRuleIsMatchedByIt()
        {
            var document = Parse("<style>.o .h:hover { color: blue }</style><div id=top><b class=h id=h>x</b></div>");
            E(document, "h").SetPseudoClass("hover");
            AssertSameAsFresh(document, "initial");
            E(document, "top").ClassList.Add("o");
            Assert.AreEqual("rgba(0, 0, 255, 1)", Find(document.DefaultView.Render(), "h").ComputedStyle.GetPropertyValue("color"));
            E(document, "top").ClassList.Remove("o");
            AssertSameAsFresh(document, "no candidate any more");
        }

        [Test]
        public void TogglingAClassOfAnAncestorOnlyMatchesTheSubjectsOfItsRules()
        {
            var html = new StringBuilder("<style>.dark .card { color: white } .dark .card.on::before { content: 'x' }</style><div id=top>");

            for (var i = 0; i < 50; i++)
            {
                html.Append(i % 10 == 0 ? "<p class='card on'>x</p>" : "<p class=other>y</p>");
            }

            var document = Parse(html.Append("</div>").ToString());
            var window = document.DefaultView;
            var builder = RenderTreeBuilder.GetInstance(window);
            window.Render();
            E(document, "top").ClassList.Add("dark");
            window.Render();

            // the element and the five cards in it
            Assert.AreEqual(6, builder.ElementsMatched);
            AssertSameAsFresh(document, "dark");
            E(document, "top").ClassList.Remove("dark");
            AssertSameAsFresh(document, "light");
        }

        [Test]
        public void PseudoElementsAreKeptAndFollowTheirElement()
        {
            var document = Parse("<style>b::before { content: 'x'; margin-left: 1em } .h:hover::after { content: 'y' } .n::before { content: none }</style><div id=top><b class=h id=b>x</b><b>y</b></div>");
            var window = document.DefaultView;
            var builder = RenderTreeBuilder.GetInstance(window);
            window.Render();
            window.Render();
            Assert.AreEqual(0, builder.StylesComputed);

            E(document, "b").SetPseudoClass("hover");
            AssertSameAsFresh(document, "an ::after by a state");
            E(document, "top").GetStyle().SetProperty("color", "red");
            AssertSameAsFresh(document, "a value the pseudo-elements pass on");
            E(document, "top").GetStyle().SetProperty("font-size", "30px");
            AssertSameAsFresh(document, "the font size");
            E(document, "b").ClassList.Add("n");
            AssertSameAsFresh(document, "without content");
            StyleRule(document, "b::before").Style.SetProperty("content", "'z'");
            AssertSameAsFresh(document, "another content");
            StyleRule(document, "b::before").Style.RemoveProperty("content");
            AssertSameAsFresh(document, "no rule with content");
            StyleRule(document, "b::before").Style.SetProperty("content", "'z'");
            AssertSameAsFresh(document, "content again");
        }

        [Test]
        public void ChangingARuleOnlyComputesTheElementsItStyles()
        {
            var html = new StringBuilder("<style>.a { margin-left: 1px } .b { color: red }</style>");

            for (var i = 0; i < 50; i++)
            {
                html.Append("<p class=").Append(i < 3 ? "a" : "b").Append(">x</p>");
            }

            var document = Parse(html.ToString());
            var window = document.DefaultView;
            var builder = RenderTreeBuilder.GetInstance(window);
            window.Render();

            StyleRule(document, ".a").Style.SetProperty("margin-left", "2px");
            window.Render();
            Assert.AreEqual(3, builder.StylesComputed);
            AssertSameAsFresh(document, "changed rule");

            Sheet0(document).Insert(".none { color: blue }", 0);
            window.Render();
            Assert.AreEqual(0, builder.StylesComputed);
            AssertSameAsFresh(document, "inserted rule");
        }

        [Test]
        public void DeclarationsOfRulesNotInUseAnyMoreDoNotChangeKeptStyles([Values] Boolean isRemoved)
        {
            var document = Parse("<style>.c { font-style: italic }</style><style>.c { font-style: italic }</style><p class=c><b id=b>x</b></p>");
            var sheet = (ICssStyleSheet)document.StyleSheets[1];
            var property = ((ICssStyleRule)sheet.Rules[0]).Style.GetProperty("font-style");
            document.DefaultView.Render();

            if (isRemoved)
            {
                sheet.RemoveAt(0);
            }
            else
            {
                sheet.IsDisabled = true;
            }

            // the other sheet gives the same, i.e., the computed styles are kept
            AssertSameAsFresh(document, "not in use");
            property.IsImportant = true;
            AssertSameAsFresh(document, "changed priority");
            property.Value = "oblique";
            AssertSameAsFresh(document, "changed value");
        }

        [Test]
        public void StylesKeptOfAnEarlierRenderFollowWhatChangedMeanwhile()
        {
            // the children of a closed details element are not rendered
            var document = Parse("<details id=d open><summary>s</summary><p id=p><b id=b>x</b></p></details>");
            AssertSameAsFresh(document, "open");
            E(document, "d").RemoveAttribute("open");
            AssertSameAsFresh(document, "closed");
            E(document, "d").GetStyle().SetProperty("color", "red");
            AssertSameAsFresh(document, "changed while closed");
            E(document, "d").SetAttribute("open", "");
            AssertSameAsFresh(document, "open again");
        }

        [Test]
        public void ComputedStylesFollowTheSheetsAndTheDevice()
        {
            var device = new DefaultRenderDevice { ViewPortWidth = 1000, ViewPortHeight = 800 };
            var document = Parse("<style>p { color: red } @media (min-width: 900px) { p { margin-left: 1px } }</style><style>p { color: blue }</style><p id=p>x</p>", device);
            var sheet = (ICssStyleSheet)document.StyleSheets[1];

            void Check(String color, String margin, String step)
            {
                var style = document.DefaultView.GetComputedStyle(E(document, "p"));
                Assert.AreEqual(color, style.GetPropertyValue("color"), step);
                Assert.AreEqual(margin, style.GetPropertyValue("margin-left"), step);
            }

            Check("rgba(0, 0, 255, 1)", "1px", "initial");
            device.ViewPortWidth = 500;
            Check("rgba(0, 0, 255, 1)", "0px", "narrow");
            device.ViewPortWidth = 1000;
            Check("rgba(0, 0, 255, 1)", "1px", "wide");
            sheet.IsDisabled = true;
            Check("rgba(255, 0, 0, 1)", "1px", "disabled");
            sheet.IsDisabled = false;
            Check("rgba(0, 0, 255, 1)", "1px", "enabled");
            sheet.Media.MediaText = "print";
            Check("rgba(255, 0, 0, 1)", "1px", "other medium");
            Sheet0(document).Insert("#p { color: lime }", 0);
            Check("rgba(0, 255, 0, 1)", "1px", "inserted rule");
            StyleRule(document, "#p").Style.SetProperty("color", "blue");
            Check("rgba(0, 0, 255, 1)", "1px", "changed declaration");
            StyleRule(document, "#p").SelectorText = "#other";
            Check("rgba(255, 0, 0, 1)", "1px", "changed selector");
        }

        [Test]
        public void RulesNestedInAGroupOfAReplacedSheetAreFollowed()
        {
            var document = Parse("<p id=p>x</p>");
            var sheet = new CssStyleSheet(document.DefaultView);
            sheet.ReplaceSync("@media all { p { color: red } }");
            document.GetAdoptedStyleSheets().Add(sheet);
            AssertSameAsFresh(document, "initial");

            var rule = (ICssStyleRule)((ICssMediaRule)sheet.Rules[0]).Rules[0];
            Assert.AreSame(sheet, rule.Owner);
            rule.Style.SetProperty("color", "blue");
            Assert.AreEqual("rgba(0, 0, 255, 1)", Find(document.DefaultView.Render(), "p").ComputedStyle.GetPropertyValue("color"));
        }

        private static IDocument Parse(DefaultRenderDevice device = null) =>
            Parse("<style>" + Sheet + "</style>" + Body, device);

        private static IDocument Parse(String html, DefaultRenderDevice device = null)
        {
            var config = Configuration.Default.WithCss().WithRenderDevice(device ?? new DefaultRenderDevice { ViewPortWidth = 1000, ViewPortHeight = 800 });
            return BrowsingContext.New(config).GetService<IHtmlParser>().ParseDocument(html);
        }

        private static IElement E(IDocument document, String id) => document.GetElementById(id);

        private static ICssStyleSheet Sheet0(IDocument document) => (ICssStyleSheet)document.StyleSheets[0];

        private static ICssStyleRule StyleRule(IDocument document, String selector) =>
            Sheet0(document).Rules.OfType<ICssStyleRule>().First(m => m.SelectorText == selector);

        private static void AssertSameAsFresh(IDocument document, String step)
        {
            var window = document.DefaultView;
            var kept = Describe(window.Render());
            String fresh;

            AppContext.SetSwitch(RenderStyleCache.DisableSwitch, true);

            try
            {
                fresh = Describe(window.Render());
            }
            finally
            {
                AppContext.SetSwitch(RenderStyleCache.DisableSwitch, false);
            }

            Assert.AreEqual(fresh, kept, step);
        }

        private static ElementRenderNode Find(IRenderNode node, String id)
        {
            if (node is ElementRenderNode element && node.Ref is IElement { Id: var elementId } && elementId == id && node.Ref is not IPseudoElement)
            {
                return element;
            }

            return node.Children.Select(child => Find(child, id)).FirstOrDefault(found => found is not null);
        }

        private static String Describe(IRenderNode node)
        {
            var result = new StringBuilder();
            Describe(node, result, 0);
            return result.ToString();
        }

        private static void Describe(IRenderNode node, StringBuilder result, Int32 depth)
        {
            result.Append(' ', depth * 2);

            if (node is ElementRenderNode element)
            {
                result.Append(element.Ref is IPseudoElement pseudo ? "::" + pseudo.PseudoName : element.Ref.LocalName)
                    .Append('#').Append(element.Ref.Id).Append(" { ").Append(element.SpecifiedStyle.CssText)
                    .Append(" } { ").Append(element.ComputedStyle.CssText).AppendLine(" }");
            }
            else
            {
                result.Append('"').Append(node.Ref.TextContent).AppendLine("\"");
            }

            foreach (var child in node.Children)
            {
                Describe(child, result, depth + 1);
            }
        }
    }
}
