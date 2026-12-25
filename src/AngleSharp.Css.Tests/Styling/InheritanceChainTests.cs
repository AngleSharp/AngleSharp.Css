#nullable disable
namespace AngleSharp.Css.Tests.Styling
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.RenderTree;
    using AngleSharp.Dom;
    using AngleSharp.Html.Parser;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public class InheritanceChainTests
    {
        private static IDocument Parse(string html)
        {
            var config = Configuration.Default.WithCss().WithRenderDevice(new DefaultRenderDevice { ViewPortWidth = 1000, ViewPortHeight = 800 });
            return BrowsingContext.New(config).GetService<IHtmlParser>().ParseDocument(html);
        }

        private static ElementRenderNode Find(IRenderNode node, string id)
        {
            if (node is ElementRenderNode element && node.Ref is IElement { Id: var elementId } && elementId == id)
            {
                return element;
            }

            return node.Children.Select(child => Find(child, id)).FirstOrDefault(found => found is not null);
        }

        [Test]
        public void InheritedDeclarationsReachDeeplyNestedElements()
        {
            var document = Parse("<style>:root { --a: 3px; color: red; }</style>" +
                "<div><div><div><div><span id=target style=\"margin-left: var(--a)\">x</span></div></div></div></div>");
            var target = Find(document.DefaultView.Render(), "target");
            var computed = target.ComputedStyle;

            Assert.AreEqual("rgba(255, 0, 0, 1)", computed.GetPropertyValue("color"));
            Assert.AreEqual("3px", computed.GetPropertyValue("--a"));
            Assert.AreEqual("3px", computed.GetPropertyValue("margin-left"));
            Assert.AreEqual("rgba(255, 0, 0, 1)", target.SpecifiedStyle.GetPropertyValue("color"));

            var names = new HashSet<string>(computed.Select(m => m.Name));
            Assert.IsTrue(names.Contains("color"));
            Assert.IsTrue(names.Contains("--a"));
            Assert.AreEqual(computed.Length, names.Count);
        }

        [Test]
        public void NonInheritedDeclarationsDoNotReachChildrenUnlessRequested()
        {
            var document = Parse("<div id=a style=\"width: 10px; border-top-style: solid\">" +
                "<p id=b style=\"border-top-style: inherit\"><span id=c style=\"border-top-style: inherit\">x</span></p></div>");
            var tree = document.DefaultView.Render();

            Assert.AreNotEqual("10px", Find(tree, "b").ComputedStyle.GetPropertyValue("width"));
            Assert.AreNotEqual("10px", Find(tree, "c").ComputedStyle.GetPropertyValue("width"));
            Assert.AreEqual("solid", Find(tree, "b").ComputedStyle.GetPropertyValue("border-top-style"));
            Assert.AreEqual("solid", Find(tree, "c").ComputedStyle.GetPropertyValue("border-top-style"));
        }

        [Test]
        public void ChildOverridesWinOverInheritedDeclarations()
        {
            var document = Parse("<div style=\"color: red; --a: 1px\"><p id=target style=\"color: blue; --a: 2px\">x</p></div>");
            var computed = Find(document.DefaultView.Render(), "target").ComputedStyle;

            Assert.AreEqual("rgba(0, 0, 255, 1)", computed.GetPropertyValue("color"));
            Assert.AreEqual("2px", computed.GetPropertyValue("--a"));
            Assert.AreEqual(1, computed.Count(m => m.Name == "color"));
        }

        [Test]
        public void MutatingAParentStyleDoesNotChangeItsChildren()
        {
            var document = Parse("<div id=parent style=\"color: red; --a: 1px\"><p id=child>x</p></div>");
            var tree = document.DefaultView.Render();
            var parent = Find(tree, "parent");
            var child = Find(tree, "child");

            parent.ComputedStyle.SetProperty("color", "blue");
            parent.ComputedStyle.SetProperty("--a", "5px");
            parent.SpecifiedStyle.SetProperty("color", "blue");

            Assert.AreEqual("rgba(0, 0, 255, 1)", parent.ComputedStyle.GetPropertyValue("color"));
            Assert.AreEqual("rgba(255, 0, 0, 1)", child.ComputedStyle.GetPropertyValue("color"));
            Assert.AreEqual("1px", child.ComputedStyle.GetPropertyValue("--a"));
            Assert.AreEqual("rgba(255, 0, 0, 1)", child.SpecifiedStyle.GetPropertyValue("color"));
        }

        [Test]
        public void BlockifiedElementsKeepTheirInheritedDeclarations()
        {
            var document = Parse("<style>:root { --a: 1px; color: red } .abs { position: absolute } .float { float: left; display: inline-flex }</style>" +
                "<div><span id=abs class=abs>x</span><span id=float class=float>y</span><span id=inline>z</span></div>");
            var tree = document.DefaultView.Render();
            var abs = Find(tree, "abs").ComputedStyle;
            var floating = Find(tree, "float").ComputedStyle;

            Assert.AreEqual("block", abs.GetPropertyValue("display"));
            Assert.AreEqual("flex", floating.GetPropertyValue("display"));
            Assert.AreEqual("", Find(tree, "inline").ComputedStyle.GetPropertyValue("display"));
            Assert.AreEqual("1px", abs.GetPropertyValue("--a"));
            Assert.AreEqual("rgba(255, 0, 0, 1)", abs.GetPropertyValue("color"));
            Assert.AreEqual(1, abs.Count(m => m.Name == "display"));
            Assert.AreEqual(1, floating.Count(m => m.Name == "display"));
        }

        private readonly struct BorderExpectation
        {
            public BorderExpectation(string id, string width, string color)
            {
                Id = id;
                Width = width;
                Color = color;
            }

            public string Id { get; }

            public string Width { get; }

            public string Color { get; }
        }

        [Test]
        public void ShorthandsWithVariablesAreSubstitutedPerElement()
        {
            var document = Parse("<style>.b { border: var(--w) solid var(--c) }</style>" +
                "<div style=\"--w: 1px; --c: red\"><p id=first class=b>x</p></div>" +
                "<div style=\"--w: 2px; --c: blue\"><p id=second class=b>y</p></div>" +
                "<div style=\"--w: 1px; --c: red\"><p id=third class=b>z</p></div>");
            var tree = document.DefaultView.Render();

            foreach (var expectation in new[] { new BorderExpectation("first", "1px", "rgba(255, 0, 0, 1)"), new BorderExpectation("second", "2px", "rgba(0, 0, 255, 1)"), new BorderExpectation("third", "1px", "rgba(255, 0, 0, 1)") })
            {
                var id = expectation.Id;
                var width = expectation.Width;
                var color = expectation.Color;
                var computed = Find(tree, id).ComputedStyle;

                foreach (var side in new[] { "top", "right", "bottom", "left" })
                {
                    Assert.AreEqual(width, computed.GetPropertyValue($"border-{side}-width"), id);
                    Assert.AreEqual("solid", computed.GetPropertyValue($"border-{side}-style"), id);
                    Assert.AreEqual(color, computed.GetPropertyValue($"border-{side}-color"), id);
                }
            }
        }

        [Test]
        public void MutatingAChildStyleDoesNotChangeItsParent()
        {
            var document = Parse("<div id=parent style=\"color: red\"><p id=child>x</p></div>");
            var tree = document.DefaultView.Render();
            var parent = Find(tree, "parent");
            var child = Find(tree, "child");

            child.ComputedStyle.SetProperty("color", "blue");
            child.ComputedStyle.RemoveProperty("--missing");

            Assert.AreEqual("rgba(0, 0, 255, 1)", child.ComputedStyle.GetPropertyValue("color"));
            Assert.AreEqual("rgba(255, 0, 0, 1)", parent.ComputedStyle.GetPropertyValue("color"));
        }

        // Lookups through the parents are remembered on the way, so the levels are read deepest
        // first and then again: a value remembered below a declaration must not leak above it.
        [Test]
        public void DeepChainInheritsFromTheNearestDeclaringAncestor()
        {
            var levels = BuildChain(300, level => level switch
            {
                100 => "color: red",
                200 => "color: blue",
                _ => null,
            });

            for (var pass = 0; pass < 2; pass++)
            {
                for (var level = levels.Count - 1; level >= 0; level--)
                {
                    // above the first declaration nothing is inherited (a computed style leaves it empty)
                    var expected = level >= 200 ? "rgba(0, 0, 255, 1)" : level >= 100 ? "rgba(255, 0, 0, 1)" : String.Empty;
                    Assert.AreEqual(expected, levels[level].ComputedStyle.GetPropertyValue("color"), $"level {level}, pass {pass}");
                }
            }
        }

        [Test]
        public void DeepChainWithoutADeclarationKeepsTheInitialValue()
        {
            var levels = BuildChain(300, level => level == 150 ? "visibility: hidden" : null);

            for (var pass = 0; pass < 2; pass++)
            {
                for (var level = levels.Count - 1; level >= 0; level--)
                {
                    Assert.AreEqual(level < 150, levels[level].IsVisible(), $"level {level}, pass {pass}");
                }
            }

            Assert.AreEqual(String.Empty, levels[0].ComputedStyle.GetPropertyValue("--undeclared"));
        }

        // The specified style is built when it is first read, from the one the parent had
        // when it was built: the order of reading and later modifications must not matter.
        [Test]
        public void SpecifiedStylesAreTheSameInAnyReadingOrder()
        {
            var html = "<style>div { color: red } p { --a: 1px }</style><div id=parent style=\"margin-left: 2px\"><p id=child>x</p></div>";
            var tree = Parse(html).DefaultView.Render();
            var childFirst = Find(tree, "child").SpecifiedStyle;
            var parentAfter = Find(tree, "parent").SpecifiedStyle;
            var other = Parse(html).DefaultView.Render();
            var parentFirst = Find(other, "parent").SpecifiedStyle;
            parentFirst.SetProperty("color", "blue");
            var childAfter = Find(other, "child").SpecifiedStyle;

            Assert.AreEqual("rgba(255, 0, 0, 1)", childFirst.GetPropertyValue("color"));
            Assert.AreEqual("1px", childFirst.GetPropertyValue("--a"));
            Assert.AreEqual(childFirst.CssText, childAfter.CssText);
            Assert.AreEqual("2px", parentAfter.GetPropertyValue("margin-left"));
            Assert.AreEqual("rgba(0, 0, 255, 1)", parentFirst.GetPropertyValue("color"));
        }

        [Test]
        public void ElementRenderedAgainInheritsTheCurrentSpecifiedStyleOfItsParent()
        {
            var document = Parse("<div id=parent style=\"color: red\"><p id=child>x</p></div>");
            var window = document.DefaultView;
            var parent = Find(window.Render(), "parent");
            parent.SpecifiedStyle.SetProperty("color", "blue");

            var child = window.Render(document.GetElementById("child"), parent);
            parent.SpecifiedStyle.SetProperty("color", "green");

            Assert.AreEqual("rgba(0, 0, 255, 1)", child.SpecifiedStyle.GetPropertyValue("color"));
        }

        [Test]
        public void ConcurrentFirstReadsOfTheSpecifiedStyleGetTheSameOne()
        {
            var levels = BuildChain(50, level => level == 10 ? "color: red" : null);
            var target = levels[levels.Count - 1];
            var results = new ICssStyleDeclaration[4];

            using (var barrier = new System.Threading.Barrier(results.Length))
            {
                var threads = Enumerable.Range(0, results.Length).Select(i => new System.Threading.Thread(() =>
                {
                    barrier.SignalAndWait();
                    results[i] = target.SpecifiedStyle;
                })).ToList();
                threads.ForEach(m => m.Start());
                threads.ForEach(m => m.Join());
            }

            Assert.IsTrue(results.All(m => ReferenceEquals(m, results[0])));
            Assert.AreEqual("rgba(255, 0, 0, 1)", results[0].GetPropertyValue("color"));
        }

        [Test]
        public void SpecifiedStyleBuiltByAnotherThreadMeanwhileIsFound()
        {
            // the more nodes, the more likely one is built between the two checks of another thread
            var html = String.Concat(Enumerable.Range(0, 5000).Select(i => "<p>x</p>"));
            var body = (ElementRenderNode)Find(Parse($"<div id=parent>{html}</div>").DefaultView.Render(), "parent");
            var nodes = body.Children.OfType<ElementRenderNode>().ToArray();
            var results = new ICssStyleDeclaration[4][];

            using (var barrier = new System.Threading.Barrier(results.Length))
            {
                // the tasks rethrow here, an exception in a thread would end the test run
                var tasks = Enumerable.Range(0, results.Length).Select(i => System.Threading.Tasks.Task.Factory.StartNew(() =>
                {
                    barrier.SignalAndWait();
                    results[i] = nodes.Select(m => m.SpecifiedStyle).ToArray();
                }, System.Threading.Tasks.TaskCreationOptions.LongRunning)).ToArray();
                System.Threading.Tasks.Task.WaitAll(tasks);
            }

            Assert.AreEqual(5000, nodes.Length);
            Assert.IsTrue(results.All(m => m.SequenceEqual(results[0])));
        }

        [Test]
        public void CascadedStyleOfARenderedPseudoElementIsItsSpecifiedStyle()
        {
            var tree = Parse("<style>#target::before { content: 'x'; color: red }</style><div id=target>y</div>").DefaultView.Render();
            var before = Find(tree, "target").Children.OfType<ElementRenderNode>().Single();

            Assert.AreSame(before.SpecifiedStyle, ((IPseudoElement)before.Ref).GetCascadedStyle());
        }

        // a chain of divs built with the DOM API, with the given inline style per level
        private static List<ElementRenderNode> BuildChain(int depth, Func<int, string> style)
        {
            var document = Parse("<style>div { margin-left: 1px }</style>");
            IElement current = document.Body;

            for (var level = 0; level < depth; level++)
            {
                var child = document.CreateElement("div");
                child.Id = "level" + level;

                if (style(level) is string css)
                {
                    child.SetAttribute("style", css);
                }

                current.AppendChild(child);
                current = child;
            }

            current.TextContent = "x";
            var levels = new List<ElementRenderNode>();
            var node = Find(document.DefaultView.Render(), "level0");

            while (node is not null)
            {
                levels.Add(node);
                node = node.Children.OfType<ElementRenderNode>().FirstOrDefault();
            }

            return levels;
        }
    }
}
