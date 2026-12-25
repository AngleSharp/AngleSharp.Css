namespace AngleSharp.Css.Tests.Parsing
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Style sheets can be parsed in parallel, also with the parser of a shared context.
    /// </summary>
    [TestFixture]
    public class ParallelParsing
    {
        private const Int32 Sheets = 64;

        private static String CreateSource(Int32 index) => String.Concat(Enumerable.Range(0, 30).Select(i =>
            $".p{index} {{ & .c{i} {{ width: 1px }} > .d{i}[type=a s] {{ width: 2px }} &.e:is(& .f) {{ width: 3px }} @media all {{ & + & {{ width: 4px }} }} }} @scope (.s{index}) {{ & {{ width: 5px }} }} .q{index}[a^=b]:not(.z{i})::before {{ width: 6px }}"));

        private static void ParseAll(Func<ICssParser> getParser)
        {
            var expected = Enumerable.Range(0, Sheets).Select(i => new CssParser().ParseStyleSheet(CreateSource(i)).ToCss()).ToArray();

            for (var round = 0; round < 5; round++)
            {
                var parser = getParser();
                var actual = new String[Sheets];
                Parallel.For(0, Sheets, new ParallelOptions { MaxDegreeOfParallelism = 8 }, i =>
                    actual[i] = parser.ParseStyleSheet(CreateSource(i)).ToCss());
                CollectionAssert.AreEqual(expected, actual);
            }
        }

        [Test]
        public void SharedContextCanBeUsedInParallel() =>
            ParseAll(() => BrowsingContext.New(Configuration.Default.WithCss()).GetService<ICssParser>()!);

        [Test]
        public void SharedParserCanBeUsedInParallel() => ParseAll(() => new CssParser());

        [Test]
        public void ParentIsTheRightOneWhenParsingInParallel()
        {
            var context = BrowsingContext.New(Configuration.Default.WithCss());
            var document = context.OpenAsync(res => res.Content("<!doctype html>" + String.Concat(Enumerable.Range(0, Sheets).Select(i => $"<div class=p{i}></div>")))).Result;
            var parser = context.GetService<ICssParser>()!;
            var elements = document.QuerySelectorAll("div").ToArray();
            var wrong = 0;

            Parallel.For(0, Sheets * 20, new ParallelOptions { MaxDegreeOfParallelism = 8 }, i =>
            {
                var index = i % Sheets;
                // the same selector text, but in another parent for each
                var sheet = parser.ParseStyleSheet($".p{index} {{ &:not(.x) {{ width: 1px }} }}");
                var rule = (ICssStyleRule)((ICssStyleRule)sheet.Rules[0]).Rules[0];

                if (!rule.Selector.Match(elements[index], null) || rule.Selector.Match(elements[(index + 1) % Sheets], null))
                {
                    Interlocked.Increment(ref wrong);
                }
            });

            Assert.AreEqual(0, wrong);
        }

        [Test]
        public void NestingSelectorOutsideOfARuleIsStillTheScope()
        {
            var context = BrowsingContext.New(Configuration.Default.WithCss());
            var document = context.OpenAsync(res => res.Content("<!doctype html><p>x</p>")).Result;
            var plain = BrowsingContext.New(Configuration.Default).OpenAsync(res => res.Content("<!doctype html><p>x</p>")).Result;
            context.GetService<ICssParser>()!.ParseStyleSheet("p { & { width: 1px } }");

            Assert.AreEqual(plain.QuerySelectorAll("&").Length, document.QuerySelectorAll("&").Length);
            Assert.AreEqual(plain.QuerySelectorAll("& p").Length, document.QuerySelectorAll("& p").Length);
        }
    }
}
