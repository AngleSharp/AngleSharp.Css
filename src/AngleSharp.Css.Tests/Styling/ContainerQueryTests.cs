#nullable disable
namespace AngleSharp.Css.Tests.Styling
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.RenderTree;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static CssConstructionFunctions;

    /// <summary>
    /// Rules in @container apply depending on the ancestors of an element (CSS Conditional 5).
    /// The viewport is 1280px x 800px.
    /// </summary>
    [TestFixture]
    public class ContainerQueryTests
    {
        private const String Red = "rgba(255, 0, 0, 1)";

        private static IDocument Create(String css, String body = "<div id=c><p id=t>x</p></div>") =>
            ParseDocumentOnScreen("<!DOCTYPE html><style>body { margin: 0 } " + css + "</style><body>" + body);

        private static RenderedNode[] Flatten(IRenderNode node) => new[] { new RenderedNode(node) }.Concat(node.Children.SelectMany(Flatten)).ToArray();

        private sealed class RenderedNode
        {
            public RenderedNode(IRenderNode node) => Node = node;

            public IRenderNode Node { get; }
        }

        /// <summary>
        /// Gets if the target is red, for getComputedStyle, the render tree, and the explicit style.
        /// </summary>
        private static Boolean IsRed(IDocument document, String id = "t")
        {
            var element = document.GetElementById(id);
            var window = document.DefaultView;
            var isRed = window.GetComputedStyle(element).GetColor() == Red;
            var node = Flatten(window.Render()).Select(m => m.Node).OfType<ElementRenderNode>().Single(m => m.Ref == element);
            Assert.AreEqual(isRed, node.ComputedStyle.GetColor() == Red, "render tree");
            var styles = window.GetStyleCollection(document.Context.GetService<IRenderDevice>());
            Assert.AreEqual(isRed, styles.ComputeExplicitStyle(element).GetColor() == Red, "explicit style");
            Assert.AreEqual(isRed, styles.GetDeclarations(element).GetColor() == Red, "declarations");
            return isRed;
        }

        [TestCase("(width > 400px)", true)]
        [TestCase("(width > 500px)", false)]
        [TestCase("(width >= 500px)", true)]
        [TestCase("(width = 500px)", true)]
        [TestCase("(400px < width <= 500px)", true)]
        [TestCase("(400px < width < 500px)", false)]
        [TestCase("(min-width: 500px)", true)]
        [TestCase("(max-width: 499px)", false)]
        [TestCase("(width: 500px)", true)]
        [TestCase("(width)", true)]
        [TestCase("(inline-size > 400px)", true)]
        [TestCase("(WIDTH > 400px)", true)]
        // em is the font size of the container, rem the one of the root
        [TestCase("(width: 25em)", true)]
        [TestCase("(width: 31.25rem)", true)]
        [TestCase("(width: calc(20em + 100px))", true)]
        [TestCase("(width < 50vw)", true)]
        [TestCase("(width < 0)", false)]
        [TestCase("not (width > 500px)", true)]
        [TestCase("not (width > 400px)", false)]
        [TestCase("(width > 400px) and (width < 600px)", true)]
        [TestCase("(width > 400px) and (width > 600px)", false)]
        [TestCase("(width > 600px) or (width > 400px)", true)]
        [TestCase("((width > 600px) or (width > 400px)) and (not (width > 500px))", true)]
        // only the inline size is contained, so nothing answers these
        [TestCase("(height >= 0px)", false)]
        [TestCase("(block-size >= 0px)", false)]
        [TestCase("(orientation: landscape)", false)]
        [TestCase("not (height > 1px)", false)]
        // unknown is neither true nor false
        [TestCase("(foo: bar)", false)]
        [TestCase("not (foo: bar)", false)]
        [TestCase("(width > 400px) or (foo: bar)", true)]
        [TestCase("(width > 400px) and (foo: bar)", false)]
        [TestCase("not scroll-state(stuck: top)", false)]
        [TestCase("(width > 400px) or scroll-state(stuck: top)", true)]
        // mixing and / or without parentheses is invalid
        [TestCase("(width > 1px) and (width > 2px) or (width > 3px)", false)]
        [TestCase("width > 1px", false)]
        [TestCase("(width > 1px", false)]
        public void SizeQueryIsEvaluated(String query, Boolean expected)
        {
            var document = Create("#c { container-type: inline-size; width: 500px; font-size: 20px } @container " + query + " { p { color: red } }");
            Assert.AreEqual(expected, IsRed(document));
            // the same nested in the style rule
            document = Create("#c { container-type: inline-size; width: 500px; font-size: 20px } p { @container " + query + " { color: red } }");
            Assert.AreEqual(expected, IsRed(document));
        }

        [TestCase("(width > height)", false)]
        [TestCase("(height = 200px)", true)]
        [TestCase("(block-size = 200px)", true)]
        [TestCase("(aspect-ratio = 5/2)", true)]
        [TestCase("(min-aspect-ratio: 2/1)", true)]
        [TestCase("(aspect-ratio > 3)", false)]
        [TestCase("(orientation: landscape)", true)]
        [TestCase("(orientation: portrait)", false)]
        [TestCase("(width > 400px) and (height > 100px)", true)]
        public void SizeContainerAnswersBothAxes(String query, Boolean expected)
        {
            var document = Create("#c { container: x / size; width: 500px; height: 200px } @container " + query + " { p { color: red } }");
            Assert.AreEqual(expected, IsRed(document));
        }

        [TestCase("", true)]
        [TestCase("width: 50%", true)]
        [TestCase("width: 640px; padding: 0 10px; border: 5px solid", true)]
        [TestCase("width: 640px; padding: 0 10px; box-sizing: border-box", false)]
        [TestCase("margin: 0 330px", false)]
        [TestCase("max-width: 600px", false)]
        [TestCase("max-width: 600px; min-width: 700px", true)]
        [TestCase("width: 100px", false)]
        // unknown without a layout
        [TestCase("float: left", false)]
        [TestCase("position: absolute", false)]
        [TestCase("width: max-content", false)]
        [TestCase("display: inline", false)]
        [TestCase("display: none; width: 700px", false)]
        public void WidthFollowsFromTheStyles(String style, Boolean expected)
        {
            var document = Create("#c { container-type: inline-size; " + style + " } @container (width >= 640px) { p { color: red } }", "<main><div id=c><p id=t>x</p></div></main>");
            Assert.AreEqual(expected, IsRed(document));
        }

        [Test]
        public void WidthOfAFlexItemIsNotKnown()
        {
            var document = Create("main { display: flex } #c { container-type: inline-size } @container (width >= 0px) { p { color: red } }", "<main><div id=c><p id=t>x</p></div></main>");
            Assert.IsFalse(IsRed(document));
        }

        [Test]
        public void NearestContainerThatFitsIsTaken()
        {
            const String Body = "<main><section><div id=c><p id=t>x</p></div></section></main>";
            const String Containers = "main { container: outer / size; width: 900px; height: 300px } section { container: inner side / inline-size; width: 400px } ";

            Assert.IsFalse(IsRed(Create(Containers + "@container (width > 500px) { p { color: red } }", Body)));
            Assert.IsTrue(IsRed(Create(Containers + "@container outer (width > 500px) { p { color: red } }", Body)));
            Assert.IsTrue(IsRed(Create(Containers + "@container side (width < 500px) { p { color: red } }", Body)));
            Assert.IsTrue(IsRed(Create(Containers + "@container (height > 200px) { p { color: red } }", Body)));
            Assert.IsFalse(IsRed(Create(Containers + "@container inner (height > 200px) { p { color: red } }", Body)));
            Assert.IsFalse(IsRed(Create(Containers + "@container Outer (width > 500px) { p { color: red } }", Body)));
            Assert.IsTrue(IsRed(Create(Containers + "@container outer { p { color: red } }", Body)));
            Assert.IsFalse(IsRed(Create(Containers + "@container other { p { color: red } }", Body)));
            // all have to match
            Assert.IsTrue(IsRed(Create(Containers + "@container outer (width > 500px) { @container inner (width < 500px) { p { color: red } } }", Body)));
            Assert.IsFalse(IsRed(Create(Containers + "@container outer (width > 500px) { @container inner (width > 500px) { p { color: red } } }", Body)));
        }

        [Test]
        public void ContainerNamesWithoutATypeAreAllNames()
        {
            var document = Create("#c { container: a b } @container b style(--x: 1) { p { color: red } } #c { --x: 1 }");
            Assert.IsTrue(IsRed(document));
        }

        [Test]
        public void ElementIsNotItsOwnContainer()
        {
            var document = Create("#t { container-type: inline-size; width: 100px } #c { container-type: inline-size; width: 700px } @container (width < 200px) { #t { color: red } }");
            Assert.IsFalse(IsRed(document));
        }

        [Test]
        public void PseudoElementHasItsElementAsContainer()
        {
            var document = Create("#t { container-type: inline-size; width: 100px } @container (width: 100px) { #t::before { content: 'x'; color: red } }");
            var element = document.GetElementById("t");
            Assert.AreEqual(Red, document.DefaultView.GetComputedStyle(element, "::before").GetColor());
            var before = Flatten(document.DefaultView.Render()).Select(m => m.Node).OfType<ElementRenderNode>().Single(m => m.Ref is IPseudoElement);
            Assert.AreEqual(Red, before.ComputedStyle.GetColor());
        }

        [TestCase("style(--theme: dark)", true)]
        [TestCase("style(--theme: light)", false)]
        [TestCase("style(--theme:dark)", true)]
        [TestCase("style( --theme :  dark )", true)]
        [TestCase("style(--theme)", true)]
        [TestCase("style(--none)", false)]
        [TestCase("not style(--none)", true)]
        [TestCase("not style(--theme: dark)", false)]
        [TestCase("style((--theme: dark) and (--list: a b))", true)]
        [TestCase("style((--theme: light) or (--list: a   b))", true)]
        [TestCase("style(not (--theme: light))", true)]
        [TestCase("style(--theme: dark) and style(--list: a b)", true)]
        [TestCase("style(--copy: dark)", true)]
        [TestCase("style(--theme: var(--copy))", true)]
        [TestCase("style(--theme: var(--none))", false)]
        [TestCase("style(--none: initial)", true)]
        [TestCase("style(--theme: initial)", false)]
        [TestCase("style(--text: \"a)b\")", true)]
        [TestCase("style(--size: 2em)", true)]
        [TestCase("style(--size: 40px)", true)]
        [TestCase("style(--size: 2rem)", false)]
        // as in the browsers only custom properties can be asked for
        [TestCase("style(font-size: 20px)", false)]
        [TestCase("not style(font-size: 20px)", false)]
        public void StyleQueryIsEvaluated(String query, Boolean expected)
        {
            var css = "@property --size { syntax: '<length>'; inherits: true; initial-value: 0px } " +
                "#c { font-size: 20px; --theme: dark; --list: a b; --copy: var(--theme); --text: \"a)b\"; --size: 40px } ";
            var document = Create(css + "@container " + query + " { p { color: red } }");
            Assert.AreEqual(expected, IsRed(document));
        }

        [Test]
        public void StyleQueryAsksTheParentAndNotTheElement()
        {
            Assert.IsFalse(IsRed(Create("p { --x: 1 } @container style(--x: 1) { p { color: red } }")));
            Assert.IsTrue(IsRed(Create("div { --x: 1 } p { --x: 2 } @container style(--x: 1) { p { color: red } }")));
        }

        [Test]
        public void ContainerCanDependOnAnotherContainer()
        {
            var document = Create("main { container-type: inline-size; width: 900px } @container (width > 800px) { #c { --x: 1 } } @container style(--x: 1) { p { color: red } }",
                "<main><div id=c><p id=t>x</p></div></main>");
            Assert.IsTrue(IsRed(document));
        }

        [Test]
        public void ConditionDoesNotChangeTheSpecificityOrTheLayer()
        {
            const String Container = "#c { container-type: inline-size; width: 500px } ";
            Assert.IsFalse(IsRed(Create(Container + "@container (width > 1px) { p { color: red } } p { color: blue }")));
            Assert.IsTrue(IsRed(Create(Container + "@container (width > 1px) { #t { color: red } } p { color: blue }")));
            // the order of the layers does not depend on the condition
            Assert.IsTrue(IsRed(Create(Container + "@container (width > 9999px) { @layer a, b; } @layer b { p { color: red } } @layer a { p { color: blue } }")));
        }

        [Test]
        public void HostGivesTheSizeOfAContainer()
        {
            var document = Create("main { display: flex } #c { container-type: inline-size } @container (width > 300px) { p { color: red } }", "<main><div id=c><p id=t>x</p></div></main>");
            var sizes = new Sizes();
            document.Context.SetContainerSizeProvider(sizes);
            Assert.IsFalse(IsRed(document));

            sizes.Width["c"] = 400;
            Assert.IsTrue(IsRed(document));

            sizes.Width["c"] = 200;
            Assert.IsFalse(IsRed(document));

            sizes.Width.Remove("c");
            document.Context.SetContainerSizeProvider(null);
            Assert.IsFalse(IsRed(document));
        }

        private sealed class Sizes : ICssContainerSizeProvider
        {
            public Dictionary<String, Double> Width { get; } = new Dictionary<String, Double>();

            public Boolean TryGetContentSize(IElement element, out Double width, out Double height)
            {
                height = 0;
                return Width.TryGetValue(element.Id ?? "", out width);
            }
        }

        [Test]
        public void ManyElementsAreStyledAsOneByOne()
        {
            var body = String.Concat(Enumerable.Range(0, 300).Select(i => "<div class=c style='width: " + i + "px'><p>x</p></div>"));
            var document = Create(".c { container-type: inline-size } @container (width >= 150px) { p { color: red } }", body);
            var nodes = Flatten(document.DefaultView.Render()).Select(m => m.Node).OfType<ElementRenderNode>().Where(m => m.Ref.LocalName == "p").ToList();

            Assert.AreEqual(300, nodes.Count);
            Assert.AreEqual(150, nodes.Count(m => m.ComputedStyle.GetColor() == Red));
            Assert.IsTrue(nodes.Skip(150).All(m => m.ComputedStyle.GetColor() == Red));
        }

        [Test]
        public void ConditionCanBeChanged()
        {
            var document = Create("#c { container-type: inline-size; width: 500px } @container (width > 600px) { p { color: red } }");
            Assert.IsFalse(IsRed(document));
            var sheet = (ICssStyleSheet)document.StyleSheets[0];
            var rule = sheet.Rules.OfType<ICssContainerRule>().Single();
            rule.ConditionText = "(width > 400px)";
            Assert.IsTrue(IsRed(document));
        }

        [TestCase("style(--x)", "", "style(--x)")]
        [TestCase("not (width > 1px)", "", "not (width > 1px)")]
        [TestCase("foo", "foo", "")]
        [TestCase("foo not (width > 1px)", "foo", "not (width > 1px)")]
        [TestCase("foo style(--x)", "foo", "style(--x)")]
        public void NameAndQueryAreTold(String condition, String name, String query)
        {
            var rule = (ICssContainerRule)ParseStyleSheet("@container " + condition + " { p { color: red } }").Rules[0];
            Assert.AreEqual(name, rule.ContainerName);
            Assert.AreEqual(query, rule.ContainerQuery);
            Assert.AreEqual(condition, rule.ConditionText);
        }

        [Test]
        public void ShadowTreeFindsTheContainersOutside()
        {
            var document = Create("#c { container: x / inline-size; width: 500px; --y: 1 }", "<div id=c><p id=h>x</p></div>");
            var host = document.GetElementById("h");
            var root = host.AttachShadow();
            root.InnerHtml = "<style>@container x (width > 400px) { b { color: red } } @container style(--y: 1) { :host { width: 7px } }</style><i><b>x</b></i>";
            var target = root.QuerySelector("b");

            Assert.AreEqual(Red, document.DefaultView.GetComputedStyle(target).GetColor());
            Assert.AreEqual("7px", document.DefaultView.GetComputedStyle(host).GetWidth());
            var nodes = Flatten(document.DefaultView.Render()).Select(m => m.Node).OfType<ElementRenderNode>().ToList();
            Assert.AreEqual(Red, nodes.Single(m => m.Ref == target).ComputedStyle.GetColor());
            Assert.AreEqual("7px", nodes.Single(m => m.Ref == host).ComputedStyle.GetWidth());
        }
    }
}
