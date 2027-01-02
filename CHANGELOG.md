# 1.7.0

Released on tbd.

- Fixed parsing in parallel with a shared context failing on nested rules
- Fixed blocks in the value of a custom property being lost
- Fixed `@counter-style` losing its name, and its descriptors unless unknown declarations are included
- Fixed `@font-feature-values` losing its family names and contents
- Fixed the margin boxes of `@page` being dropped
- Fixed `@page` losing its selector and then applying to all pages
- Fixed setting `CssText` of a rule keeping the previous declarations, having no effect for `@viewport`, and always throwing for a keyframe
- Fixed `string-set` with `content()` being dropped, and changing the case of the names
- Updated `ICssPageRule` to be an `ICssGroupingRule`
- Added `CssRuleType.Margin`
- Added support for `revert` and `revert-layer`
- Added the `page` property
- Added the `size` descriptor of `@page`, i.e., an invalid one is dropped even if unknown declarations are included
- Added `string()` in `content`, e.g., for the margin boxes of `@page`
- Added the `marks`, `bleed`, and `page-orientation` descriptors of `@page`
- Added `element()`, `leader()`, `target-counter()`, `target-counters()`, and `target-text()` in `content`
- Added `recto`, `verso`, `region`, `avoid-region`, and `all` for `break-before` and `break-after`

# 1.6.2

Released on Friday, December 25 2026.

- Improved invalid numbers in quirks mode, incomplete `url(` values, repeated `;`, and long media conditions taking excessive time
- Improved performance of custom properties with long names
- Improved memory usage of long custom properties used in many declarations
- Improved performance of rendering again after a change of an inline style, a class, or a rule
- Improved performance of `GetComputedStyle` with large style sheets
- Improved performance of accessing the rules of a style sheet by their index
- Fixed `color-mix()` and `light-dark()` recursing without a limit
- Fixed looping over an invalid `font-synthesis` or `color-scheme` value
- Fixed long `calc()` chains (e.g. `1px + 1px + ...`) and long `@layer` names (e.g. `a.a.a...`) overflowing
- Fixed `@document` with an invalid `regexp()` crashing
- Fixed a rule nested with `&` in an invalid rule crashing
- Fixed `&` referring to the wrong parent in certain nested selectors
- Fixed `font-synthesis` setting its longhands to the whole value
- Fixed declarations after a nested rule losing against it
- Fixed `list-style` without a type, also when given by a variable
- Fixed a rule nested in `@font-face`, `@page`, etc. ending the surrounding rule or dropping the declaration after it
- Fixed `container` with several names but no type
- Fixed rules nested in a style rule missing in the serialization
- Fixed nested selectors starting with a tag name (e.g. `.a { p { ... } }`) or a combinator (e.g. `.a { > p { ... } }`)
- Fixed a list of nested selectors (e.g. `.b, & > .c`) matching outside of the parent
- Fixed unknown at-rules in a style rule dropping the declaration after them
- Fixed units being case-sensitive
- Fixed units with a short escape
- Fixed concurrent reads of `SpecifiedStyle` crashing
- Fixed `@media` in a `@scope` rule ignoring the scope
- Fixed changes of rules nested in a group rule (e.g. `@media`) being missed after `replaceSync`
- Added support for `@layer`, `@scope`, `@container`, and `@starting-style` nested in style rules
- Added support for declarations and `&` in `@scope` rules
- Added evaluation of `@container` rules when computing styles, with size and `style()` queries
- Added the container units `cqw`, `cqh`, `cqi`, `cqb`, `cqmin`, and `cqmax`
- Added the missing length units, e.g., `q`, `lh`, `rlh`, `cap`, `ic`, `vi`, and `vb`
- Added `ICssContainerSizeProvider` for a layout to give the sizes of containers
- Added `ComputeStartingStyle()` to compute the style with the `@starting-style` rules

# 1.6.1

Released on Monday, December 21 2026.

- Improved parsing performance when styles update
- Added `GetHost` extension for pseudo elements

# 1.6.0

Released on Tuesday, November 24 2026.

