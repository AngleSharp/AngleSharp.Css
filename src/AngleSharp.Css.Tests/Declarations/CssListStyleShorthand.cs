#nullable disable
namespace AngleSharp.Css.Tests.Declarations
{
    using AngleSharp.Css;
    using AngleSharp.Css.Dom;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System;
    using static CssConstructionFunctions;

    [TestFixture]
    public class CssListStyleShorthandTests
    {
        [TestCase("url(a.png)", "disc", "outside", "url(\"a.png\")")]
        [TestCase("url(a.png) inside", "disc", "inside", "url(\"a.png\")")]
        [TestCase("inside", "disc", "inside", "none")]
        [TestCase("inside square", "square", "inside", "none")]
        [TestCase("square url(a.png) INSIDE", "square", "inside", "url(\"a.png\")")]
        [TestCase("foo outside", "foo", "outside", "none")]
        [TestCase("none", "none", "outside", "none")]
        [TestCase("none none", "none", "outside", "none")]
        [TestCase("url(a.png) none", "none", "outside", "url(\"a.png\")")]
        [TestCase("none url(a.png)", "none", "outside", "url(\"a.png\")")]
        [TestCase("symbols('*') url(a.png)", "symbols(cyclic \"*\")", "outside", "url(\"a.png\")")]
        public void LonghandsAreSet(String value, String type, String position, String image)
        {
            foreach (var css in new[] { "list-style: " + value, "--x: " + value + "; list-style: var(--x)" })
            {
                var document = ParseDocumentOnScreen("<!DOCTYPE html><style>p { " + css + " }</style><p>x</p>");
                var style = document.DefaultView.GetComputedStyle(document.QuerySelector("p"));
                Assert.AreEqual(type, style.GetPropertyValue("list-style-type"), css);
                Assert.AreEqual(position, style.GetPropertyValue("list-style-position"), css);
                Assert.AreEqual(image, style.GetPropertyValue("list-style-image"), css);
            }
        }

        [TestCase("none none none")]
        [TestCase("inside outside")]
        [TestCase("square foo")]
        public void InvalidShorthandIsIgnored(String value)
        {
            var style = ParseDeclarations("list-style: " + value);
            Assert.AreEqual("", style.GetPropertyValue("list-style"));
        }
    }
}
