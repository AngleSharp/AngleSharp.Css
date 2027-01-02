# AGENTS.md

This guide helps coding agents become productive quickly in the AngleSharp.Css repository.

## 1) What this repository is

- AngleSharp.Css is the CSS extension package for AngleSharp.
- It provides CSS parsing, CSSOM objects, declaration/value conversion, stylesheet integration, and render tree support.
- Main code lives in `src/AngleSharp.Css`.
- Tests live in `src/AngleSharp.Css.Tests`.

## 2) Fast start commands

From repository root:

```bash
# Full build + unit tests through Fallout (Linux/macOS)
./build.sh

# Full build + unit tests through Fallout (Windows PowerShell)
./build.ps1

# Run tests directly
dotnet test src/AngleSharp.Css.Tests/AngleSharp.Css.Tests.csproj

# Build solution directly
dotnet build src/AngleSharp.Css.sln

# Run CSS performance benchmark (Release)
dotnet run --project src/AngleSharp.Performance.Css/AngleSharp.Performance.Css.csproj -c Release --framework net10.0

# Short benchmark smoke run
dotnet run --project src/AngleSharp.Performance.Css/AngleSharp.Performance.Css.csproj -c Release --framework net10.0 -- --job short
```

Notes:

- CI invokes `./build.sh -AngleSharpVersion 1.11.0` on Linux and `./build.ps1` on Windows.
- Treat warnings as errors is enabled in `src/Directory.Build.props`.

## 3) Build and target framework facts

- Library project: `src/AngleSharp.Css/AngleSharp.Css.csproj`
  - Targets: `netstandard2.0;net8.0;net10.0`
  - Additional Windows-only targets: `net462;net472`
  - The AngleSharp dependency defaults to version `1.11.0` and allows versions below `2.0.0`.
  - The `net8.0` and `net10.0` targets set `IsAotCompatible`, so trim and AOT analyzer warnings fail the build.
- Test project: `src/AngleSharp.Css.Tests/AngleSharp.Css.Tests.csproj`
  - Targets: `net8.0`
- Fallout entrypoint: `build/Build.cs`
  - Default target chain runs unit tests.

## 4) Repository map (where to change what)

- `src/AngleSharp.Css/Parser`
  - Front-end parser (`CssParser`), tokenizer, builder, and micro parsers.
  - If parsing/tokenization behavior changes, start here.

- `src/AngleSharp.Css/Declarations`
  - One static class per declaration (name, converter, initial value, flags).
  - Example pattern: `DisplayDeclaration.cs`.

- `src/AngleSharp.Css/Factories/DefaultDeclarationFactory.cs`
  - Central registration table that wires declaration metadata.
  - New declaration support usually needs an entry here.

- `src/AngleSharp.Css/ValueConverters.cs` and `src/AngleSharp.Css/Converters`
  - Converter composition and reusable converter building blocks.
  - New value grammar often starts with a converter addition or composition.

- `src/AngleSharp.Css/Values`
  - CSS value object model (primitives, composites, function values, tuples/lists).

- `src/AngleSharp.Css/Dom` and `src/AngleSharp.Css/Dom/Internal`
  - Public CSSOM interfaces/enums and internal implementations of rules, declarations, and sheets.

- `src/AngleSharp.Css/Constants`
  - Canonical names and keyword constants (`PropertyNames`, `RuleNames`, `CssKeywords`, etc.).

- `src/AngleSharp.Css/RenderTree`
  - Render tree construction and render node/value computation.

- `src/AngleSharp.Css/Painting`
  - CSS Painting API: the paint worklet registry, paint definitions, the canvas-like rendering context abstractions, and the default recording context.
  - Scripting engines and renderers plug in through `IPaintWorkletModuleLoader` and `IPaintRenderingContextFactory`; nothing here may depend on a script engine.

- `src/AngleSharp.Css/FeatureValidators`
  - Validators used for media feature / supports-style checks.

- `src/AngleSharp.Css.Tests`
  - Test suites grouped by concern: declarations, rules, parsing, values, styling, extensions.

## 5) Common change playbooks

### Add or adjust a CSS declaration/property

1. Add or update declaration metadata class in `src/AngleSharp.Css/Declarations`.
2. Ensure canonical property name exists in `src/AngleSharp.Css/Constants/PropertyNames.cs`.
3. Wire declaration in `src/AngleSharp.Css/Factories/DefaultDeclarationFactory.cs`.
4. Add tests in `src/AngleSharp.Css.Tests/Declarations` and/or related top-level declaration test files.
5. Validate computed/style integration with tests in `src/AngleSharp.Css.Tests/Styling` when behavior impacts cascade/computation.

