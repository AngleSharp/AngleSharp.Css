#nullable disable
namespace AngleSharp.Css.Tests.Values
{
    using AngleSharp.Css.Converters;
    using AngleSharp.Css.Dom;
    using AngleSharp.Text;
    using NUnit.Framework;
    using System;
    using static CssConstructionFunctions;

    /// <summary>
    /// A converter that succeeds without reading anything (e.g. WithAny if no option matched)
    /// used to be repeated up to the maximum of 65,535 times, for every invalid declaration.
    /// </summary>
    [TestFixture]
    public class OneOrMoreValueConverterTests
    {
        sealed class CountingConverter : IValueConverter
        {
            private readonly IValueConverter _converter;

            public CountingConverter(IValueConverter converter) => _converter = converter;

            public Int32 Calls { get; private set; }

            public ICssValue Convert(StringSource source)
            {
                Calls++;
                return _converter.Convert(source);
            }
        }

        private static CountingConverter AnyOfWeight() =>
            new CountingConverter(ValueConverters.WithAny(ValueConverters.Assign("weight", "weight")));

        [Test]
        public void StopsWhenNothingWasRead()
        {
            var converter = AnyOfWeight();
            var value = converter.Many().Convert(new StringSource("a"));
            Assert.IsNull(value);
            Assert.AreEqual(1, converter.Calls);
        }

        [Test]
        public void StopsWhenNothingMoreWasRead()
        {
            var converter = AnyOfWeight();
            var source = new StringSource("weight weight a");
            var value = converter.Many().Convert(source);
            Assert.AreEqual("weight weight", value.CssText);
            Assert.AreEqual(3, converter.Calls);
            Assert.AreEqual('a', source.Current);
        }

        [TestCase("font-synthesis", "a")]
        [TestCase("font-synthesis", "weight a")]
        [TestCase("color-scheme", "!")]
        [TestCase("color-scheme", "light 1")]
        public void InvalidValueIsRejected(String name, String value)
        {
            var style = ParseDeclarations(name + ": " + value);
            Assert.AreEqual("", style.GetPropertyValue(name));
        }
    }
}
