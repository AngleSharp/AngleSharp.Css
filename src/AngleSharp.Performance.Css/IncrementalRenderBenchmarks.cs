namespace AngleSharp.Performance.Css
{
    using AngleSharp;
    using AngleSharp.Css;
    using AngleSharp.Css.Dom;
    using AngleSharp.Dom;
    using BenchmarkDotNet.Attributes;
    using System;
    using System.Linq;
    using System.Text;

    /// <summary>
    /// Renders a document again after a small change, as an application does that updates a
    /// class or an inline style: the time should depend on what changed, not on the size of the
    /// document or its sheet. The elements have rules with states and pseudo-elements.
    /// </summary>
    [MemoryDiagnoser]
    public class IncrementalRenderBenchmarks
    {
        private IDocument _document = null!;
        private IWindow _window = null!;
        private IElement _leaf = null!;
        private ICssStyleSheet _sheet = null!;
        private Int32 _step;

        [Params(500, 6000)]
        public Int32 Components { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            var html = new StringBuilder("<!doctype html><html><head><style>* { box-sizing: border-box } .on { opacity: .5 } .theme .c1-title { color: gray }");

            for (var i = 0; i < Components; i++)
            {
                html.Append(".c").Append(i).Append(" { margin: 1em; color: #123 } .c").Append(i).Append("-title:hover { color: red } .c")
                    .Append(i).Append(" > .c").Append(i).Append("-title::before { content: 'x' }\n");
            }

            html.Append("</style></head><body>");

            for (var i = 0; i < 1000; i++)
            {
                html.Append("<div class=c").Append(i % Components).Append("><p class=c").Append(i % Components).Append("-title><span>Text</span></p></div>");
            }

            var config = Configuration.Default.WithRenderDevice(new DefaultRenderDevice { ViewPortWidth = 1280, ViewPortHeight = 800 }).WithCss();
            _document = BrowsingContext.New(config).OpenAsync(req => req.Content(html.ToString())).GetAwaiter().GetResult();
            _window = _document.DefaultView!;
            _leaf = _document.QuerySelectorAll("span").ElementAt(500);
            _sheet = (ICssStyleSheet)_document.StyleSheets[0]!;
            _window.Render();
        }

        [Benchmark(Baseline = true)]
        public Object Unchanged() => _window.Render();

        [Benchmark]
        public Object InlineStyleOfAnElement()
        {
            _leaf.SetAttribute("style", "margin-left: " + (++_step % 100) + "px");
            return _window.Render();
        }

        [Benchmark]
        public Object ClassOfAnElement()
        {
            _leaf.ClassList.Toggle("on");
            return _window.Render();
        }

        [Benchmark]
        public Object ClassOfTheBody()
        {
            _document.Body!.ClassList.Toggle("theme");
            return _window.Render();
        }

        [Benchmark]
        public Object DeclarationOfARule()
        {
            ((ICssStyleRule)_sheet.Rules[1]).Style.SetProperty("opacity", (++_step % 100 / 100.0).ToString(System.Globalization.CultureInfo.InvariantCulture));
            return _window.Render();
        }

        [Benchmark]
        public Object InsertedRule()
        {
            _sheet.Insert(".inserted { color: red }", 0);
            var tree = _window.Render();
            _sheet.RemoveAt(0);
            return tree;
        }

        [Benchmark]
        public String ComputedStyleAfterAnInlineStyle()
        {
            _leaf.SetAttribute("style", "margin-left: " + (++_step % 100) + "px");
            return _window.GetComputedStyle(_leaf).GetPropertyValue("margin-left");
        }
    }
}