### Add or adjust value grammar

1. Extend converter composition in `src/AngleSharp.Css/ValueConverters.cs` and/or converter implementations in `src/AngleSharp.Css/Converters`.
2. Add/update specific value objects in `src/AngleSharp.Css/Values` if needed.
3. If grammar requires function or token-level parser support, update `src/AngleSharp.Css/Parser/Micro`.
4. Add tests under `src/AngleSharp.Css.Tests/Values` and declaration tests that consume the grammar.

### Add or adjust at-rules / CSSOM rule behavior

1. Public contract changes in `src/AngleSharp.Css/Dom` interfaces.
2. Implementation changes in `src/AngleSharp.Css/Dom/Internal/Rules`.
3. Parser/builder adjustments in `src/AngleSharp.Css/Parser`.
4. Rule-focused tests in `src/AngleSharp.Css.Tests/Rules`.

### Render-tree-related changes

1. Update computation/building in `src/AngleSharp.Css/RenderTree`.
2. Confirm integration in `src/AngleSharp.Css/Extensions/WindowExtensions.cs` and styling flows.
3. Add or update tests in `src/AngleSharp.Css.Tests/Styling`.

## 6) Test strategy for agents

- Prefer targeted test runs while iterating:

```bash
dotnet test src/AngleSharp.Css.Tests/AngleSharp.Css.Tests.csproj --filter FullyQualifiedName~CssProperty
```

- Before finishing, run full tests for confidence:

```bash
dotnet test src/AngleSharp.Css.Tests/AngleSharp.Css.Tests.csproj
```

- If changing multi-target-sensitive code (conditional behavior, APIs), also run full build via Fallout script to mimic CI flow.

## 7) Style and safety expectations

