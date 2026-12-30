#nullable disable
namespace AngleSharp.Css.Tests.Styling
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.RenderTree;
    using AngleSharp.Dom;
    using AngleSharp.Html.Dom;
    using AngleSharp.Html.Parser;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    /// <summary>
    /// Applies random (but reproducible) changes to a document, after each of which the styles
    /// that are kept must be the ones of styling everything again. This finds the combinations
    /// of selectors, inherited values, and changes nobody thought of; a found one should get a
    /// case of its own in IncrementalRenderTests.
    /// </summary>
    [TestFixture]
    public class RandomChangeTests
    {
        private static readonly String[] Classes = { "a", "b", "c", "d", "e", "f", "g", "h" };

        private static readonly String[] Tags = { "div", "span", "p", "i", "details", "section" };

        private static readonly String[] Declarations =
        {
            "color: red", "color: blue", "color: inherit", "color: currentColor", "color: var(--v, green)", "border: 1px solid", "border-color: currentColor",
            "border-left: 2px solid red", "font-size: 20px", "font-size: 2em", "font-size: larger", "font-weight: bolder", "font-weight: 300", "font-family: serif", "font: italic 12px serif",
            "margin: 1em", "margin-inline-start: 3px", "margin-left: 4px", "margin-left: inherit", "padding: 1lh", "padding-left: 1rem", "width: inherit", "width: 50%", "width: 5cqw",
            "cursor: pointer", "cursor: inherit", "letter-spacing: 1em", "letter-spacing: 2px", "word-spacing: 1px", "text-align: center", "text-align: inherit", "visibility: hidden",
            "text-transform: uppercase", "font-style: italic", "line-height: 2", "line-height: 30px", "direction: rtl", "writing-mode: vertical-rl", "--v: 1px", "--v: blue", "--w: var(--v)",
            "display: none", "display: flex", "float: left", "all: initial", "all: inherit", "all: unset", "all: revert", "all: revert-layer", "color: unset", "color: revert", "display: revert", "margin: revert-layer", "margin-inline-start: revert", "margin-left: revert-layer", "color: revert-layer !important", "--v: revert", "font-size: initial", "content: 'x'", "content: attr(class)", "content: none",
            "container-type: inline-size", "opacity: 0.5", "color: red !important", "margin-left: 1px !important",
        };

        private static readonly String[] Properties = { "color", "font-size", "margin-left", "cursor", "font", "border", "--v", "line-height", "visibility", "display", "width", "direction" };

        [Test]
        public void KeptStylesOfARenderFollowRandomChanges([Range(1, 12)] Int32 seed)
        {
            var random = new Random(seed);
            var document = Create(random);
            var window = document.DefaultView;
            var steps = new List<String>();

            for (var i = 0; i < 40; i++)
            {
                var kept = Describe(window.Render());
                AppContext.SetSwitch(RenderStyleCache.DisableSwitch, true);

                try
                {
                    var fresh = Describe(window.Render());

                    if (fresh != kept)
                    {
                        Assert.Fail(GetDifference(fresh, kept) + Environment.NewLine + String.Join(Environment.NewLine, steps) +
                            Environment.NewLine + document.DocumentElement.OuterHtml + Environment.NewLine + GetText(document));
                    }
                }
                finally
                {
                    AppContext.SetSwitch(RenderStyleCache.DisableSwitch, false);
                }

                // sometimes several changes are seen at once
                for (var j = random.Next(1, 4); j > 0; j--)
                {
                    steps.Add(i + ": " + Change(document, random));
                }
            }
        }

        [Test]
        public void ComputedStylesFollowRandomChanges([Range(1, 6)] Int32 seed)
        {
            const Int32 steps = 15;
            var random = new Random(seed);
            var document = Create(random);

            for (var i = 0; i < steps; i++)
            {
                // the collection of the former step is kept, if it is the same
                var kept = GetComputedStyles(document);
                // the same document by the same changes, but without having computed any styles
                var otherRandom = new Random(seed);
                var other = Create(otherRandom);

                for (var j = 0; j < i; j++)
                {
                    Change(other, otherRandom);
                }

                Assert.AreEqual(GetComputedStyles(other), kept, "step " + i);
                Change(document, random);
            }
        }

        private static String GetComputedStyles(IDocument document) => String.Join(Environment.NewLine,
            document.All.Select(m => m.LocalName + "." + m.ClassName + " { " + document.DefaultView.GetComputedStyle(m).CssText + " }"));

        private static String GetDifference(String fresh, String kept)
        {
            var lines = fresh.Split('\n');
            var others = kept.Split('\n');
            var index = Enumerable.Range(0, Math.Min(lines.Length, others.Length)).FirstOrDefault(i => lines[i] != others[i]);
            return "expected " + lines[index].Trim() + Environment.NewLine + "but was  " + others[index].Trim();
        }

        private static String GetText(IDocument document) => String.Concat(document.Head.Children.OfType<IHtmlStyleElement>().Select(m => ((ICssStyleSheet)m.Sheet).ToCss()));

        private static T Pick<T>(IReadOnlyList<T> items, Random random) => items[random.Next(items.Count)];

        private static IDocument Create(Random random)
        {
            var html = new StringBuilder("<style>");

            for (var i = 0; i < 25; i++)
            {
                html.Append(CreateRule(random)).Append('\n');
            }

            html.Append("</style><style>").Append(CreateRule(random)).Append("</style><body>");
            var device = new DefaultRenderDevice { ViewPortWidth = 1000, ViewPortHeight = 800 };
            var config = Configuration.Default.WithCss().WithRenderDevice(device);
            var document = BrowsingContext.New(config).GetService<IHtmlParser>().ParseDocument(html.ToString());
            var parents = new List<IElement> { document.Body };

            for (var i = 0; i < 30; i++)
            {
                var element = CreateElement(document, random);
                Pick(parents, random).AppendChild(element);
                parents.Add(element);
            }

            return document;
        }

        private static IElement CreateElement(IDocument document, Random random)
        {
            var element = document.CreateElement(Pick(Tags, random));
            element.ClassName = Pick(Classes, random) + " " + Pick(Classes, random);
            element.TextContent = "t";

            if (random.Next(4) == 0)
            {
                element.SetAttribute("style", Pick(Declarations, random));
            }

            return element;
        }

        private static String CreateSelector(Random random)
        {
            String Class() => "." + Pick(Classes, random);

            return random.Next(24) switch
            {
                0 => Class() + " > " + Class(),
                1 => Class() + " + " + Class(),
                2 => Class() + " ~ " + Class() + " " + Pick(Tags, random),
                3 => Class() + ":not(" + Class() + ")",
                4 => ":is(" + Class() + ", " + Class() + " " + Class() + ")",
                5 => Class() + ":has(" + Class() + ")",
                6 => Class() + ":hover",
                7 => Class() + ":hover " + Class(),
                8 => Class() + "::before",
                9 => Class() + " " + Class() + "::after",
                10 => Class() + ":hover::before",
                11 => "::before",
                12 => Class() + ":first-child",
                13 => Class() + " > :nth-child(2n of " + Class() + ")",
                14 => "[data-x] " + Class(),
                15 => Class() + "[data-x], #" + Pick(Classes, random) + " " + Class(),
                16 => Pick(Tags, random),
                17 => "* > " + Pick(Tags, random),
                18 => Class() + " *",
                19 => Class() + ", " + Class() + ":hover, " + Class() + " > " + Class(),
                20 => ":where(" + Class() + ") " + Class(),
                21 => Class() + " " + Class(),
                _ => Class(),
            };
        }

        private static String CreateStyleRule(Random random) =>
            CreateSelector(random) + " { " + Pick(Declarations, random) + "; " + Pick(Declarations, random) + " }";

        private static String CreateRule(Random random) => random.Next(14) switch
        {
            0 => "@media (min-width: 900px) { " + CreateStyleRule(random) + " }",
            1 => "@layer l" + random.Next(3) + " { " + CreateStyleRule(random) + " }",
            2 => "@container (min-width: 300px) { " + CreateStyleRule(random) + " }",
            3 => "@scope (." + Pick(Classes, random) + ") to (." + Pick(Classes, random) + ") { " + CreateStyleRule(random) + " }",
            4 => "." + Pick(Classes, random) + " { " + Pick(Declarations, random) + "; " + CreateStyleRule(random) + " &." + Pick(Classes, random) + " { " + Pick(Declarations, random) + " } }",
            5 => "@supports (display: flex) { " + CreateStyleRule(random) + " }",
            _ => CreateStyleRule(random),
        };

        private static String Change(IDocument document, Random random)
        {
            var element = Pick(document.Body.QuerySelectorAll("*").DefaultIfEmpty(document.Body).ToList(), random);
            // the disabled ones are not in the list of the document
            var sheet = (ICssStyleSheet)Pick(document.Head.Children.OfType<IHtmlStyleElement>().ToList(), random).Sheet;
            var name = Pick(Classes, random);
            var declaration = Pick(Declarations, random);
            var description = " on " + element.LocalName + "." + element.ClassName + " (" + name + ", " + declaration + ")";
            var kind = random.Next(24);

            switch (kind)
            {
                case <= 5:
                    element.ClassList.Toggle(name);
                    return "class" + description;
                case <= 8:
                    element.SetAttribute("style", declaration);
                    return "style" + description;
                case <= 10:
                    var parts = declaration.Split(new[] { ':' }, 2);
                    element.GetStyle().SetProperty(parts[0], parts[1].Replace("!important", "").Trim());
                    return "inline declaration" + description;
                case 11:
                    var removed = Pick(Properties, random);
                    element.GetStyle().RemoveProperty(removed);
                    return "removed " + removed + description;
                case 12:
                    element.AppendChild(CreateElement(document, random));
                    return "append" + description;
                case 13 when element != document.Body:
                    element.Parent.InsertBefore(CreateElement(document, random), element);
                    return "insert" + description;
                case 14 when document.Body.QuerySelectorAll("*").Length > 15:
                    element.Remove();
                    return "remove" + description;
                case 15 when element != document.Body:
                    var target = Pick(document.Body.QuerySelectorAll("*").Where(m => !element.Contains(m)).DefaultIfEmpty(document.Body).ToList(), random);

                    if (!element.Contains(target))
                    {
                        target.AppendChild(element);
                    }

                    return "move" + description;
                case 16:
                    element.SetPseudoClass("hover", random.Next(2) == 0);
                    return "hover" + description;
                case 17:
                    element.ToggleAttribute("data-x");
                    return "attribute" + description;
                case 18:
                    element.Id = name;
                    return "id" + description;
                case 19:
                    element.ToggleAttribute("open");
                    return "open" + description;
                case 20:
                    var rule = CreateRule(random);
                    sheet.Insert(rule, random.Next(sheet.Rules.Length + 1));
                    return "insert rule " + rule;
                case 21 when sheet.Rules.Length > 1:
                    sheet.RemoveAt(random.Next(sheet.Rules.Length));
                    return "remove rule";
                case 22:
                    var styles = sheet.Rules.OfType<ICssStyleRule>().ToList();

                    if (styles.Count > 0)
                    {
                        var style = Pick(styles, random);

                        if (random.Next(3) == 0)
                        {
                            style.SelectorText = "." + name;
                        }
                        else if (random.Next(3) == 0 && style.Style.Length > 0)
                        {
                            var property = style.Style.First();
                            property.IsImportant = !property.IsImportant;
                        }
                        else
                        {
                            style.Style.CssText = declaration;
                        }
                    }

                    return "change rule" + description;
                case 23:
                    var device = (DefaultRenderDevice)document.Context.GetService<IRenderDevice>();
                    device.ViewPortWidth = device.ViewPortWidth == 1000 ? 600 : 1000;
                    return "device";
                default:
                    sheet.IsDisabled = !sheet.IsDisabled;
                    return "disable";
            }
        }

        // the order is not compared: a style that is kept has inherited values in the order they
        // had in the parent then
        private static String GetDeclarations(ICssStyleDeclaration style) =>
            String.Join("; ", style.Select(m => m.Name + ": " + m.Value + (m.IsImportant ? " !important" : "")).OrderBy(m => m, StringComparer.Ordinal));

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
                result.Append(element.Ref is IPseudoElement pseudo ? "::" + pseudo.PseudoName : element.Ref.LocalName + "." + element.Ref.ClassName)
                    .Append(" { ").Append(GetDeclarations(element.SpecifiedStyle)).Append(" } { ").Append(GetDeclarations(element.ComputedStyle)).AppendLine(" }");
            }
            else
            {
                result.AppendLine(node.Ref.TextContent);
            }

            foreach (var child in node.Children)
            {
                Describe(child, result, depth + 1);
            }
        }
    }
}
