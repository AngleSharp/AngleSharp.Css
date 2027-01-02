---
title: "Supported Rules"
section: "AngleSharp.Css"
---
# Supported At-Rules

This page documents the at-rules recognized by the AngleSharp.Css parser (`CssBuilder.AtRuleMap`) and the corresponding CSSOM rule implementations.

## Coverage Model

- A rule is considered supported if the parser maps its name to a dedicated `Create*` path in `CssBuilder`.
- Unknown at-rules can still be kept as `CssUnknownRule` when `CssParserOptions.IsIncludingUnknownRules = true`.
- Support here means parsing and CSSOM representation. Runtime behavior (rendering/layout) is outside scope.

## Supported At-Rules

| At-rule | Primary spec(s) | Implementation notes | Potential limitations |
| --- | --- | --- | --- |
| `@media` | Media Queries | Parsed into `CssMediaRule` with nested rule list. | Media query validation follows parser behavior and can normalize unsupported syntax. |
| `@supports` | CSS Conditional Rules | Parsed into `CssSupportsRule` with nested rule list. | Condition text parsing is syntax-driven; unsupported condition branches may fail to materialize as a rule. |
| `@import` | CSS Cascading and Inheritance | Parsed into `CssImportRule` (`href` + media text). | Modern import modifiers (e.g. richer layered/supports forms) are not modeled as dedicated properties. |
| `@charset` | CSS Syntax | Parsed into `CssCharsetRule`. | Only string charset payload is modeled. |
| `@namespace` | CSS Namespaces | Parsed into `CssNamespaceRule` (prefix + namespace URI). | URI assignment path is URL-token centric; some alternate serializations may not round-trip identically. |
| `@page` | Paged Media | Parsed into `CssPageRule` with declaration block. The margin boxes (e.g. `@top-left`) are in its `Rules` as `ICssMarginRule`. The `size`, `marks`, `bleed`, and `page-orientation` descriptors are only known here. | The selector may have a page name, `:first`, `:left`, `:right`, and `:blank`. A rule with an invalid one is dropped, unless `IsToleratingInvalidSelectors` is set. |
| `@font-face` | CSS Fonts | Parsed into `CssFontFaceRule`. | Descriptor handling is limited to a fixed subset in `ContainedProperties` (`font-family`, `src`, `font-style`, `font-weight`, `font-stretch`, `unicode-range`, `font-variant`). |
| `@keyframes` | CSS Animations | Parsed into `CssKeyframesRule` with `CssKeyframeRule` children. | Keyframe content is declaration parsing only; semantic animation engine behavior is outside scope. |
| `@container` | CSS Containment / Container Queries | Parsed into `CssContainerRule` with nested rules, which apply depending on the containers of an element, see [Container Queries](#container-queries). | Sizes that need a layout have to be given by the host. `scroll-state()` queries are not supported. |
| `@layer` | CSS Cascade Layers | Parsed into `CssLayerRule` (statement and block forms). | Layer ordering semantics beyond parsed structure are not enforced by a rendering engine here. |
| `@scope` | CSS Scoping | Parsed into `CssScopeRule` with nested rules. | Scope prelude is stored as text; advanced selector semantics depend on parser support. |
| `@property` | CSS Properties and Values API | Parsed into `CssPropertyRule` (`Syntax`, `Inherits`, `InitialValue`, `IsValid`). Valid rules register the custom property: values are validated against the syntax and computed, the initial value and inheritance apply. | Registration follows the conditions of enclosing `@media` / `@supports` rules like style rules. Script can register custom properties with `CSS.registerProperty()` (`window.RegisterProperty(new PropertyDefinition { ... })`), which wins over `@property` for the same name. The registrations in effect are available as `ICssPropertyRegistration` via `document.GetRegisteredProperties()`, see [Typed OM](09-Typed-OM.md#registered-custom-properties). |
| `@starting-style` | CSS Transitions Level 2 | Parsed into `CssStartingStyleRule` with nested rules. | The rules are not part of the computed style, as in browsers. `window.ComputeStartingStyle(element)` gives the style including them, i.e. what transitions start from, or null if none applies. Transitions are not run. |
| `@view-transition` | View Transitions | Parsed into `CssViewTransitionRule` with descriptor storage. | Descriptors are stored generically, without dedicated descriptor schema validation. |
| `@position-try` | CSS Anchor Positioning | Parsed into `CssPositionTryRule` with declaration block. | No layout fallback engine; parsing/serialization only. |
| `@font-palette-values` | CSS Fonts Level 4 | Parsed into `CssFontPaletteValuesRule` with descriptor storage. | Descriptors are generic and not schema-validated per descriptor name/value. |
| `@color-profile` | CSS Color | Parsed into `CssColorProfileRule` with descriptor storage. | Descriptors are generic and not schema-validated per descriptor name/value. |
| `@counter-style` | CSS Counter Styles | Parsed into `CssCounterStyleRule` (`ICssCounterStyleRule`) with descriptor storage. | Descriptors are not schema-validated per value. Unknown ones are only kept with `IsIncludingUnknownDeclarations`. |
| `@font-feature-values` | CSS Fonts | Parsed into `CssFontFeatureValuesRule` (`ICssFontFeatureValuesRule`), including the blocks of feature values (e.g. `@styleset`) and `font-display`. | The feature values are kept for the serialization, but not exposed in the CSSOM. They are not validated. |
| `@viewport` | Device Adaptation (legacy) | Parsed into `CssViewportRule`. | Supports a fixed legacy descriptor subset (`min/max-width`, `min/max-height`, `zoom` family, `orientation`). |
| `@document` | Non-standard / vendor historical | Parsed into `CssDocumentRule` with nested rules. | Non-standard rule; interoperability expectations should be conservative. |

## Nesting in Style Rules

`@media`, `@supports`, `@layer` (block form), `@scope`, `@container`, and `@starting-style` can be nested in a style rule, holding declarations and further nested rules:

```css
.foo {
  @media (orientation: landscape) {
    grid-auto-flow: column;
  }
}
```

- The group rule is in the `Rules` of the `ICssStyleRule`. Its declarations are in a style rule with the selector `&`, which is one of its own `Rules`.
- In `@scope` the declarations and the `&` refer to the root of the scope; in its prelude the `&` refers to the enclosing style rule.
- Other at-rules, and the statement form of `@layer`, are not allowed in a style rule and dropped.
- Declarations after a nested rule come after it in the cascade, i.e., in `.foo { & { color: blue } color: green }` green wins. They are not in the `Style` of the `ICssStyleRule`, but in a style rule with the selector `&` at their place in its `Rules`.

## Container Queries

A `@container` rule is evaluated for each element against its nearest ancestor with the given name and a suitable `container-type`:

- Size queries support `width`, `height`, `inline-size`, `block-size`, `aspect-ratio`, and `orientation`, including ranges, `and`, `or`, and `not`.
- Style queries support custom properties, e.g. `style(--theme: dark)`, as the browsers do.
- A query that is not known, e.g. since the size of the container is not, does not match, also when negated.

There is no layout, so only the sizes that follow from the styles are known: lengths, percentages, and the automatic width of block boxes in normal flow (starting with the viewport of the `IRenderDevice`). A host with a layout gives the sizes of all others, e.g. of flex items:

```cs
sealed class LayoutSizes : ICssContainerSizeProvider
{
    // must only tell what is known from the last layout
    public bool TryGetContentSize(IElement element, out double width, out double height) { /* ... */ }
}

context.SetContainerSizeProvider(new LayoutSizes());
```

The container units (`cqw`, `cqh`, `cqi`, `cqb`, `cqmin`, `cqmax`) refer to the nearest container for their axis. Without one they refer to the viewport, as in browsers, and also when the size of the container is not known.

The sizes are read when styles are computed, so the document has to be rendered again after a layout changed them.

## Notes

- `CssRuleType` includes additional historical values such as region-style, but only the rules listed above are currently mapped by parser at-rule dispatch.
- If you need strict acceptance/rejection behavior for unknown at-rules, configure `CssParserOptions.IsIncludingUnknownRules` accordingly.