- Follow `.editorconfig` (spaces, indent size 4 for `.cs`, LF endings).
- Preserve existing namespace/file organization; this repo is convention-heavy.
- Avoid broad refactors when making focused feature fixes.
- Keep public API changes intentional; many files under `Dom` are effectively surface area.
- Existing code mixes nullable contexts (`#nullable enable` and `#nullable disable`); do not normalize unrelated files.
- Stay trim- and AOT-clean. The library sets `IsAotCompatible` on its .NETCoreApp targets, so the trim and AOT analyzers run on every build and a warning breaks it. Reflection over a runtime type (`GetType().GetProperties()`, `Assembly.GetTypes()`) is what they reject: read members off an annotated generic parameter instead (`Css<T, TProperties>` via AngleSharp's `ToDictionary<T>`), or use a fixed table. The analyzers only see the library itself; publishing a small `PublishAot` console app against it is the end-to-end check.
- In `src/AngleSharp.Css/ValueConverters.cs`, avoid static field initializers that reference converters declared later in the same file. Forward references can capture `null` during type initialization and only fail at runtime.
- Rendering again keeps the styles of the elements that did not change (`RenderTree/RenderStyleCache.cs`), so whatever changes styles has to be visible to it. DOM changes come from a `MutationObserver`; a change of the CSSOM has to call `CssStyleVersion.Advance` with the rule or sheet it changes (which advances that sheet's version, not a global one), and a change bound to a document that does not mutate its DOM (an inline style changed without its attribute, a forced structural pseudo-class) with the document, as the existing setters do. A new pseudo-class whose matches can change without a DOM mutation (focus, popovers, user state) makes its rules volatile in `Dom/Internal/StyleDependencies.cs`, unless the cache compares that state itself (`CompareStates`). The pseudo-elements are kept with their element, and a volatile rule is only matched again by the elements with one of its keys (`Dom/Internal/VolatileMatches.cs`). What a rule depends on is kept with the rule (`StyleDependencies.RuleInfo`), so it may only come from its selector. Computing a style may not look at an inherited property in `RenderStyleCache.PassedOn`; a value that does (e.g. one resolving `currentColor`) has to take the property out of there. A property changed in place is shared with the kept styles, so it has to call `CssStyleVersion.AdvanceProperties` (`CssStyleDeclaration.OnPropertyModified`). `src/AngleSharp.Css.Tests/Styling/IncrementalRenderTests.cs` compares each kind of change against a render without reuse (switch `AngleSharp.Css.DisableStyleReuse`); add a case there for a new one. `RandomChangeTests.cs` does the same with random selectors and changes; after a change here, run it with a few hundred more seeds than it has by default.
- The declarations of an element are applied in the order `StyleCascade` (`Dom/Internal/StyleCascade.cs`) gets them. A new source of declarations is added there with its origin and layer, not set on the computed style directly, as `revert` and `revert-layer` look for the winner without some of them. The `all` property stays one declaration (`AllDeclaration`) until `StyleCascade` gives its keyword to the properties, so do not expand it while parsing; a computed style never contains it. The tests are in `src/AngleSharp.Css.Tests/Styling/RevertKeywordTests.cs` and `AllPropertyTests.cs`.
- Untrusted input can nest arbitrarily deep, and a stack overflow ends the process. `CssBuilder` parses nested blocks recursively and carries a depth that stops at `CssParserOptions.MaxNestingDepth`, and the value and condition parsers (`CalcParser`, `ColorParser`, `ConditionParser`, `MediumParser`) stop at `CssParserOptions.MaxValueNestingDepth`, made current by `ValueNesting` while a parser builds; a new recursive parsing path needs the same. The limits are a mitigation, not a fix: the recursion is still there, so a raised limit can still overflow the stack. `src/AngleSharp.Css.Tests/Parsing/DeepNesting.cs` holds the tests, which parse on a 256 KB stack.
- Untrusted input does not have to nest to stop an application (`src/AngleSharp.Css.Tests/Parsing/HostileInput.cs` holds the tests). A list parsed in a loop can still build a deep structure, e.g. `a + b + c` nests in the left operand (`CssCalcBinaryExpression`) and `@layer a.b.c` in the layers: walk these in a loop. A loop over a converter has to end when nothing was read. Do not concatenate strings or `Concat` sequences per item, search the rest of the text again per item, or use regular expressions where two adjacent parts match the same characters (e.g. `\d+\.?\d*` in a group that repeats). A pattern of the style sheet needs a timeout. What a nested rule asks its parents goes through `NestedMatches`, as it is exponential otherwise. Substituting custom properties goes through the `CssSubstitutionBudget` of the element, as each property may refer to the same long value.
- Style sheets are parsed in parallel with one context, and the services of a context (e.g. the selector factories) are plain dictionaries shared by all of them. Do not register anything in them while parsing: what belongs to one parse goes through a `[ThreadStatic]` that the registered creator reads (see `NestingSelector.Prepare`). The tests are in `src/AngleSharp.Css.Tests/Parsing/ParallelParsing.cs`.
- Nested rules find their parent when matching (`CssRule.GetNestingParent`, `GetScopeRule`), so while parsing a rule needs its parent (`SetParent`) before its selector is set. The declarations directly in a group rule nested in a style rule, and the ones after a nested rule, are in a style rule of their own at their place (`NestedDeclarationsSelector`, filled by `CssBuilder.FillNestingBlock`), which is written as plain declarations when serializing (`NestedBlock`). A new group rule that can be nested has to be added to `CssBuilder.CreateNestedGroup`, `StyleCollectionExtensions.GetNestedRules`, and `StyleCollection.AddNestedLayers`. The tests are in `src/AngleSharp.Css.Tests/Extensions/Nesting.cs`.
- Whether the rules in `@container` and `@starting-style` apply depends on the element: `StyleCollection.GetRules` contains them, so check `StyleCollection.GetCondition` (with the `RuleConditions` of the element) before using one. A container is an ancestor with its computed style (`ContainerScope`), which is not there yet when the render tree matches elements in parallel; these elements are matched again while the tree is built (`RuleConditions.IsDeferring`). The container units (e.g. `cqw`) find their container through the `CssComputeContext`, which has to be given the parent, and a style with one is computed on every render (`RenderStyleCache.Entry.HasReadContainer`). The tests are in `src/AngleSharp.Css.Tests/Styling/ContainerQueryTests.cs` and `StartingStyleTests.cs`.

## 8) Documentation and onboarding references

- Root overview: `README.md`
- Extended docs index: `docs/README.md`
- Suggested docs learning order is documented in `docs/README.md`.

## 9) Quick pre-PR checklist for agents

1. Did I update all required wiring points (constants, declaration metadata, factory registration, parser/converter where needed)?
2. Did I add focused tests in the closest matching test area?
3. Does `dotnet test src/AngleSharp.Css.Tests/AngleSharp.Css.Tests.csproj` pass?
4. If CI-relevant build behavior changed, did I run `./build.sh` (or `./build.ps1` on Windows)?
5. Did I avoid unrelated formatting churn and preserve established structure?
