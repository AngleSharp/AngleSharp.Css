namespace AngleSharp.Css.Tests.Values
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Values;
    using NUnit.Framework;
    using System;
    using static CssConstructionFunctions;

    [TestFixture]
    public class UnitConversionTests
    {
        [Test]
        public void LengthParseCorrectPxValue()
        {
            var s = "12px";
            var v = default(CssLengthValue);
            var r = CssLengthValue.TryParse(s, out v);
            Assert.IsTrue(r);
            Assert.AreEqual(12f, v.Value);
            Assert.AreEqual(CssLengthValue.Unit.Px, v.Type);
        }

        [Test]
        public void LengthParseIncorrectValue()
        {
            var s = "123.5";
            var v = default(CssLengthValue);
            var r = CssLengthValue.TryParse(s, out v);
            Assert.IsFalse(r);
        }

        [Test]
        public void LengthParseCorrectVwValue()
        {
            var s = "12.2vw";
            var v = default(CssLengthValue);
            var r = CssLengthValue.TryParse(s, out v);
            Assert.IsTrue(r);
            Assert.AreEqual(12.2, v.Value);
            Assert.AreEqual(CssLengthValue.Unit.Vw, v.Type);
        }

        [Test]
        public void LengthToPixelsPercentThrowsOnInvalidRenderDimensions()
        {
            var l = new CssLengthValue(50, CssLengthValue.Unit.Percent);
            var renderDevice = new DefaultRenderDevice();
            Assert.Throws<ArgumentException>(() => l.ToPixel(renderDevice, RenderMode.Undefined));
            Assert.Throws<ArgumentException>(() => l.ToPixel(null, RenderMode.Undefined));
        }

        [Test]
        public void LengthToPixelsEmThrowsOnInvalidRenderDimensions()
        {
            var l = new CssLengthValue(50, CssLengthValue.Unit.Em);
            var renderDevice = new DefaultRenderDevice { FontSize = 0 };
            Assert.Throws<ArgumentException>(() => l.ToPixel(renderDevice, RenderMode.Undefined));
            Assert.Throws<ArgumentException>(() => l.ToPixel(null, RenderMode.Undefined));
        }

        [Test]
        public void LengthToPixelsEmIsZeroForAnElementWithoutFontSize()
        {
            // e.g. translate(1em) on an element with font-size: 0, found on GitHub
            var l = new CssLengthValue(50, CssLengthValue.Unit.Em);
            Assert.AreEqual(0.0, l.ToPixel(new ElementDimensions(), RenderMode.Undefined));
        }

        [Test]
        public void LengthToPixelsPercentIsZeroForAnEmptyElement()
        {
            // e.g. translate(-50%) on an element without a width
            var l = new CssLengthValue(-50, CssLengthValue.Unit.Percent);
            Assert.AreEqual(0.0, l.ToPixel(new EmptyElementDimensions(), RenderMode.Horizontal));
        }

        private sealed class EmptyElementDimensions : IRenderDimensions
        {
            public double RenderWidth => 0;

            public double RenderHeight => 0;

            public double FontSize => 16;
        }

        private sealed class ElementDimensions : IRenderDimensions
        {
            public double RenderWidth => 100;

            public double RenderHeight => 50;

            public double FontSize => 0;
        }

        [Test]
        public void LengthToPixelsCorrectPercentWidth()
        {
            var l = new CssLengthValue(50, CssLengthValue.Unit.Percent);
            var renderDevice = new DefaultRenderDevice {ViewPortWidth = 500};
            Assert.AreEqual(250, l.ToPixel(renderDevice, RenderMode.Horizontal));
        }

        [Test]
        public void LengthToPixelsCorrectPercentHeight()
        {
            var l = new CssLengthValue(25, CssLengthValue.Unit.Percent);
            var renderDevice = new DefaultRenderDevice {ViewPortHeight = 600};
            Assert.AreEqual(150, l.ToPixel(renderDevice, RenderMode.Vertical));
        }

        [Test]
        public void LengthToPixelsCorrectRem()
        {
            var l = new CssLengthValue(25, CssLengthValue.Unit.Rem);
            var renderDevice = new DefaultRenderDevice {FontSize = 10};
            Assert.AreEqual(250, l.ToPixel(renderDevice, RenderMode.Undefined));
        }

        [Test]
        public void LengthToPixelsCorrectEm()
        {
            var l = new CssLengthValue(10, CssLengthValue.Unit.Em);
            var renderDevice = new DefaultRenderDevice {FontSize = 10};
            Assert.AreEqual(100, l.ToPixel(renderDevice, RenderMode.Undefined));
        }

        [Test]
        public void LengthToPixelsCorrectVh()
        {
            var l = new CssLengthValue(10, CssLengthValue.Unit.Vh);
            var renderDevice = new DefaultRenderDevice {ViewPortHeight = 1000};
            Assert.AreEqual(100, l.ToPixel(renderDevice, RenderMode.Undefined));
        }

        [Test]
        public void LengthToPixelsCorrectVw()
        {
            var l = new CssLengthValue(20, CssLengthValue.Unit.Vw);
            var renderDevice = new DefaultRenderDevice {ViewPortWidth = 1000};
            Assert.AreEqual(200, l.ToPixel(renderDevice, RenderMode.Undefined));
        }

        [Test]
        public void LengthToPixelsCorrectVmax()
        {
            var l = new CssLengthValue(20, CssLengthValue.Unit.Vmax);
            var renderDevice = new DefaultRenderDevice
            {
                ViewPortHeight = 1000,
                ViewPortWidth = 500
            };
            Assert.AreEqual(200, l.ToPixel(renderDevice, RenderMode.Undefined));
        }

        [Test]
        public void LengthToPixelsCorrectVmin()
        {
            var l = new CssLengthValue(20, CssLengthValue.Unit.Vmin);
            var renderDevice = new DefaultRenderDevice
            {
                ViewPortHeight = 1000,
                ViewPortWidth = 500
            };
            Assert.AreEqual(100, l.ToPixel(renderDevice, RenderMode.Undefined));
        }

        [Test]
        public void LengthToPercentCorrectWidth()
        {
            var l = new CssLengthValue(100, CssLengthValue.Unit.Px);
            var renderDevice = new DefaultRenderDevice {ViewPortWidth = 500};
            Assert.AreEqual(20, l.To(CssLengthValue.Unit.Percent, renderDevice, RenderMode.Horizontal));
        }

        [Test]
        public void LengthToPercentCorrectHeight()
        {
            var l = new CssLengthValue(100, CssLengthValue.Unit.Px);
            var renderDevice = new DefaultRenderDevice {ViewPortHeight = 1000};
            Assert.AreEqual(10, l.To(CssLengthValue.Unit.Percent, renderDevice, RenderMode.Vertical));
        }

        [Test]
        public void LengthToRemCorrectValue()
        {
            var l = new CssLengthValue(100, CssLengthValue.Unit.Px);
            var renderDevice = new DefaultRenderDevice {FontSize = 16};
            Assert.AreEqual(6.25d, l.To(CssLengthValue.Unit.Rem, renderDevice, RenderMode.Undefined));
        }

        [Test]
        public void LengthToEmCorrectValue()
        {
            var l = new CssLengthValue(1600, CssLengthValue.Unit.Px);
            var renderDevice = new DefaultRenderDevice {FontSize = 16};
            Assert.AreEqual(100, l.To(CssLengthValue.Unit.Em, renderDevice, RenderMode.Undefined));
        }

        [Test]
        public void LengthToVhCorrectValue()
        {
            var l = new CssLengthValue(100, CssLengthValue.Unit.Px);
            var renderDevice = new DefaultRenderDevice {ViewPortHeight = 1000};
            Assert.AreEqual(10, l.To(CssLengthValue.Unit.Vh, renderDevice, RenderMode.Undefined));
        }

        [Test]
        public void LengthToVwCorrectValue()
        {
            var l = new CssLengthValue(50, CssLengthValue.Unit.Px);
            var renderDevice = new DefaultRenderDevice {ViewPortWidth = 1000};
            Assert.AreEqual(5, l.To(CssLengthValue.Unit.Vw, renderDevice, RenderMode.Undefined));
        }

        [Test]
        public void LengthToVmaxCorrectValue()
        {
            var l = new CssLengthValue(50, CssLengthValue.Unit.Px);
            var renderDevice = new DefaultRenderDevice
            {
                ViewPortWidth = 1000,
                ViewPortHeight = 500
            };
            Assert.AreEqual(5, l.To(CssLengthValue.Unit.Vmax, renderDevice, RenderMode.Undefined));
        }

        [Test]
        public void LengthToVminCorrectValue()
        {
            var l = new CssLengthValue(50, CssLengthValue.Unit.Px);
            var renderDevice = new DefaultRenderDevice
            {
                ViewPortWidth = 1000,
                ViewPortHeight = 500
            };
            Assert.AreEqual(10, l.To(CssLengthValue.Unit.Vmin, renderDevice, RenderMode.Undefined));
        }

        [Test]
        public void AngleParseCorrectDegValue()
        {
            var s = "1.35e2deg";
            var v = default(CssAngleValue);
            var r = CssAngleValue.TryParse(s, out v);
            Assert.IsTrue(r);
            Assert.AreEqual(135f, v.Value);
            Assert.AreEqual(CssAngleValue.Unit.Deg, v.Type);
        }

        [Test]
        public void ResolutionParseCorrectDpiValue()
        {
            var s = "-24.0dpi";
            var v = default(CssResolutionValue);
            var r = CssResolutionValue.TryParse(s, out v);
            Assert.IsTrue(r);
            Assert.AreEqual(-24f, v.Value);
            Assert.AreEqual(CssResolutionValue.Unit.Dpi, v.Type);
        }

        [Test]
        public void FrequencyParseCorrectKhzValue()
        {
            var s = "17.123khz";
            var v = default(CssFrequencyValue);
            var r = CssFrequencyValue.TryParse(s, out v);
            Assert.IsTrue(r);
            Assert.AreEqual(17.123, v.Value);
            Assert.AreEqual(CssFrequencyValue.Unit.Khz, v.Type);
        }

        [Test]
        public void TimeParseCorrectSecondsValue()
        {
            var s = "0s";
            var v = default(CssTimeValue);
            var r = CssTimeValue.TryParse(s, out v);
            Assert.IsTrue(r);
            Assert.AreEqual(0f, v.Value);
            Assert.AreEqual(CssTimeValue.Unit.S, v.Type);
        }

        [Test]
        public void AngleParseIncorrectValue()
        {
            var s = "123.deg";
            var v = default(CssAngleValue);
            var r = CssAngleValue.TryParse(s, out v);
            Assert.IsFalse(r);
        }

        [TestCase("width", "400PX", "400px")]
        [TestCase("width", "1.5Em", "1.5em")]
        [TestCase("width", "1E1EM", "10em")]
        [TestCase("width", "10CqMin", "10cqmin")]
        [TestCase("width", "4\\000050X", "4px")]
        [TestCase("width", "4\\50 X", "4px")]
        [TestCase("width", "4\\70 x", "4px")]
        [TestCase("width", "4\\70x", "4px")]
        [TestCase("width", "4p\\78", "4px")]
        [TestCase("width", "1.5p\\78", "1.5px")]
        [TestCase("margin", "4p\\78  5px", "4px 5px")]
        [TestCase("width", "10Q", "10q")]
        [TestCase("width", "calc(1PX + 2Px)", "calc(1px + 2px)")]
        [TestCase("transition-duration", "200MS", "200ms")]
        [TestCase("transition-duration", "2S", "2s")]
        [TestCase("transform", "rotate(45DEG)", "rotate(45deg)")]
        [TestCase("grid-template-columns", "1FR 20PX", "1fr 20px")]
        public void UnitsInDeclarationsAreCaseInsensitive(String name, String value, String expected)
        {
            var sheet = ParseStyleSheet($"a {{ {name}: {value} }}");
            var rule = (ICssStyleRule)sheet.Rules[0];
            Assert.AreEqual(expected, rule.Style.GetPropertyValue(name));
        }

        [TestCase("q")]
        [TestCase("cap")]
        [TestCase("ic")]
        [TestCase("lh")]
        [TestCase("rex")]
        [TestCase("rcap")]
        [TestCase("rch")]
        [TestCase("ric")]
        [TestCase("rlh")]
        [TestCase("vi")]
        [TestCase("vb")]
        [TestCase("svi")]
        [TestCase("svb")]
        [TestCase("lvi")]
        [TestCase("lvb")]
        [TestCase("dvi")]
        [TestCase("dvb")]
        public void LengthUnitsAreKept(String unit)
        {
            Assert.IsTrue(CssLengthValue.TryParse("2" + unit, out var length));
            Assert.AreEqual("2" + unit, length.CssText);
            var device = new DefaultRenderDevice { ViewPortWidth = 400, ViewPortHeight = 300, FontSize = 16 };
            var pixels = length.ToPixel(device, RenderMode.Horizontal);
            Assert.Greater(pixels, 0.0);
            Assert.AreEqual(2.0, new CssLengthValue(pixels).To(length.Type, device, RenderMode.Horizontal), 1e-9);
        }

        [Test]
        public void QuarterMillimetersAreAbsolute()
        {
            var length = new CssLengthValue(40.0, CssLengthValue.Unit.Q);
            Assert.IsTrue(length.IsAbsolute);
            Assert.AreEqual(new CssLengthValue(1.0, CssLengthValue.Unit.Cm).ToPixel(null), length.ToPixel(null), 1e-9);
        }

        [Test]
        public void UnitsInMediaQueriesAreCaseInsensitive()
        {
            var sheet = ParseStyleSheet("@media (min-width: 400PX) and (min-resolution: 2DPPX) { }");
            var rule = (ICssMediaRule)sheet.Rules[0];
            Assert.AreEqual("(min-width: 400px) and (min-resolution: 2dppx)", rule.Media.MediaText);
        }

        [TestCase("hz", CssFrequencyValue.Unit.Hz)]
        [TestCase("Hz", CssFrequencyValue.Unit.Hz)]
        [TestCase("kHz", CssFrequencyValue.Unit.Khz)]
        [TestCase("KHZ", CssFrequencyValue.Unit.Khz)]
        [TestCase("\u212AHz", CssFrequencyValue.Unit.None)]
        [TestCase(null, CssFrequencyValue.Unit.None)]
        public void FrequencyUnitsAreAsciiCaseInsensitive(String unit, CssFrequencyValue.Unit expected)
        {
            Assert.AreEqual(expected, CssFrequencyValue.GetUnit(unit));
        }

        [Test]
        public void UnitsAreCaseInsensitiveWhenParsingValues()
        {
            Assert.IsTrue(CssLengthValue.TryParse("12PX", out var length));
            Assert.AreEqual("12px", length.CssText);
            Assert.IsTrue(CssAngleValue.TryParse("12Turn", out var angle));
            Assert.AreEqual("12turn", angle.CssText);
            Assert.IsTrue(CssResolutionValue.TryParse("2X", out var resolution));
            Assert.AreEqual(CssResolutionValue.Unit.X, resolution.Type);
        }
    }
}