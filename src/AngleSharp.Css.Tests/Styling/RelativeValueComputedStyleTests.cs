#nullable disable
namespace AngleSharp.Css.Tests.Styling
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Dom;
    using AngleSharp.Html.Parser;
    using NUnit.Framework;

    /// <summary>
    /// Relative values are resolved against the wrong reference while computing styles. Found in
    /// a downstream renderer (AngleSharp.Renderer), which paints `font-size: 2em` inside a 20px
    /// parent at 32px.
    /// - `em` always resolves against the device's default font size (16px) instead of the
    ///   element's own font size (the parent's for `font-size` itself), and `rem` ignores the
    ///   root element's font size.
    /// - Percentages are resolved against the viewport width: lengths whose percentages refer to
    ///   the containing block (or another box) must either stay percentages or resolve against
    ///   that box, and `font-size`/`line-height`/`vertical-align` percentages refer to the parent
    ///   font size, the element's font size and the element's line height.
    /// - Relative `font-size` keywords (`larger`, `smaller`) and absolute ones (`medium`,
    ///   `x-large`) are not turned into lengths.
    /// The viewport is 400px wide here and the parent 200px, so the two cases are distinguishable.
    /// </summary>
    [TestFixture]
    public class RelativeValueComputedStyleTests
    {
        private static string Computed(string html, string property)
        {
            var config = Configuration.Default
                .WithCss()
                .WithRenderDevice(new DefaultRenderDevice { ViewPortWidth = 400, ViewPortHeight = 300, FontSize = 16 });
            var document = BrowsingContext.New(config).GetService<IHtmlParser>().ParseDocument(html);
            return document.GetElementById("target").ComputeCurrentStyle().GetPropertyValue(property);
        }

        [TestCase("font-size: 2em", "font-size", "40px")]
        [TestCase("width: 2em", "width", "40px")]
        [TestCase("margin-top: 1em", "margin-top", "20px")]
        [TestCase("padding-left: 1em", "padding-left", "20px")]
        [TestCase("line-height: 2em", "line-height", "40px")]
        [TestCase("font-size: 10px; width: 2em", "width", "20px")]
        [TestCase("font-size: 10px; letter-spacing: 1em", "letter-spacing", "10px")]
        [TestCase("font-size: 10px; line-height: 2em", "line-height", "20px")]
        public void EmResolvesAgainstTheElementFontSize(string declarations, string property, string expected)
        {
            Assert.AreEqual(expected, Computed($"<div style=\"font-size: 20px\"><p id=target style=\"{declarations}\">x</p></div>", property));
        }

        // the metrics of the font are not known: 1ex = 1ch = 0.5em, 1cap = 0.7em, 1ic = 1em
        [TestCase("width: 2ic", "width", "40px")]
        [TestCase("width: 10cap", "width", "140px")]
        [TestCase("width: 2ric", "width", "20px")]
        [TestCase("width: 2rex", "width", "10px")]
        [TestCase("width: 2rch", "width", "10px")]
        [TestCase("width: 10rcap", "width", "70px")]
        // a number is inherited as such, i.e., multiplied with the font size of the element
        [TestCase("width: 2lh", "width", "60px")]
        [TestCase("font-size: 10px; width: 2lh", "width", "30px")]
        [TestCase("line-height: 7px; width: 2lh", "width", "14px")]
        [TestCase("line-height: 200%; width: 2lh", "width", "80px")]
        [TestCase("line-height: calc(1 + 1); width: 2lh", "width", "80px")]
        [TestCase("line-height: normal; width: 1lh", "width", "24px")]
        [TestCase("line-height: normal; font-size: 10px; width: 1lh", "width", "12px")]
        [TestCase("line-height: initial; width: 1lh", "width", "24px")]
        [TestCase("line-height: inherit; width: 1lh", "width", "30px")]
        [TestCase("font: 10px/3 serif; width: 1lh", "width", "30px")]
        [TestCase("--l: 3; line-height: var(--l); width: 1lh", "width", "60px")]
        [TestCase("--f: 10px/3 serif; font: var(--f); width: 1lh", "width", "30px")]
        [TestCase("width: calc(1lh + 1px)", "width", "31px")]
        [TestCase("width: 2rlh", "width", "40px")]
        // in these lh refers to the parent
        [TestCase("font-size: 1lh", "font-size", "30px")]
        [TestCase("font-size: 10px; line-height: 2lh", "line-height", "60px")]
        [TestCase("line-height: 2rlh", "line-height", "40px")]
        public void FontRelativeUnits(string declarations, string property, string expected)
        {
            Assert.AreEqual(expected, Computed($"<html style=\"font-size: 10px; line-height: 2\"><div style=\"font-size: 20px; line-height: 1.5\"><p id=target style=\"{declarations}\">x</p></div></html>", property));
        }

        // on the root these refer to the initial values, i.e., 16px and normal
        [TestCase("font-size: 10lh", "font-size", "192px")]
        [TestCase("line-height: 10lh", "line-height", "192px")]
        [TestCase("line-height: 10rlh", "line-height", "192px")]
        [TestCase("line-height: 10px; width: 2rlh", "width", "20px")]
        public void LineHeightUnitsOnTheRoot(string declarations, string property, string expected)
        {
            Assert.AreEqual(expected, Computed($"<html id=target style=\"{declarations}\"></html>", property));
        }

        [TestCase("horizontal-tb", "10vi", "40px")]
        [TestCase("horizontal-tb", "10vb", "30px")]
        [TestCase("vertical-rl", "10vi", "30px")]
        [TestCase("vertical-rl", "10svi", "30px")]
        [TestCase("vertical-rl", "10vb", "40px")]
        [TestCase("vertical-rl", "10dvb", "40px")]
        [TestCase("vertical-rl", "10vw", "40px")]
        [TestCase("var(--w); --w: vertical-rl", "10vi", "30px")]
        public void LogicalViewportUnitsFollowTheWritingModeOfTheRoot(string mode, string length, string expected)
        {
            Assert.AreEqual(expected, Computed($"<html style=\"writing-mode: {mode}\"><p id=target style=\"writing-mode: horizontal-tb; width: {length}\">x</p></html>", "width"));
        }

        // a registered custom property is computed, i.e., one with lh depends on the line height
        [TestCase("--x: 2lh; line-height: 10px; width: var(--x)", "width", "20px")]
        [TestCase("--x: 2lh; line-height: var(--x)", "line-height", "normal")]
        [TestCase("--x: 2lh; line-height: var(--x, 5px)", "line-height", "5px")]
        [TestCase("--x: 2lh; line-height: var(--x, 5px); width: var(--x)", "width", "10px")]
        [TestCase("--x: 2lh; --y: var(--x); line-height: var(--y); width: var(--x)", "width", null)]
        [TestCase("--x: 2lh; font-size: var(--x, 10px); line-height: 2; width: var(--x)", "width", "40px")]
        [TestCase("--x: 2lh; font: 10px/var(--x) serif; width: var(--x)", "width", null)]
        [TestCase("--x: 2rlh; line-height: var(--x, 5px)", "line-height", "38.4px")]
        public void RegisteredPropertiesWithLineHeightUnitsDoNotRecurse(string declarations, string property, string expected)
        {
            var computed = Computed("<style>@property --x { syntax: '<length>'; inherits: false; initial-value: 0px }</style>" +
                $"<p id=target style=\"{declarations}\">x</p>", property);

            if (expected is not null)
            {
                Assert.AreEqual(expected, computed);
            }
        }

        [Test]
        public void RegisteredPropertyWithRootLineHeightOnTheRootDoesNotRecurse()
        {
            Assert.AreEqual("5px", Computed("<html id=target style=\"--x: 2rlh; line-height: var(--x, 5px)\"><style>@property --x { syntax: '<length>'; inherits: false; initial-value: 0px }</style></html>", "line-height"));
        }

        [Test]
        public void RemResolvesAgainstTheRootFontSize()
        {
            Assert.AreEqual("20px", Computed("<html style=\"font-size: 10px\"><body><p id=target style=\"width: 2rem\">x</p></body></html>", "width"));
        }

        // rem in the font-size of the root refers to the initial font size (CSS Values 4, 6.1.1),
        // instead of recursing into the font size being computed - found on developer.mozilla.org
        [TestCase("font-size: 2rem", "32px")]
        [TestCase("--size: 2rem; font-size: var(--size)", "32px")]
        [TestCase("--size: 1.5rem; font-size: calc(var(--size) + 2px)", "26px")]
        public void RemInTheFontSizeOfTheRootRefersToTheInitialFontSize(string declarations, string expected)
        {
            var html = $"<html id=target style=\"{declarations}\"><body><p style=\"width: 1rem\">x</p></body></html>";

            Assert.AreEqual(expected, Computed(html, "font-size"));
        }

        [Test]
        public void RemInTheFontSizeOfTheRootCanBeRendered()
        {
            var config = Configuration.Default.WithCss().WithRenderDevice(new DefaultRenderDevice { FontSize = 16 });
            var document = BrowsingContext.New(config).GetService<IHtmlParser>().ParseDocument(
                "<html style=\"--size: 0.625rem; font-size: var(--size)\"><body><p id=target style=\"width: 2rem\">x</p></body></html>");

            var tree = document.DefaultView.Render();

            Assert.IsNotNull(tree);
            Assert.AreEqual("20px", document.GetElementById("target").ComputeCurrentStyle().GetPropertyValue("width"));
        }

        [TestCase("width: 50%", "width", "50%", "100px")]
        [TestCase("margin-left: 10%", "margin-left", "10%", "20px")]
        [TestCase("padding-top: 5%", "padding-top", "5%", "10px")]
        [TestCase("text-indent: 10%", "text-indent", "10%", "20px")]
        [TestCase("width: calc(50% + 10px)", "width", "calc(50% + 10px)", "110px")]
        [TestCase("flex: 2 1 50%", "flex-basis", "50%", "100px")]
        public void PercentagesDoNotResolveAgainstTheViewport(string declarations, string property, string percentage, string resolved)
        {
            var computed = Computed($"<div style=\"width: 200px\"><p id=target style=\"{declarations}\">x</p></div>", property);

            Assert.That(computed, Is.AnyOf(percentage, resolved));
        }

        [TestCase("background-size: 50% auto", "background-size", "50% auto", "50%")]
        [TestCase("object-position: right top", "object-position", "right top", "100% 0%")]
        [TestCase("row-gap: 5%", "row-gap", "5%", "5%")]
        public void PercentagesOfOtherBoxesStayPercentages(string declarations, string property, string expected, string alternative)
        {
            var computed = Computed($"<div style=\"width: 200px\"><p id=target style=\"{declarations}\">x</p></div>", property);

            Assert.That(computed, Is.AnyOf(expected, alternative));
        }

        [Test]
        public void FontSizePercentageResolvesAgainstTheParentFontSize()
        {
            Assert.AreEqual("24px", Computed("<div style=\"font-size: 20px\"><p id=target style=\"font-size: 120%\">x</p></div>", "font-size"));
        }

        [Test]
        public void LineHeightPercentageResolvesAgainstTheElementFontSize()
        {
            Assert.AreEqual("30px", Computed("<div style=\"font-size: 20px\"><p id=target style=\"line-height: 150%\">x</p></div>", "line-height"));
        }

        [Test]
        public void InheritedLineHeightPercentageIsTheParentsAbsoluteLength()
        {
            Assert.AreEqual("30px", Computed("<div style=\"font-size: 20px; line-height: 150%\"><p id=target style=\"font-size: 10px\">x</p></div>", "line-height"));
        }

        [Test]
        public void VerticalAlignPercentageResolvesAgainstTheLineHeight()
        {
            var computed = Computed("<div style=\"width: 200px\"><span id=target style=\"line-height: 20px; vertical-align: -20%\">x</span></div>", "vertical-align");

            Assert.That(computed, Is.AnyOf("-20%", "-4px"));
        }

        [TestCase("medium", "16px")]
        [TestCase("x-large", "24px")]
        public void AbsoluteFontSizeKeywordsComputeToLengths(string keyword, string expected)
        {
            Assert.AreEqual(expected, Computed($"<div style=\"font-size: 20px\"><p id=target style=\"font-size: {keyword}\">x</p></div>", "font-size"));
        }

        [TestCase("larger")]
        [TestCase("smaller")]
        public void RelativeFontSizeKeywordsComputeToLengths(string keyword)
        {
            var computed = Computed($"<div style=\"font-size: 20px\"><p id=target style=\"font-size: {keyword}\">x</p></div>", "font-size");

            Assert.That(computed, Does.EndWith("px"));
        }
    }
}