- Fixed a comment in a declaration's value with a quote in it (e.g. `/* shouldn't */`) starting a string, which swallowed the rest of the style sheet (Acid2)
- Fixed an escaped `}` or `;` in a declaration's value (e.g. `error: \}`) ending the rule
- Fixed a `;` after a rule (e.g. `a { color: red; };`) being skipped instead of making the selector of the next rule invalid, which then applied
- Fixed `! important` with whitespace after the `!` not making the declaration important
- Fixed the `color` media feature, e.g. `(color)` and `(min-color: 0)` not matching, and `monochrome` without a value
- Fixed `not` making a media query with an unknown feature (e.g. `not all and (bogus)`) match
- Fixed `minmax()` with a math function (e.g. `repeat(auto-fill, minmax(min(100%, 17rem), 1fr))`) making `grid-template-columns` invalid in an auto repeat
- Fixed `@scope` rules never applying; a scope root and limit (`@scope (.a) to (.b)`) are respected
- Fixed color hints (e.g. `linear-gradient(black, 20%, white)`) and color interpolation methods (e.g. `in oklch`, `in hsl longer hue`) making a gradient invalid
- Fixed `conic-gradient` with both `from` and `at` being serialized with a comma between them
- Fixed `getComputedStyle` of a shadow host leaving out the `:host` rules of its shadow tree
- Fixed `getComputedStyle` of an element in a shadow tree ignoring the styles of its shadow root and not inheriting from the host
- Fixed `::marker`, `::first-line` and `::first-letter` rules never matching (e.g. for `getComputedStyle(li, '::marker')`)
- Fixed `AppendDefault` of the default style sheet provider dropping what was appended before
- Fixed a closed `details` showing more than its `summary`
- Fixed `transition-property` not accepting custom properties
- Fixed angles being computed in `rad` instead of the canonical `deg`
- Updated minimum version of AngleSharp to 1.11.0
- Added `::part()` styling the parts of shadow trees
- Added the `:modal` pseudo-class and the user agent styles of `dialog`
- Added the `:fullscreen` pseudo-class, which a host forces (`SetPseudoClass`) on the element it shows fullscreen, and its user agent styles
- Added `IAnimatedValueProvider` as the animation origin of the cascade
- Added `GetImageSource()` for `img` elements and `ImageSource` of render nodes
- Added `CssDom.Register`, the DOM of this library declared for a scripting engine

# 1.5.0

Released on Wednesday, November 18 2026.

- Improved CSS render tree construction performance - gains up to 50%
- Improved `getComputedStyle` called many times in a row to be much faster
- Fixed headings and table headers in a lighter parent (e.g. `body { font-weight: 300 }`) not being bold
- Fixed `getComputedStyle` giving `unset` instead of the inherited value of an inherited property or the initial one of another (e.g. `position: unset` was not `static`)
- Fixed `getComputedStyle` not blockifying the `display` of flex and grid items
- Added the CSS Painting API with the `paint()` image function (#277)
- Added support for registered custom properties via `@property` (#274)
- Added `CSS.registerProperty()`
- Added a common representation of registered custom properties (#275)
- Added typing registered custom properties in the Typed OM according to their syntax (#275)
- Added the CSS Typed OM in the `AngleSharp.Css.TypedOm` namespace (#276)

# 1.4.2

Released on Friday, November 13 2026.

- Improved serializing a style declaration, which happens with every change of an element's `style` by script (about 7 times faster): numbers are no longer formatted with a long custom format string, property names are only escaped when they need it, a `url()` is serialized once, and shorthands are only tried when all of their longhands are declared
- Fixed `grid-gap` not setting `row-gap` and `column-gap`, whose legacy name it is, and its single value (`grid-gap: 10px`) leaving the column gap unset
- Fixed a shorthand kept as written (e.g. `overflow`) whose value refers to a custom property (`overflow: var(--overflow)`, as Elementor's containers do) leaving its longhands (`overflow-x`, `overflow-y`) at their initial value, as they were taken from the value before the substitution
- Fixed a unitless zero with a sign or fraction (`-0`, `+0`, `0.0`) not being a length, so that a style attribute written with one (e.g. `background-position: -80px -0`, as a style set to `-0px` is serialized) lost the declaration when it was parsed again
- Fixed computing a `background` whose final layer only has a color (e.g., `background: linear-gradient(...), var(--accent)`), which threw a `NullReferenceException` for the element and all of its descendants
- Fixed `place-content`, `place-items` and `place-self` with a single value only setting the align longhand (e.g., `place-content: center` left `justify-content` without a value)
- Fixed declarations in an `@media` or `@supports` rule nested in a style rule (e.g., `.a { @media (min-width: 500px) { display: grid } }`) being dropped: they apply to the elements of the style rule

# 1.4.1

Released on Sunday, November 8 2026.

- Improved finding the rules of an element: `:root` rules and rules whose subject requires no id or class (e.g., `.list > *`, `.menu a`) are only tried on elements of that context, which made building GitHub's render tree about twice as fast
- Improved the cascade of many declarations replacing each other (e.g., the custom properties of a design system on `:root`)
- Improved reading values of computed styles, e.g., of properties that are not declared
- Improved the memory use of styles: declarations of a few entries have no index of their names, the explicit style of an element gives back the room it did not use, and resolving custom properties allocates nothing for elements without any
- Improved building the render tree of large documents by matching the selectors of their elements on all cores (turned off by the AppContext switch `AngleSharp.Css.DisableParallelism`)
- Fixed an empty custom property (e.g. `--tw-blur: ;`) being dropped, which made every value using it invalid, e.g. the `filter` of Tailwind's utilities
- Added `GetStyleCollection` to shadow roots, for the rules that style the elements of a shadow tree
- Added `RenderPartial` to the window for rendering an element into a render tree whose children are only built when they are read, e.g., to style an element again after a change of its state, or the document, telling about the children of each node once they are built, e.g., to style just what is laid out
- Added `RenderDocument` to the window for rendering the document with the given styles instead of gathering and indexing the rules of its style sheets anew
- Added `ComputeDeclarationsWithParent` to compute the style of an element (or of a pseudo-element) from the computed style of its parent, e.g., of a render tree, instead of computing the styles of all its ancestors

# 1.4.0

Released on Friday, November 6 2026.

- Updated to use a minimum of AngleSharp 1.10
- Improved rendering by building pseudo-elements and specified styles only when needed
- Improved presentational hints by reading the quirks mode without reflection (#268) @michaelthyregod
- Improved `GetInnerText` by using the render tree, skipping hidden content and reading shadow hosts through their slots (#267) @michaelthyregod
- Improved the memory use of render trees (#269) @michaelthyregod
- Fixed `maxWidth` of a style being a method for script
- Fixed the initial values of `position` and `background-origin` being named `inline` and `border-box`
- Fixed `getComputedStyle` giving script empty values for what was not declared instead of the initial values, e.g. `position` not being `static`
- Fixed `CSS.supports` throwing for a condition it can't parse, and not taking a declaration without parentheses
- Added support for `::selection` pseudo elements
- Added `addListener` and `removeListener` to `MediaQueryList`
- Added `selector()` to supports conditions
- Added the accessors of all style properties for script that can be applied (e.g. `gap`, `aspectRatio`, `gridTemplateColumns`, `inset`), with the names having hyphens (`style['max-width']`) and `float`
- Added `ICssUsedValueProvider`, for `getComputedStyle` to give script what layout found
- Added `CSSStyleSheet` and `adoptedStyleSheets` to the document
- Added support for the popover API using the `:popover-open` pseudo-class, the `::backdrop` pseudo-element

# 1.3.2

Released on Tuesday, November 3 2026.

- Improved the parser with a nesting limit for values and conditions (`MaxValueNestingDepth`) (#260) @michaelthyregod
- Improved indexing rules with deeply nested `:is()`, `:where()`, or `:matches()` (#261) @michaelthyregod
- Improved reading inherited properties on deep trees (e.g. `visibility` in `IsVisible` and `GetInnerText`) (#263) @michaelthyregod
- Fixed `min()`, `max()`, and `clamp()` being rejected in line widths such as `border-width` and the `border` shorthand
- Fixed `only` and the names of unknown schemes being rejected in `color-scheme`
- Fixed the default style of form controls to use the text color (not inherited, except for file inputs), font (`13.3333px Arial`, with a `normal` line height), padding, margins, and `box-sizing` of browsers, and added the one of `progress` and `meter`
- Fixed `font-size` keywords being relative to the parent's size, instead of absolute sizes matching browsers (`x-small` 10px, `small` 13px, `large` 18px, ...)
- Fixed `min()`, `max()` and `clamp()` being rejected in grid tracks and `background-size`/`mask-size`
- Fixed computing a `box-shadow` or `text-shadow` without a color throwing
- Added the default border of `iframe` and its `frameborder` attribute
- Added the presentational hints `cellspacing`, `cellpadding`, `border`, `align`, `valign`, `nowrap`, `background`, `hspace`, `vspace`, `size` and `face` of fonts and rules, `type` of lists, and the margin attributes of the body
- Added the quirks mode sheet of documents without a doctype (tables not inheriting font and alignment, the bottom margin of forms) and lengths without units and colors without a hash there
- Added `-webkit-center`, `-webkit-left` and `-webkit-right` for `text-align` (used for `<center>`) and `-webkit-baseline-middle` for `vertical-align`

# 1.3.1

Released on Sunday, November 1 2026.

- Improved the parser with a nesting limit for rules (`MaxNestingDepth`) (#258) @michaelthyregod
- Updated to use a minimum of AngleSharp 1.9 (#257) @michaelthyregod
- Added `Render(element, parent)` to the window, rendering the subtree of an element again below its parent's render node from an earlier render tree (e.g. after its inline style changed)
- Added trimming and Native AOT compatibility (#257) @michaelthyregod
- Added a trim-safe generic `Css` overload; the `Object` overload is obsolete (#257) @michaelthyregod

# 1.3.0

Released on Wednesday, October 28 2026.

- Improved the render tree to inherit declarations from the parent's style instead of copying them to every element (e.g. thousands of custom properties on `:root`)
- Improved merging declarations in the cascade, which was quadratic in the number of declarations
- Improved blockifying (e.g. `position: absolute` or `float`) to not merge all inherited declarations into the element's computed style
- Improved the cascade to also group rules by an attribute their subject requires (e.g. `[data-color-mode]`) and by the arguments of `:is()`, `:where()`, and `:matches()`, and to skip rules with an invalid selector
- Improved substituting variables by reusing the parsed shorthand (e.g. `border: var(--w) solid var(--c)`) and the tokens of custom properties across elements
- Improved matching `::before` and `::after` by grouping the rules targeting pseudo-elements by the id, class, or tag name of the element they belong to, instead of matching all of them against every element
- Improved reading a property of a computed style that is neither declared nor inherited (e.g. `border-bottom-width`), which looked through the declarations of all ancestors, and of the shorthands containing it, only to discard what it found
- Improved serializing lists of a single entry or two (e.g. one background layer), which needed no buffer
- Improved evaluating media queries, which serialized and parsed the value of every feature (e.g. `(min-width: 768px)`) again for each style computation
- Improved the cascade to leave out a style sheet linked again later (e.g. dev.to links each of its style sheets twice), which the later copy overrides anyway
- Fixed a declaration starting with `*` (the IE7 hack `*zoom: 1`) being taken for a nested rule that swallowed the following declarations or the rest of the style sheet; it is dropped up to its semicolon
- Fixed a `background` shorthand with a single position keyword followed by another value (e.g. `background: url(i.svg) center no-repeat` or `center red`) being dropped as invalid
- Fixed forms having a vertical margin (`1.12em`), which only quirks mode gives them
- Added `CssParserOptions.IsNotResolvingRelativeUrls` to prevent resolving the relative URLs in linked and imported style sheets
- Added `font-variant-east-asian` (`normal`, `jis78`/`jis83`/`jis90`/`jis04`/`simplified`/`traditional`, `full-width`/`proportional-width`, `ruby`), which used to be dropped as an unknown property
- Added `innerWidth`, `innerHeight`, and `devicePixelRatio` to the window, taken from the render device

# 1.2.2

Released on Sunday, October 25 2026.

- Improved the cascade to only match the rules that can apply to an element (grouped by the id, class, or tag name of their subject)
- Improved the render tree to skip computing `::before` and `::after` without a `content` declaration
- Improved the lookup of property declarations
- Fixed stack overflow for `rem` in the `font-size` of the root element (now refers to the initial font size)
- Fixed media queries in the range syntax of Media Queries 4 (`(width >= 600px)`, `(400px < width <= 700px)`), which never matched
- Fixed media queries combined with `or`, nested conditions (`(a) and ((b) or (c))`), and `not` applying to the whole query
- Fixed media queries with math functions as values (`(width < calc(50rem + 2rem))`), which were invalid
- Fixed `var()` substitution separating tokens with comments where they could not merge (e.g. `minmax(/**/15rem/**/,1fr)`), which made grid track lists invalid
- Fixed `gap` with a single value (e.g. `gap: 8px` or `gap: var(--gap)`) not setting `column-gap`
- Fixed flow-relative properties (e.g. `padding-inline`, `margin-inline-end`, `inset-inline-start`, `inline-size`) not applying to the physical sides; they are now mapped according to `writing-mode` and `direction`, sharing one cascade with the physical properties
- Fixed `orientation` media feature to follow the viewport instead of the device
- Fixed `matchMedia` throwing for an invalid query instead of evaluating it as `not all`
- Fixed the pseudo-elements of CSS 2 written with a single colon (e.g. `li:after`) not applying to the pseudo-element
- Fixed pseudo-classes before a pseudo-element (e.g. `li:first-child::after`) being matched against the pseudo-element instead of its originating element
- Fixed the `background` shorthand not accepting `currentcolor` as its color
- Fixed `aspect-ratio` not accepting a single number (e.g. `aspect-ratio: 1.8`, meaning `1.8 / 1`)
- Fixed grid area and line names (e.g. `grid-area: leadingVisual`) and other custom identifiers (`view-transition-name`, `anchor-name`, `position-anchor`, `animation-timeline`, `font-palette`) being lowercased, so they no longer matched case-sensitive names like the ones of `grid-template-areas`
- Fixed `em` and percentage lengths throwing for an element with `font-size: 0` or an empty box (e.g. in `translate()`)
- Added cascade layers (`@layer`) to the cascade, whose rules were ignored before
- Added shadow trees to the render tree: a shadow host renders its shadow tree (styled by the shadow root's style sheets, with the host as scope for `:host`) with slots showing their assigned nodes, unless hidden
- Added `:host` rules of a shadow tree styling the shadow host in the render tree; they lose against the author rules of the host's own tree unless important
- Added the presentational hints of HTML elements to the cascade: dimension attributes (e.g. `<img width=40 height=30>`, `<td width>`) and `bgcolor`/`text`/`color` attributes map to their CSS properties, before all author rules

# 1.2.1

Released on Friday, October 23 2026.

- Fixed computed `display` not blockified for floats
- Fixed computed `display` not blockified for absolutely positioned boxes
- FIxed computed `display` not blockified for the root element
- Added support for `::placeholder`

# 1.2.0

Released on Wednesday, October 21 2026.

- Improved default stylesheet to follow the HTML Standard's rendering section for links, `mark`, `pre`, `hr`, `fieldset`, `abbr[title]`, `summary`, table cell padding, and list padding
- Improved default stylesheet to isolate `bdi`, `[dir]`, and block elements for the bidi algorithm (`unicode-bidi: isolate`)
- Updated `p`, `pre`, `blockquote`, and list margins in the default stylesheet to `1em` (from `1.12em`)
- Updated computed percentages to remain percentages instead of resolving them against the viewport, except for `font-size` (parent font size) and `line-height` (element font size)
- Updated `calc()`, `min()`, and `max()` to keep their expression in the computed value when it cannot be resolved (e.g., `calc(50% + 10px)`)
- Updated `font` shorthand to serialize font size keywords as written (e.g., `large` instead of `1.2em`)
- Fixed `em` resolving against the device font size instead of the element's font size (the parent's font size for `font-size`)
- Fixed `rem` ignoring the root element's font size
- Fixed computed `font-size` keywords (`medium`, `x-large`, `larger`, `smaller`, ...) not resolving to lengths
- Fixed computing `ex` and `ch` lengths throwing an exception
- Fixed `ComputeCurrentStyle` throwing for a `box-shadow` or `text-shadow` layer without a blur radius
- Fixed `word-break`, `overflow-wrap`, and `word-wrap` not being inherited
- Fixed computed `border-radius` shorthand (and other shorthands merging computed lists, tuples, or periodic values) being empty
- Fixed `grid: auto-flow / ...` losing `auto-flow` and `dense` expanding to the wrong `grid-auto-flow` axis
- Fixed `counters()` losing the comma and the quotes of its separator string
- Fixed `color: currentcolor` not computing to the inherited color
- Fixed `flex: none` not expanding to `0 0 auto`
- Fixed `flex` shorthand leaving omitted longhands unset instead of `1` for the factors and `0%` for the basis (e.g., `flex: 1` is `1 1 0%`)
- Fixed computed `flex` shorthand dropping longhands at their initial value (e.g., `flex-basis: 40px` reading back as `40px` instead of `0 1 40px`)
- Fixed legacy `writing-mode` values (`lr`, `lr-tb`, `rl`, `rl-tb`, `tb`, `tb-rl`) being rejected instead of mapping to `horizontal-tb` / `vertical-rl`
- Fixed `content-visibility` accepting `collapse` instead of `auto`
- Fixed `min-width`, `min-height`, and their logical counterparts rejecting `auto`
- Fixed radial gradients without a size serializing a double space
- Added `space-evenly` and the remaining CSS Box Alignment 3 keywords (`start`, `end`, `left`, `right`, `normal`, `stretch`, `self-start`, `self-end`, `legacy`, `first` / `last baseline`, `safe` / `unsafe`)
- Added support for the multi-keyword `display` syntax (e.g., `inline flex`) and `display: contents` / `ruby`
- Added support for `min()`, `max()`, and `clamp()`
- Added support for `stretch` and `fit-content()` in sizing properties
- Added support for the small, large, and dynamic viewport units (e.g., `svh`, `lvw`, `dvmin`)
- Added support for the space-separated syntax of `hsl()` and `hwb()`, `color-mix()` (interpolated in sRGB), and `light-dark()`
- Added support for percentages in `opacity`, `fill-opacity`, and `stroke-opacity`
- Added support for `currentcolor` in shadows
- Added support for three- and four-value positions (e.g., `right 10px bottom 20px`) and edge offsets in `background-position-x` / `-y`
- Added support for `image-set()` and the `x` resolution unit
- Added support for `aspect-ratio: auto <ratio>`, `grid-template-*: subgrid`, and `text-indent` with `hanging` / `each-line`
- Added support for font weights in the range 1 to 1000 (also in `@font-face`) and `font-style: oblique <angle>`
- Added support for the `jump-*` positions of `steps()` and the `linear()` easing function
- Added support for `plus-lighter`, `image-rendering: pixelated`, `background-clip: text`, `border-image-repeat: space`, `outline-style: auto`, `overflow-wrap: anywhere`, `white-space: break-spaces`, two-value `text-overflow`, and `float` / `clear` with `inline-start` / `inline-end`
- Added `font-variant-numeric`, `font-variant-ligatures`, `text-orientation`, `transform-box`, and `transition-behavior` properties

# 1.1.4

Released on Tuesday, October 20 2026.

- Improved default stylesheet with HTML5 elements, non-rendered elements, and form control styles
- Updated computed zero lengths to serialize with their unit (e.g., `0px`)
- Updated cascade to always order author rules after default stylesheet rules
- Updated `font-variant` to be a shorthand for `font-variant-caps`
- Fixed rules matching the host being applied to its `::before` / `::after` pseudo-elements
- Fixed computed `font-weight` to resolve `bolder` / `lighter` against the parent's weight
- Fixed computed `border-*-radius` to keep percentages instead of resolving them to pixels
- Fixed computed `background-position` and `mask-position` to keep percentages instead of resolving them against the viewport
- Fixed computed `background-position` and `background-repeat` being empty
- Fixed computed `border-image-slice` serializing missing sides as `NaNpx`
- Fixed computing a unitless `border-image-width` or `border-image-outset` throwing
- Fixed `border-image-outset` dropping unitless numbers
- Fixed `text-align-last` not being inherited
- Added support for `display: flow-root`
- Added support for double-position color stops in gradients (e.g., `red 0 50%`)
- Added support for filter functions in `backdrop-filter`
- Added support for multiple layers in `mask-size`, `mask-repeat`, and `mask-position`
- Added support for percentages in `font-stretch`
- Added `font-variant-caps` property

# 1.1.3

Released on Thursday, October 15 2026.

- Improved pseudo-class matching to skip a per-element `ConditionalWeakTable` probe when no state has ever been forced via `SetPseudoClass`
- Fixed box-shadow serialization dropping zero blur before nonzero spread (#249) @PrzemyslawKlys

# 1.1.2

Released on Friday, September 11 2026.

- Fixed issue with calculation of CSS grid style
- Fixed default value of CSS gradients
- Fixed issue with Point2D style computations
- Fixed issue with style computation of `border-image-slice` declarations
- Fixed handling of `::before` and `::after` w.r.t. `content` declarations
- Added support for more `text-overflow` keywords
- Added `alignment-baseline` declaration
- Added `baseline-shift` declaration
- Added `color-interpolation-filters` declaration
- Added `clip-path` and `clip-rule` declarations
- Added `dominant-baseline` declaration
- Added `fill-opacity` and `fill-rule` declarations
- Added `marker-start`, `marker-mid`, and `marker-end` declarations
- Added `mask` declaration
- Added `text-underline-position` declaration
- Added `writing-mode` declaration

# 1.1.1

Released on Wednesday, September 9 2026.

- Fixed unresolved converter re-entry (#243) @sebastienros
- Fixed issue with computation of `transform` functions
- Fixed computed `animation` longhands retaining unresolved `initial` values
- Fixed percentage `border-radius` components resolving against the wrong axis
- Fixed default list styling for unordered lists
- Added shorthand decomposition and `clip` support for `overflow`
- Added explicit pseudo class handling via `SetPseudoClass`
- Added support for parsing `filter` declarations

# 1.1.0

Released on Saturday, September 5 2026.

- Improved evaluation of comma-separated media queries (#230)
- Fixed wrong media feature used for scripting (#233)
- Fixed wrong rientation and scan evaluation (#232)
- Fixed `not <known media type>` is always false (#231)
- Fixed `calc()` computations in AoT-compiled applications (#236) @sebastienros
- Fixed usage of `calc()` with unitless scaling (multiplication / division)
- Fixed case-sensitive matching of `and` / `or` in `@supports` and `from` / `to` in `@keyframes` (#240) @meziantou
- Fixed operator associativity and result units in `calc()` (#239) @meziantou
- Fixed unquoted and invalid `url()` handling (#238) @meziantou
- Fixed handling of invalid keyframe selectors
- Fixed stackoverflow due to cyclic CSS variables (#241)
- Added optional CSSOM compliant color seralization (#229) @lahma
- Added user-preference media features to the render device (#235) @lahma
- Added media query list evaluation using `IRenderDevice` (#228) @lahma

# 1.0.2

Released on Friday, August 21 2026.

- Fixed `oklab`/`oklch` usage with plain number as first argument (#225) @scasteran-jw

# 1.0.1

Released on Friday, July 31 2026.

- Fixed NRE in `mask-image` with gradients (#218)
- Improved cascade resolution performance (#220) @lahma

# 1.0.0

Released on Sunday, July 26 2026.

- First stable version

# 0.18.0

Released on Saturday, July 25 2026.

- Updated to use AngleSharp minimum version of 1.5 (#150)
- Updated media parsing to media L4 spec (#133)
- Updated naming of CSS values (e.g., `Color` to `CssColorValue`)
- Fixed issue when updating shorthands with invalid values (#129)
- Fixed issue with appended EOF character in `CssText` (#123)
- Fixed missing semicolon in `@page` rule (#135)
- Fixed integer serialization of keyframe stops (#128)
- Fixed ordering of rows and columns in `grid` and `grid-gap` (#137)
- Fixed inclusion of CSS from stylesheets (#116, #140)
- Fixed style empty if `text-align` is `start` (#151)
- Fixed computation of priority in CSS rules using multi selector
- Fixed `GetInnerText` multi-line / text node behavior (#155) @Seyden
- Fixed computation of relative (`em`) values to absolute (`px`) for `Length` (#136)
- Added further compactification of CSS tuples (#89, #93)
- Added new value types `CssPercentageValue`, `CssNumberValue`, and `CssIntegerValue`
- Added support for CSS nesting in style rules (#148)
- Added resolution of CSS variable names (#62)
- Added support for 8-digit hex color codes (#132)
- Added support for `margin-block` and `margin-inline` declarations
- Added support for `padding-block` and `padding-inline` declarations
- Added missing box model declarations (e.g., `aspect-ratio`, `block-size`, `overflow-clip-margin`)
- Added missing logical declarations (e.g., `inset`, `border-inline`, `border-end-start-radius`)
- Added missing alignment declarations (e.g., `justify-items`, `place-content`)
- Added missing animations declarations (e.g., `animation-composition`, `animation-delay-start`)
- Added missing scroll declarations (e.g., `scroll-behavior`, `overscroll-behavior`)
- Added missing fonts declarations (e.g., `font-display`, `font-palette`, `font-synthesis`)
- Added missing color declarations (e.g., `color-scheme`, `accent-color`)
- Added missing compositing declarations (e.g., `backdrop-filter`, `isolation`)
- Added missing shape declarations (e.g., `shape-outside`, `shape-rendering`)
- Added missing anchor positioning declarations (e.g., `anchor-name`, `anchor-scope`, `position-anchor`)
- Added missing text declarations (e.g., `text-underline-offset`, `tab-size`, `initial-letter`)
- Added missing masking declarations (e.g., `mask-image`, `mask-border-source`)
- Added missing auxiliary declarations (e.g., `counter-set`, `image-rendering`, `view-transition-name`)
- Added missing containment declarations (e.g., `contain`, `will-change`)
- Added more CSSOM possibilities and helpers (#6)
- Added more rules such as `@view-transition` or `@layer`
- Added parts of recent color spec update such as `rgb` with spaces (#131)
- Added now Color L4 parsing with `hsl`, `hwb`, `lab`, `lch`, `oklab`, and `oklch`
- Added support for recent CSS `list-type` values (#152)
- Added option to preserve comments in CSS stylesheet (#99)
- Added support for CSS container queries

# 0.17.0

Released on Sunday, January 15 2023.

- Updated build system to use NUKE instead of CAKE
- Dropped .NET Framework 4.6
- Updated to use AngleSharp 0.17
- Updated micro parser API to be public (#111)
- Fixed casing issue with color, timing, and gradient functions (#109)
- Fixed parsing of `skew` (#101)
- Fixed shorthand properties using `inherit` being omitted (#100)
- Added support for `@counter-style` (#102)
- Added support for `@font-feature-values` (#102)
- Added support for `conic-gradient` (#101)
- Added support for `scroll-snap-type` declaration (#91)

# 0.16.4

Released on Tuesday, February 15 2022.

- Fixed issue with wrong AngleSharp version used for build (#103)

# 0.16.3

Released on Wednesday, January 5 2022.

- Fixed issue with `text-shadow` missing the color part (#97)
- Fixed support for `IsToleratingInvalidSelectors` parser option (#98)
- Added `Color.UseHex` to change color output format (#96)

# 0.16.2

Released on Thursday, November 4 2021.

- Fixed issue with unbalanced grid areas and rows (#82)
- Fixed small numbers to be transformed into negative exponentials (#80)
- Fixed issue handling exponential unit values (#79)
- Fixed `InvalidCastException` in template merging with CSS variables (#83)

# 0.16.1

Released on Wednesday, August 11 2021.

- Fixed issue with certain letter combinations in data URIs (#76)
- Added support for `xxx-large` keyword in `font-size` (#77)

# 0.16.0

Released on Sunday, June 13 2021.

- Updated to use AngleSharp 0.16

# 0.15.1

Release on Sunday, June 6 2021.

- Extended values for the `width` declaration (#69)

# 0.15.0

Released on Thursday, April 22 2021.

- Added `fill` declaration (#59)
- Added support for legacy `linear-gradient` syntax (#66)
- Fixed parsing of `background: none` (#65)
- Fixed issues with brackets being removed for `calc` expressions (#67)
- Fixed issue throwing in `grid-template: none` serializations (#63, #68)
- Dropped support for the .NET Standard 1.3 target

# 0.14.2

Released on Thursday, June 11 2020.

- Fixed issue for representation of `counter()` and `counters()` (#58)
- Fixed parsing of numerical font-weight in font shorthand (#57)

# 0.14.1

Released on Monday, May 4 2020.

- Updated `ComputeDeclarations` and `ComputeCascadedStyle` to support `IEnumerable<ICssStyleRule>` (#53)

# 0.14.0

Released on Tuesday, April 7 2020.

- Added a way to compute relative dimensions (#3)
- Added render tree information incl. utilities (#4)
- Fixed issue with empty content (#42)
- Added debugger display attribute to CSS rules (#43)
- Fixed handling of CSS gradients (#45)
- Improved CSS string representation of gradients (#46)
- Exposed `IStyleCollection` for CSS info (#51)
- Fixed analysis issue with potential null selector (#52)
- Added support for the .NET Framework 4.6.1 target
- Added support for the .NET Framework 4.7.2 target

# 0.13.0

Released on Friday, September 6 2019.

- Added `Compute` extension for `ICssStyleDeclaration`
- Added `GetMatchingStyles` extension for `ICssRuleList`
- Added `MinifyStyleFormatter`
- Added `Prettify` and `Minify` extension methods
- Fixed border-style expansion order (#34)
- Fixed text-decoration expansion order (#35)
- Fixed missing whitespace in `GetInnerText()` (#32)

# 0.12.1

Released on Wednesday, May 15 2019.

- Binary version fix
- Fixed indexers are missing a `DomAccessorAttribute` (#30)
- Added `cssRules` alias: `rules` (#29)

# 0.12.0

Released on Sunday, May 12 2019.

- Reference latest AngleSharp
- Fixed empty value when removing properties (#14)
- Returns `null` in `GetStyle` if CSS not configured (#15)
- Added `pointer-events` and fixed border recombination (#16)
- Fixed `stroke-width` value without unit (#18)
- Fixed exception when not providing an `IRenderDevice` (#20)
- Fixed missing `CssStylingService.Default` in cascade (#21)
- Added extension helper `SetStyle` to modify all styles of many elements (#22)
- Fixed expansion of shorthand properties to longhand (#23)
- Opened CSSOM, e.g., declared `ICssFunctionValue` `public` (#24)
- Introduced special converter for the `src` declaration (#25)
- Fixed bug regarding CSS grid serialization (#27)
- Added `DefaultRenderDevice` implementation

# 0.10.1

Released on Monday, January 7 2019.

- Reference latest AngleSharp
- Updated reference to `System.Encoding.CodePages` (#13)

# 0.10.0

Released on Friday, January 4 2019.

- Initial release
