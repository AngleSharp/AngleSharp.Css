#nullable disable
namespace AngleSharp.Css.Tests.Styling
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.RenderTree;
    using AngleSharp.Css.Values;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static CssConstructionFunctions;

    /// <summary>
    /// The container units refer to the size of a query container (CSS Conditional 5). The
    /// viewport is 1280px x 800px.
    /// </summary>
    [TestFixture]
    public class ContainerUnitTests
    {
        private const String Size = "#c { container-type: size; width: 500px; height: 200px } ";
        private const String Inline = "#c { container-type: inline-size; width: 500px; height: 200px } ";

        private static IDocument Create(String css, String body = "<div id=c><p id=t>x</p></div>") =>
            ParseDocumentOnScreen("<!DOCTYPE html><style>body { margin: 0 } " + css + "</style><body>" + body);

        private static IEnumerable<ElementRenderNode> Flatten(IRenderNode node) =>
            new[] { node }.OfType<ElementRenderNode>().Concat(node.Children.SelectMany(Flatten));

        /// <summary>
        /// Gets the value of the target, which is the same for getComputedStyle and the render tree.
        /// </summary>
        private static String Get(IDocument document, String name = "text-indent", String id = "t")
        {
            var element = document.GetElementById(id);
            var value = document.DefaultView.GetComputedStyle(element).GetPropertyValue(name);
            var node = Flatten(document.DefaultView.Render()).Single(m => m.Ref == element);
            Assert.AreEqual(value, node.ComputedStyle.GetPropertyValue(name), "render tree");
            return value;
        }

        [TestCase("10cqw", "50px")]
        [TestCase("10cqh", "20px")]
        [TestCase("10cqi", "50px")]
        [TestCase("10cqb", "20px")]
        [TestCase("10cqmin", "20px")]
        [TestCase("10cqmax", "50px")]
        [TestCase("-10cqw", "-50px")]
        [TestCase("0cqw", "0px")]
        [TestCase("calc(10cqw + 1px)", "51px")]
        [TestCase("min(10cqw, 10cqh)", "20px")]
        [TestCase("var(--x)", "25px")]
        public void UnitRefersToTheContainer(String value, String expected)
        {
            Assert.AreEqual(expected, Get(Create(Size + "p { --x: 5cqw; text-indent: " + value + " }")));
        }

        [TestCase("10cqw", "50px")]
        [TestCase("10cqi", "50px")]
        // there is no container for the block axis, which takes the viewport
        [TestCase("10cqh", "80px")]
        [TestCase("10cqb", "80px")]
        [TestCase("10cqmin", "50px")]
        [TestCase("10cqmax", "80px")]
        public void AxisWithoutAContainerRefersToTheViewport(String value, String expected)
        {
            Assert.AreEqual(expected, Get(Create(Inline + "p { text-indent: " + value + " }")));
        }

        [TestCase("10cqw", "128px")]
        [TestCase("10cqh", "80px")]
        [TestCase("10cqi", "128px")]
        [TestCase("10cqb", "80px")]
        [TestCase("10cqmin", "80px")]
        [TestCase("10cqmax", "128px")]
        public void UnitWithoutAContainerRefersToTheViewport(String value, String expected)
        {
            Assert.AreEqual(expected, Get(Create("p { text-indent: " + value + " }")));
        }

        [TestCase("10cqi", "20px")]
        [TestCase("10cqb", "50px")]
        [TestCase("10cqw", "50px")]
        public void LogicalUnitFollowsTheWritingModeOfTheContainer(String value, String expected)
        {
            Assert.AreEqual(expected, Get(Create(Size + "#c { writing-mode: vertical-rl } p { text-indent: " + value + " }")));
        }

        [Test]
        public void EachAxisHasItsOwnContainer()
        {
            var document = Create("main { container-type: size; width: 900px; height: 300px } #c { container-type: inline-size; width: 400px } p { text-indent: 10cqw; margin-left: 10cqh }",
                "<main><div id=c><p id=t>x</p></div></main>");
            Assert.AreEqual("40px", Get(document));
            Assert.AreEqual("30px", Get(document, "margin-left"));
        }

        [Test]
        public void ContainerDoesNotReferToItself()
        {
            var document = Create("main { container-type: inline-size; width: 900px } #c { container-type: inline-size; width: 50cqw } p { text-indent: 10cqw }",
                "<main><div id=c><p id=t>x</p></div></main>");
            Assert.AreEqual("450px", Get(document, "width", "c"));
            Assert.AreEqual("45px", Get(document));
        }

        [Test]
        public void ComputedLengthIsInherited()
        {
            // text-indent of the div refers to main, which is what the paragraph inherits
            var document = Create("main { container-type: inline-size; width: 900px } #c { container-type: inline-size; width: 100px; text-indent: 10cqw }",
                "<main><div id=c><p id=t>x</p></div></main>");
            Assert.AreEqual("90px", Get(document));
        }

        [Test]
        public void FontSizeAndEmFollow()
        {
            var document = Create(Size + "p { font-size: 4cqw; text-indent: 2em }");
            Assert.AreEqual("20px", Get(document, "font-size"));
            Assert.AreEqual("40px", Get(document));
        }

        [Test]
        public void RuleAppliesToDifferentContainers()
        {
            var document = Create(".c { container-type: inline-size } #a { width: 100px } #b { width: 200px } p { text-indent: 10cqw }",
                "<div class=c id=a><p id=t>x</p></div><div class=c id=b><p id=u>x</p></div>");
            Assert.AreEqual("10px", Get(document));
            Assert.AreEqual("20px", Get(document, id: "u"));
        }

        [Test]
        public void PseudoElementRefersToItsElement()
        {
            var document = Create("#t { container-type: inline-size; width: 300px } #t::before { content: 'x'; text-indent: 10cqw }");
            var element = document.GetElementById("t");
            Assert.AreEqual("30px", document.DefaultView.GetComputedStyle(element, "::before").GetPropertyValue("text-indent"));
            Assert.AreEqual("30px", Flatten(document.DefaultView.Render()).Single(m => m.Ref is IPseudoElement).ComputedStyle.GetPropertyValue("text-indent"));
        }

        [Test]
        public void ShadowTreeRefersToTheContainerOutside()
        {
            var document = Create(Size, "<div id=c><p id=h>x</p></div>");
            var root = document.GetElementById("h").AttachShadow();
            root.InnerHtml = "<style>b { text-indent: 10cqw }</style><i><b>x</b></i>";
            var target = root.QuerySelector("b");
            Assert.AreEqual("50px", document.DefaultView.GetComputedStyle(target).GetPropertyValue("text-indent"));
            Assert.AreEqual("50px", Flatten(document.DefaultView.Render()).Single(m => m.Ref == target).ComputedStyle.GetPropertyValue("text-indent"));
        }

        [Test]
        public void RegisteredPropertyIsComputedWhereItIsDeclared()
        {
            var document = Create("@property --r { syntax: '<length>'; inherits: true; initial-value: 0px } " +
                "main { container-type: inline-size; width: 900px } #c { container-type: inline-size; width: 100px; --r: 10cqw; --u: 10cqw } p { text-indent: var(--r); margin-left: var(--u); font-size: var(--r) }",
                "<main><div id=c><p id=t>x</p></div></main>");
            Assert.AreEqual("90px", Get(document));
            Assert.AreEqual("90px", Get(document, "font-size"));
            Assert.AreEqual("10px", Get(document, "margin-left"));
        }

        [Test]
        public void RegisteredPropertyCannotStartWithAContainerUnit()
        {
            var rule = (ICssPropertyRule)ParseStyleSheet("@property --r { syntax: '<length>'; inherits: true; initial-value: 1cqw }").Rules[0];
            Assert.IsFalse(rule.IsValid);
        }

        [Test]
        public void ContainerQueryCanUseTheUnits()
        {
            // evaluated for the container, i.e., refers to main
            var document = Create("main { container-type: inline-size; width: 900px } #c { container-type: inline-size; width: 500px } @container (width > 50cqw) { p { text-indent: 1px } } @container (width > 60cqw) { p { text-indent: 2px } }",
                "<main><div id=c><p id=t>x</p></div></main>");
            Assert.AreEqual("1px", Get(document));
        }

        [Test]
        public void MediaQueryRefersToTheViewport()
        {
            Assert.AreEqual("1px", Get(Create(Size + "@media (min-width: 100cqw) { p { text-indent: 1px } }")));
        }

        [Test]
        public void HostGivesTheSize()
        {
            var document = Create("main { display: flex } #c { container-type: inline-size } p { text-indent: 10cqw }", "<main><div id=c><p id=t>x</p></div></main>");
            var sizes = new Sizes();
            // not known, i.e., the viewport
            Assert.AreEqual("128px", Get(document));

            document.Context.SetContainerSizeProvider(sizes);
            sizes.Width = 400;
            Assert.AreEqual("40px", Get(document));

            // nothing but the layout changed
            sizes.Width = 300;
            Assert.AreEqual("30px", Get(document));
        }

        private sealed class Sizes : ICssContainerSizeProvider
        {
            public Double Width { get; set; }

            public Boolean TryGetContentSize(IElement element, out Double width, out Double height)
            {
                width = Width;
                height = 0;
                return element.Id == "c";
            }
        }

        [TestCase("cqw")]
        [TestCase("cqh")]
        [TestCase("cqi")]
        [TestCase("cqb")]
        [TestCase("cqmin")]
        [TestCase("cqmax")]
        public void UnitIsParsedAndSerialized(String unit)
        {
            Assert.IsTrue(CssLengthValue.TryParse("12.5" + unit, out var length));
            Assert.AreEqual("12.5" + unit, length.CssText);
            Assert.IsTrue(length.IsRelative);
            Assert.AreEqual("12.5" + unit, ParseDeclarations("width: 12.5" + unit).GetWidth());
        }
    }
}
