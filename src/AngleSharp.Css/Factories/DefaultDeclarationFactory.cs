#nullable disable
namespace AngleSharp.Css
{
    using AngleSharp.Css.Declarations;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;

    /// <summary>
    /// The default implementation for CSS declaration factory.
    /// </summary>
    public class DefaultDeclarationFactory : IDeclarationFactory
    {
        // a page defines a few thousand at most, the cap only guards against unbounded growth
        private const Int32 MaxCachedCustomProperties = 65536;

        private readonly ConcurrentDictionary<String, DeclarationInfo> _customProperties = new(StringComparer.Ordinal);

        private readonly Dictionary<String, DeclarationInfo> _declarations = new(StringComparer.OrdinalIgnoreCase)
        {
            {
                BookmarkLabelDeclaration.Name, new DeclarationInfo(
                    name: BookmarkLabelDeclaration.Name,
                    converter: BookmarkLabelDeclaration.Converter,
                    initialValue: BookmarkLabelDeclaration.InitialValue,
                    flags: BookmarkLabelDeclaration.Flags)
            },
            {
                BookmarkLevelDeclaration.Name, new DeclarationInfo(
                    name: BookmarkLevelDeclaration.Name,
                    converter: BookmarkLevelDeclaration.Converter,
                    initialValue: BookmarkLevelDeclaration.InitialValue,
                    flags: BookmarkLevelDeclaration.Flags)
            },
            {
                BookmarkStateDeclaration.Name, new DeclarationInfo(
                    name: BookmarkStateDeclaration.Name,
                    converter: BookmarkStateDeclaration.Converter,
                    initialValue: BookmarkStateDeclaration.InitialValue,
                    flags: BookmarkStateDeclaration.Flags)
            },
            {
                FootnoteDisplayDeclaration.Name, new DeclarationInfo(
                    name: FootnoteDisplayDeclaration.Name,
                    converter: FootnoteDisplayDeclaration.Converter,
                    initialValue: FootnoteDisplayDeclaration.InitialValue,
                    flags: FootnoteDisplayDeclaration.Flags)
            },
            {
                FootnotePolicyDeclaration.Name, new DeclarationInfo(
                    name: FootnotePolicyDeclaration.Name,
                    converter: FootnotePolicyDeclaration.Converter,
                    initialValue: FootnotePolicyDeclaration.InitialValue,
                    flags: FootnotePolicyDeclaration.Flags)
            },
            {
                RunningDeclaration.Name, new DeclarationInfo(
                    name: RunningDeclaration.Name,
                    converter: RunningDeclaration.Converter,
                    initialValue: RunningDeclaration.InitialValue,
                    flags: RunningDeclaration.Flags)
            },
            {
                PageDeclaration.Name, new DeclarationInfo(
                    name: PageDeclaration.Name,
                    converter: PageDeclaration.Converter,
                    initialValue: PageDeclaration.InitialValue,
                    flags: PageDeclaration.Flags)
            },
            {
                StringSetDeclaration.Name, new DeclarationInfo(
                    name: StringSetDeclaration.Name,
                    converter: StringSetDeclaration.Converter,
                    initialValue: StringSetDeclaration.InitialValue,
                    flags: StringSetDeclaration.Flags)
            },
            {
                CaptionSideDeclaration.Name, new DeclarationInfo(
                    name: CaptionSideDeclaration.Name,
                    converter: CaptionSideDeclaration.Converter,
                    initialValue: CaptionSideDeclaration.InitialValue,
                    flags: CaptionSideDeclaration.Flags)
            },
            {
                CursorDeclaration.Name, new DeclarationInfo(
                    name: CursorDeclaration.Name,
                    converter: CursorDeclaration.Converter,
                    initialValue: CursorDeclaration.InitialValue,
                    flags: CursorDeclaration.Flags)
            },
            {
                EmptyCellsDeclaration.Name, new DeclarationInfo(
                    name: EmptyCellsDeclaration.Name,
                    converter: EmptyCellsDeclaration.Converter,
                    initialValue: EmptyCellsDeclaration.InitialValue,
                    flags: EmptyCellsDeclaration.Flags)
            },
            {
                OrphansDeclaration.Name, new DeclarationInfo(
                    name: OrphansDeclaration.Name,
                    converter: OrphansDeclaration.Converter,
                    initialValue: OrphansDeclaration.InitialValue,
                    flags: OrphansDeclaration.Flags)
            },
            {
                QuotesDeclaration.Name, new DeclarationInfo(
                    name: QuotesDeclaration.Name,
                    converter: QuotesDeclaration.Converter,
                    initialValue: QuotesDeclaration.InitialValue,
                    flags: QuotesDeclaration.Flags)
            },
            {
                TableLayoutDeclaration.Name, new DeclarationInfo(
                    name: TableLayoutDeclaration.Name,
                    converter: TableLayoutDeclaration.Converter,
                    initialValue: TableLayoutDeclaration.InitialValue,
                    flags: TableLayoutDeclaration.Flags)
            },
            {
                TouchActionDeclaration.Name, new DeclarationInfo(
                    name: TouchActionDeclaration.Name,
                    converter: TouchActionDeclaration.Converter,
                    initialValue: TouchActionDeclaration.InitialValue,
                    flags: TouchActionDeclaration.Flags)
            },
            {
                UnicodeBidiDeclaration.Name, new DeclarationInfo(
                    name: UnicodeBidiDeclaration.Name,
                    converter: UnicodeBidiDeclaration.Converter,
                    initialValue: UnicodeBidiDeclaration.InitialValue,
                    flags: UnicodeBidiDeclaration.Flags)
            },
            {
                WidowsDeclaration.Name, new DeclarationInfo(
                    name: WidowsDeclaration.Name,
                    converter: WidowsDeclaration.Converter,
                    initialValue: WidowsDeclaration.InitialValue,
                    flags: WidowsDeclaration.Flags)
            },
            {
                ContentDeclaration.Name, new DeclarationInfo(
                    name: ContentDeclaration.Name,
                    converter: ContentDeclaration.Converter,
                    initialValue: ContentDeclaration.InitialValue,
                    flags: ContentDeclaration.Flags)
            },
            {
                ContainerDeclaration.Name, new DeclarationInfo(
                    name: ContainerDeclaration.Name,
                    converter: ContainerDeclaration.Converter,
                    initialValue: ContainerDeclaration.InitialValue,
                    flags: ContainerDeclaration.Flags,
                    longhands: ContainerDeclaration.Longhands)
            },
            {
                ContainerNameDeclaration.Name, new DeclarationInfo(
                    name: ContainerNameDeclaration.Name,
                    converter: ContainerNameDeclaration.Converter,
                    initialValue: ContainerNameDeclaration.InitialValue,
                    flags: ContainerNameDeclaration.Flags,
                    shorthands: ContainerNameDeclaration.Shorthands)
            },
            {
                ContainerTypeDeclaration.Name, new DeclarationInfo(
                    name: ContainerTypeDeclaration.Name,
                    converter: ContainerTypeDeclaration.Converter,
                    initialValue: ContainerTypeDeclaration.InitialValue,
                    flags: ContainerTypeDeclaration.Flags,
                    shorthands: ContainerTypeDeclaration.Shorthands)
            },
            {
                ContainDeclaration.Name, new DeclarationInfo(
                    name: ContainDeclaration.Name,
                    converter: ContainDeclaration.Converter,
                    initialValue: ContainDeclaration.InitialValue,
                    flags: ContainDeclaration.Flags)
            },
            {
                ContainIntrinsicSizeDeclaration.Name, new DeclarationInfo(
                    name: ContainIntrinsicSizeDeclaration.Name,
                    converter: ContainIntrinsicSizeDeclaration.Converter,
                    initialValue: ContainIntrinsicSizeDeclaration.InitialValue,
                    flags: ContainIntrinsicSizeDeclaration.Flags)
            },
            {
                ContainIntrinsicWidthDeclaration.Name, new DeclarationInfo(
                    name: ContainIntrinsicWidthDeclaration.Name,
                    converter: ContainIntrinsicWidthDeclaration.Converter,
                    initialValue: ContainIntrinsicWidthDeclaration.InitialValue,
                    flags: ContainIntrinsicWidthDeclaration.Flags)
            },
            {
                ContainIntrinsicHeightDeclaration.Name, new DeclarationInfo(
                    name: ContainIntrinsicHeightDeclaration.Name,
                    converter: ContainIntrinsicHeightDeclaration.Converter,
                    initialValue: ContainIntrinsicHeightDeclaration.InitialValue,
                    flags: ContainIntrinsicHeightDeclaration.Flags)
            },
            {
                ContainIntrinsicBlockSizeDeclaration.Name, new DeclarationInfo(
                    name: ContainIntrinsicBlockSizeDeclaration.Name,
                    converter: ContainIntrinsicBlockSizeDeclaration.Converter,
                    initialValue: ContainIntrinsicBlockSizeDeclaration.InitialValue,
                    flags: ContainIntrinsicBlockSizeDeclaration.Flags)
            },
            {
                ContainIntrinsicInlineSizeDeclaration.Name, new DeclarationInfo(
                    name: ContainIntrinsicInlineSizeDeclaration.Name,
                    converter: ContainIntrinsicInlineSizeDeclaration.Converter,
                    initialValue: ContainIntrinsicInlineSizeDeclaration.InitialValue,
                    flags: ContainIntrinsicInlineSizeDeclaration.Flags)
            },
            {
                ContentVisibilityDeclaration.Name, new DeclarationInfo(
                    name: ContentVisibilityDeclaration.Name,
                    converter: ContentVisibilityDeclaration.Converter,
                    initialValue: ContentVisibilityDeclaration.InitialValue,
                    flags: ContentVisibilityDeclaration.Flags)
            },
            {
                BoxDecorationBreakDeclaration.Name, new DeclarationInfo(
                    name: BoxDecorationBreakDeclaration.Name,
                    converter: BoxDecorationBreakDeclaration.Converter,
                    initialValue: BoxDecorationBreakDeclaration.InitialValue,
                    flags: BoxDecorationBreakDeclaration.Flags)
            },
            {
                BoxShadowDeclaration.Name, new DeclarationInfo(
                    name: BoxShadowDeclaration.Name,
                    converter: BoxShadowDeclaration.Converter,
                    initialValue: BoxShadowDeclaration.InitialValue,
                    flags: BoxShadowDeclaration.Flags)
            },
            {
                BoxSizingDeclaration.Name, new DeclarationInfo(
                    name: BoxSizingDeclaration.Name,
                    converter: BoxSizingDeclaration.Converter,
                    initialValue: BoxSizingDeclaration.InitialValue,
                    flags: BoxSizingDeclaration.Flags)
            },
            {
                ClearDeclaration.Name, new DeclarationInfo(
                    name: ClearDeclaration.Name,
                    converter: ClearDeclaration.Converter,
                    initialValue: ClearDeclaration.InitialValue,
                    flags: ClearDeclaration.Flags)
            },
            {
                AllDeclaration.Name, new DeclarationInfo(
                    name: AllDeclaration.Name,
                    converter: AllDeclaration.Converter,
                    initialValue: AllDeclaration.InitialValue,
                    flags: AllDeclaration.Flags)
            },
            {
                DisplayDeclaration.Name, new DeclarationInfo(
                    name: DisplayDeclaration.Name,
                    converter: DisplayDeclaration.Converter,
                    initialValue: DisplayDeclaration.InitialValue,
                    flags: DisplayDeclaration.Flags)
            },
            {
                FloatDeclaration.Name, new DeclarationInfo(
                    name: FloatDeclaration.Name,
                    converter: FloatDeclaration.Converter,
                    initialValue: FloatDeclaration.InitialValue,
                    flags: FloatDeclaration.Flags)
            },
            {
                ForcedColorAdjustDeclaration.Name, new DeclarationInfo(
                    name: ForcedColorAdjustDeclaration.Name,
                    converter: ForcedColorAdjustDeclaration.Converter,
                    initialValue: ForcedColorAdjustDeclaration.InitialValue,
                    flags: ForcedColorAdjustDeclaration.Flags)
            },
            {
                FilterDeclaration.Name, new DeclarationInfo(
                    name: FilterDeclaration.Name,
                    converter: FilterDeclaration.Converter,
                    initialValue: FilterDeclaration.InitialValue,
                    flags: FilterDeclaration.Flags)
            },
            {
                OverflowDeclaration.Name, new DeclarationInfo(
                    name: OverflowDeclaration.Name,
                    converter: OverflowDeclaration.Converter,
                    initialValue: OverflowDeclaration.InitialValue,
                    flags: OverflowDeclaration.Flags,
                    longhands: OverflowDeclaration.Longhands)
            },
            {
                OverflowXDeclaration.Name, new DeclarationInfo(
                    name: OverflowXDeclaration.Name,
                    converter: OverflowXDeclaration.Converter,
                    initialValue: OverflowXDeclaration.InitialValue,
                    flags: OverflowXDeclaration.Flags,
                    shorthands: OverflowXDeclaration.Shorthands)
            },
            {
                OverflowYDeclaration.Name, new DeclarationInfo(
                    name: OverflowYDeclaration.Name,
                    converter: OverflowYDeclaration.Converter,
                    initialValue: OverflowYDeclaration.InitialValue,
                    flags: OverflowYDeclaration.Flags,
                    shorthands: OverflowYDeclaration.Shorthands)
            },
            {
                PositionDeclaration.Name, new DeclarationInfo(
                    name: PositionDeclaration.Name,
                    converter: PositionDeclaration.Converter,
                    initialValue: PositionDeclaration.InitialValue,
                    flags: PositionDeclaration.Flags)
            },
            {
                PositionAnchorDeclaration.Name, new DeclarationInfo(
                    name: PositionAnchorDeclaration.Name,
                    converter: PositionAnchorDeclaration.Converter,
                    initialValue: PositionAnchorDeclaration.InitialValue,
                    flags: PositionAnchorDeclaration.Flags)
            },
            {
                PositionAreaDeclaration.Name, new DeclarationInfo(
                    name: PositionAreaDeclaration.Name,
                    converter: PositionAreaDeclaration.Converter,
                    initialValue: PositionAreaDeclaration.InitialValue,
                    flags: PositionAreaDeclaration.Flags)
            },
            {
                PositionTryFallbacksDeclaration.Name, new DeclarationInfo(
                    name: PositionTryFallbacksDeclaration.Name,
                    converter: PositionTryFallbacksDeclaration.Converter,
                    initialValue: PositionTryFallbacksDeclaration.InitialValue,
                    flags: PositionTryFallbacksDeclaration.Flags)
            },
            {
                PositionTryOrderDeclaration.Name, new DeclarationInfo(
                    name: PositionTryOrderDeclaration.Name,
                    converter: PositionTryOrderDeclaration.Converter,
                    initialValue: PositionTryOrderDeclaration.InitialValue,
                    flags: PositionTryOrderDeclaration.Flags)
            },
            {
                PositionVisibilityDeclaration.Name, new DeclarationInfo(
                    name: PositionVisibilityDeclaration.Name,
                    converter: PositionVisibilityDeclaration.Converter,
                    initialValue: PositionVisibilityDeclaration.InitialValue,
                    flags: PositionVisibilityDeclaration.Flags)
            },
            {
                PrintColorAdjustDeclaration.Name, new DeclarationInfo(
                    name: PrintColorAdjustDeclaration.Name,
                    converter: PrintColorAdjustDeclaration.Converter,
                    initialValue: PrintColorAdjustDeclaration.InitialValue,
                    flags: PrintColorAdjustDeclaration.Flags)
            },
            {
                WillChangeDeclaration.Name, new DeclarationInfo(
                    name: WillChangeDeclaration.Name,
                    converter: WillChangeDeclaration.Converter,
                    initialValue: WillChangeDeclaration.InitialValue,
                    flags: WillChangeDeclaration.Flags)
            },
            {
                ZIndexDeclaration.Name, new DeclarationInfo(
                    name: ZIndexDeclaration.Name,
                    converter: ZIndexDeclaration.Converter,
                    initialValue: ZIndexDeclaration.InitialValue,
                    flags: ZIndexDeclaration.Flags)
            },
            {
                CounterResetDeclaration.Name, new DeclarationInfo(
                    name: CounterResetDeclaration.Name,
                    converter: CounterResetDeclaration.Converter,
                    initialValue: CounterResetDeclaration.InitialValue,
                    flags: CounterResetDeclaration.Flags)
            },
            {
                CounterIncrementDeclaration.Name, new DeclarationInfo(
                    name: CounterIncrementDeclaration.Name,
                    converter: CounterIncrementDeclaration.Converter,
                    initialValue: CounterIncrementDeclaration.InitialValue,
                    flags: CounterIncrementDeclaration.Flags)
            },
            {
                CounterSetDeclaration.Name, new DeclarationInfo(
                    name: CounterSetDeclaration.Name,
                    converter: CounterSetDeclaration.Converter,
                    initialValue: CounterSetDeclaration.InitialValue,
                    flags: CounterSetDeclaration.Flags)
            },
            {
                ObjectFitDeclaration.Name, new DeclarationInfo(
                    name: ObjectFitDeclaration.Name,
                    converter: ObjectFitDeclaration.Converter,
                    initialValue: ObjectFitDeclaration.InitialValue,
                    flags: ObjectFitDeclaration.Flags)
            },
            {
                ObjectPositionDeclaration.Name, new DeclarationInfo(
                    name: ObjectPositionDeclaration.Name,
                    converter: ObjectPositionDeclaration.Converter,
                    initialValue: ObjectPositionDeclaration.InitialValue,
                    flags: ObjectPositionDeclaration.Flags)
            },
            {
                StrokeDasharrayDeclaration.Name, new DeclarationInfo(
                    name: StrokeDasharrayDeclaration.Name,
                    converter: StrokeDasharrayDeclaration.Converter,
                    initialValue: StrokeDasharrayDeclaration.InitialValue,
                    flags: StrokeDasharrayDeclaration.Flags)
            },
            {
                StrokeDashoffsetDeclaration.Name, new DeclarationInfo(
                    name: StrokeDashoffsetDeclaration.Name,
                    converter: StrokeDashoffsetDeclaration.Converter,
                    initialValue: StrokeDashoffsetDeclaration.InitialValue,
                    flags: StrokeDashoffsetDeclaration.Flags)
            },
            {
                StrokeLinecapDeclaration.Name, new DeclarationInfo(
                    name: StrokeLinecapDeclaration.Name,
                    converter: StrokeLinecapDeclaration.Converter,
                    initialValue: StrokeLinecapDeclaration.InitialValue,
                    flags: StrokeLinecapDeclaration.Flags)
            },
            {
                StrokeLinejoinDeclaration.Name, new DeclarationInfo(
                    name: StrokeLinejoinDeclaration.Name,
                    converter: StrokeLinejoinDeclaration.Converter,
                    initialValue: StrokeLinejoinDeclaration.InitialValue,
                    flags: StrokeLinejoinDeclaration.Flags)
            },
            {
                StrokeMiterlimitDeclaration.Name, new DeclarationInfo(
                    name: StrokeMiterlimitDeclaration.Name,
                    converter: StrokeMiterlimitDeclaration.Converter,
                    initialValue: StrokeMiterlimitDeclaration.InitialValue,
                    flags: StrokeMiterlimitDeclaration.Flags)
            },
            {
                StrokeOpacityDeclaration.Name, new DeclarationInfo(
                    name: StrokeOpacityDeclaration.Name,
                    converter: StrokeOpacityDeclaration.Converter,
                    initialValue: StrokeOpacityDeclaration.InitialValue,
                    flags: StrokeOpacityDeclaration.Flags)
            },
            {
                StrokeDeclaration.Name, new DeclarationInfo(
                    name: StrokeDeclaration.Name,
                    converter: StrokeDeclaration.Converter,
                    initialValue: StrokeDeclaration.InitialValue,
                    flags: StrokeDeclaration.Flags)
            },
            {
                StrokeWidthDeclaration.Name, new DeclarationInfo(
                    name: StrokeWidthDeclaration.Name,
                    converter: StrokeWidthDeclaration.Converter,
                    initialValue: StrokeWidthDeclaration.InitialValue,
                    flags: StrokeWidthDeclaration.Flags)
            },
            {
                DirectionDeclaration.Name, new DeclarationInfo(
                    name: DirectionDeclaration.Name,
                    converter: DirectionDeclaration.Converter,
                    initialValue: DirectionDeclaration.InitialValue,
                    flags: DirectionDeclaration.Flags)
            },
            {
                OverflowWrapDeclaration.Name, new DeclarationInfo(
                    name: OverflowWrapDeclaration.Name,
                    converter: OverflowWrapDeclaration.Converter,
                    initialValue: OverflowWrapDeclaration.InitialValue,
                    flags: OverflowWrapDeclaration.Flags)
            },
            {
                TextOverflowDeclaration.Name, new DeclarationInfo(
                    name: TextOverflowDeclaration.Name,
                    converter: TextOverflowDeclaration.Converter,
                    initialValue: TextOverflowDeclaration.InitialValue,
                    flags: TextOverflowDeclaration.Flags)
            },
            {
                TextOrientationDeclaration.Name, new DeclarationInfo(
                    name: TextOrientationDeclaration.Name,
                    converter: TextOrientationDeclaration.Converter,
                    initialValue: TextOrientationDeclaration.InitialValue,
                    flags: TextOrientationDeclaration.Flags)
            },
            {
                WritingModeDeclaration.Name, new DeclarationInfo(
                    name: WritingModeDeclaration.Name,
                    converter: WritingModeDeclaration.Converter,
                    initialValue: WritingModeDeclaration.InitialValue,
                    flags: WritingModeDeclaration.Flags)
            },
            {
                ClipPathDeclaration.Name, new DeclarationInfo(
                    name: ClipPathDeclaration.Name,
                    converter: ClipPathDeclaration.Converter,
                    initialValue: ClipPathDeclaration.InitialValue,
                    flags: ClipPathDeclaration.Flags)
            },
            {
                MaskDeclaration.Name, new DeclarationInfo(
                    name: MaskDeclaration.Name,
                    converter: MaskDeclaration.Converter,
                    initialValue: MaskDeclaration.InitialValue,
                    flags: MaskDeclaration.Flags)
            },
            {
                FillRuleDeclaration.Name, new DeclarationInfo(
                    name: FillRuleDeclaration.Name,
                    converter: FillRuleDeclaration.Converter,
                    initialValue: FillRuleDeclaration.InitialValue,
                    flags: FillRuleDeclaration.Flags)
            },
            {
                FillOpacityDeclaration.Name, new DeclarationInfo(
                    name: FillOpacityDeclaration.Name,
                    converter: FillOpacityDeclaration.Converter,
                    initialValue: FillOpacityDeclaration.InitialValue,
                    flags: FillOpacityDeclaration.Flags)
            },
            {
                ClipRuleDeclaration.Name, new DeclarationInfo(
                    name: ClipRuleDeclaration.Name,
                    converter: ClipRuleDeclaration.Converter,
                    initialValue: ClipRuleDeclaration.InitialValue,
                    flags: ClipRuleDeclaration.Flags)
            },
            {
                MarkerStartDeclaration.Name, new DeclarationInfo(
                    name: MarkerStartDeclaration.Name,
                    converter: MarkerStartDeclaration.Converter,
                    initialValue: MarkerStartDeclaration.InitialValue,
                    flags: MarkerStartDeclaration.Flags)
            },
            {
                MarkerMidDeclaration.Name, new DeclarationInfo(
                    name: MarkerMidDeclaration.Name,
                    converter: MarkerMidDeclaration.Converter,
                    initialValue: MarkerMidDeclaration.InitialValue,
                    flags: MarkerMidDeclaration.Flags)
            },
            {
                MarkerEndDeclaration.Name, new DeclarationInfo(
                    name: MarkerEndDeclaration.Name,
                    converter: MarkerEndDeclaration.Converter,
                    initialValue: MarkerEndDeclaration.InitialValue,
                    flags: MarkerEndDeclaration.Flags)
            },
            {
                TextUnderlinePositionDeclaration.Name, new DeclarationInfo(
                    name: TextUnderlinePositionDeclaration.Name,
                    converter: TextUnderlinePositionDeclaration.Converter,
                    initialValue: TextUnderlinePositionDeclaration.InitialValue,
                    flags: TextUnderlinePositionDeclaration.Flags)
            },
            {
                BaselineShiftDeclaration.Name, new DeclarationInfo(
                    name: BaselineShiftDeclaration.Name,
                    converter: BaselineShiftDeclaration.Converter,
                    initialValue: BaselineShiftDeclaration.InitialValue,
                    flags: BaselineShiftDeclaration.Flags)
            },
            {
                DominantBaselineDeclaration.Name, new DeclarationInfo(
                    name: DominantBaselineDeclaration.Name,
                    converter: DominantBaselineDeclaration.Converter,
                    initialValue: DominantBaselineDeclaration.InitialValue,
                    flags: DominantBaselineDeclaration.Flags)
            },
            {
                AlignmentBaselineDeclaration.Name, new DeclarationInfo(
                    name: AlignmentBaselineDeclaration.Name,
                    converter: AlignmentBaselineDeclaration.Converter,
                    initialValue: AlignmentBaselineDeclaration.InitialValue,
                    flags: AlignmentBaselineDeclaration.Flags)
            },
            {
                ColorInterpolationFiltersDeclaration.Name, new DeclarationInfo(
                    name: ColorInterpolationFiltersDeclaration.Name,
                    converter: ColorInterpolationFiltersDeclaration.Converter,
                    initialValue: ColorInterpolationFiltersDeclaration.InitialValue,
                    flags: ColorInterpolationFiltersDeclaration.Flags)
            },
            {
                WordWrapDeclaration.Name, new DeclarationInfo(
                    name: WordWrapDeclaration.Name,
                    converter: WordWrapDeclaration.Converter,
                    initialValue: WordWrapDeclaration.InitialValue,
                    flags: WordWrapDeclaration.Flags)
            },
            {
                PerspectiveOriginDeclaration.Name, new DeclarationInfo(
                    name: PerspectiveOriginDeclaration.Name,
                    converter: PerspectiveOriginDeclaration.Converter,
                    initialValue: PerspectiveOriginDeclaration.InitialValue,
                    flags: PerspectiveOriginDeclaration.Flags)
            },
            {
                PerspectiveDeclaration.Name, new DeclarationInfo(
                    name: PerspectiveDeclaration.Name,
                    converter: PerspectiveDeclaration.Converter,
                    initialValue: PerspectiveDeclaration.InitialValue,
                    flags: PerspectiveDeclaration.Flags)
            },
            {
                BackfaceVisibilityDeclaration.Name, new DeclarationInfo(
                    name: BackfaceVisibilityDeclaration.Name,
                    converter: BackfaceVisibilityDeclaration.Converter,
                    initialValue: BackfaceVisibilityDeclaration.InitialValue,
                    flags: BackfaceVisibilityDeclaration.Flags)
            },
            {
                ClipDeclaration.Name, new DeclarationInfo(
                    name: ClipDeclaration.Name,
                    converter: ClipDeclaration.Converter,
                    initialValue: ClipDeclaration.InitialValue,
                    flags: ClipDeclaration.Flags)
            },
            {
                OpacityDeclaration.Name, new DeclarationInfo(
                    name: OpacityDeclaration.Name,
                    converter: OpacityDeclaration.Converter,
                    initialValue: OpacityDeclaration.InitialValue,
                    flags: OpacityDeclaration.Flags)
            },
            {
                VisibilityDeclaration.Name, new DeclarationInfo(
                    name: VisibilityDeclaration.Name,
                    converter: VisibilityDeclaration.Converter,
                    initialValue: VisibilityDeclaration.InitialValue,
                    flags: VisibilityDeclaration.Flags)
            },
            {
                BottomDeclaration.Name, new DeclarationInfo(
                    name: BottomDeclaration.Name,
                    converter: BottomDeclaration.Converter,
                    initialValue: BottomDeclaration.InitialValue,
                    flags: BottomDeclaration.Flags)
            },
            {
                HeightDeclaration.Name, new DeclarationInfo(
                    name: HeightDeclaration.Name,
                    converter: HeightDeclaration.Converter,
                    initialValue: HeightDeclaration.InitialValue,
                    flags: HeightDeclaration.Flags)
            },
            {
                LeftDeclaration.Name, new DeclarationInfo(
                    name: LeftDeclaration.Name,
                    converter: LeftDeclaration.Converter,
                    initialValue: LeftDeclaration.InitialValue,
                    flags: LeftDeclaration.Flags)
            },
            {
                MaxHeightDeclaration.Name, new DeclarationInfo(
                    name: MaxHeightDeclaration.Name,
                    converter: MaxHeightDeclaration.Converter,
                    initialValue: MaxHeightDeclaration.InitialValue,
                    flags: MaxHeightDeclaration.Flags)
            },
            {
                MaxWidthDeclaration.Name, new DeclarationInfo(
                    name: MaxWidthDeclaration.Name,
                    converter: MaxWidthDeclaration.Converter,
                    initialValue: MaxWidthDeclaration.InitialValue,
                    flags: MaxWidthDeclaration.Flags)
            },
            {
                MinHeightDeclaration.Name, new DeclarationInfo(
                    name: MinHeightDeclaration.Name,
                    converter: MinHeightDeclaration.Converter,
                    initialValue: MinHeightDeclaration.InitialValue,
                    flags: MinHeightDeclaration.Flags)
            },
            {
                MinWidthDeclaration.Name, new DeclarationInfo(
                    name: MinWidthDeclaration.Name,
                    converter: MinWidthDeclaration.Converter,
                    initialValue: MinWidthDeclaration.InitialValue,
                    flags: MinWidthDeclaration.Flags)
            },
            {
                AspectRatioDeclaration.Name, new DeclarationInfo(
                    name: AspectRatioDeclaration.Name,
                    converter: AspectRatioDeclaration.Converter,
                    initialValue: AspectRatioDeclaration.InitialValue,
                    flags: AspectRatioDeclaration.Flags)
            },
            {
                AnchorNameDeclaration.Name, new DeclarationInfo(
                    name: AnchorNameDeclaration.Name,
                    converter: AnchorNameDeclaration.Converter,
                    initialValue: AnchorNameDeclaration.InitialValue,
                    flags: AnchorNameDeclaration.Flags)
            },
            {
                AnchorScopeDeclaration.Name, new DeclarationInfo(
                    name: AnchorScopeDeclaration.Name,
                    converter: AnchorScopeDeclaration.Converter,
                    initialValue: AnchorScopeDeclaration.InitialValue,
                    flags: AnchorScopeDeclaration.Flags)
            },
            {
                BlockSizeDeclaration.Name, new DeclarationInfo(
                    name: BlockSizeDeclaration.Name,
                    converter: BlockSizeDeclaration.Converter,
                    initialValue: BlockSizeDeclaration.InitialValue,
                    flags: BlockSizeDeclaration.Flags)
            },
            {
                InlineSizeDeclaration.Name, new DeclarationInfo(
                    name: InlineSizeDeclaration.Name,
                    converter: InlineSizeDeclaration.Converter,
                    initialValue: InlineSizeDeclaration.InitialValue,
                    flags: InlineSizeDeclaration.Flags)
            },
            {
                MinBlockSizeDeclaration.Name, new DeclarationInfo(
                    name: MinBlockSizeDeclaration.Name,
                    converter: MinBlockSizeDeclaration.Converter,
                    initialValue: MinBlockSizeDeclaration.InitialValue,
                    flags: MinBlockSizeDeclaration.Flags)
            },
            {
                MaxBlockSizeDeclaration.Name, new DeclarationInfo(
                    name: MaxBlockSizeDeclaration.Name,
                    converter: MaxBlockSizeDeclaration.Converter,
                    initialValue: MaxBlockSizeDeclaration.InitialValue,
                    flags: MaxBlockSizeDeclaration.Flags)
            },
            {
                MinInlineSizeDeclaration.Name, new DeclarationInfo(
                    name: MinInlineSizeDeclaration.Name,
                    converter: MinInlineSizeDeclaration.Converter,
                    initialValue: MinInlineSizeDeclaration.InitialValue,
                    flags: MinInlineSizeDeclaration.Flags)
            },
            {
                MaxInlineSizeDeclaration.Name, new DeclarationInfo(
                    name: MaxInlineSizeDeclaration.Name,
                    converter: MaxInlineSizeDeclaration.Converter,
                    initialValue: MaxInlineSizeDeclaration.InitialValue,
                    flags: MaxInlineSizeDeclaration.Flags)
            },
            {
                OverflowClipMarginDeclaration.Name, new DeclarationInfo(
                    name: OverflowClipMarginDeclaration.Name,
                    converter: OverflowClipMarginDeclaration.Converter,
                    initialValue: OverflowClipMarginDeclaration.InitialValue,
                    flags: OverflowClipMarginDeclaration.Flags)
            },
            {
                OverflowAnchorDeclaration.Name, new DeclarationInfo(
                    name: OverflowAnchorDeclaration.Name,
                    converter: OverflowAnchorDeclaration.Converter,
                    initialValue: OverflowAnchorDeclaration.InitialValue,
                    flags: OverflowAnchorDeclaration.Flags)
            },
            {
                RightDeclaration.Name, new DeclarationInfo(
                    name: RightDeclaration.Name,
                    converter: RightDeclaration.Converter,
                    initialValue: RightDeclaration.InitialValue,
                    flags: RightDeclaration.Flags)
            },
            {
                TopDeclaration.Name, new DeclarationInfo(
                    name: TopDeclaration.Name,
                    converter: TopDeclaration.Converter,
                    initialValue: TopDeclaration.InitialValue,
                    flags: TopDeclaration.Flags)
            },
            {
                WidthDeclaration.Name, new DeclarationInfo(
                    name: WidthDeclaration.Name,
                    converter: WidthDeclaration.Converter,
                    initialValue: WidthDeclaration.InitialValue,
                    flags: WidthDeclaration.Flags)
            },
            {
                ColorDeclaration.Name, new DeclarationInfo(
                    name: ColorDeclaration.Name,
                    converter: ColorDeclaration.Converter,
                    initialValue: ColorDeclaration.InitialValue,
                    flags: ColorDeclaration.Flags)
            },
            {
                CaretColorDeclaration.Name, new DeclarationInfo(
                    name: CaretColorDeclaration.Name,
                    converter: CaretColorDeclaration.Converter,
                    initialValue: CaretColorDeclaration.InitialValue,
                    flags: CaretColorDeclaration.Flags)
            },
            {
                ColorSchemeDeclaration.Name, new DeclarationInfo(
                    name: ColorSchemeDeclaration.Name,
                    converter: ColorSchemeDeclaration.Converter,
                    initialValue: ColorSchemeDeclaration.InitialValue,
                    flags: ColorSchemeDeclaration.Flags)
            },
            {
                WordSpacingDeclaration.Name, new DeclarationInfo(
                    name: WordSpacingDeclaration.Name,
                    converter: WordSpacingDeclaration.Converter,
                    initialValue: WordSpacingDeclaration.InitialValue,
                    flags: WordSpacingDeclaration.Flags)
            },
            {
                LineHeightDeclaration.Name, new DeclarationInfo(
                    name: LineHeightDeclaration.Name,
                    converter: LineHeightDeclaration.Converter,
                    initialValue: LineHeightDeclaration.InitialValue,
                    flags: LineHeightDeclaration.Flags,
                    shorthands: LineHeightDeclaration.Shorthands)
            },
            {
                LetterSpacingDeclaration.Name, new DeclarationInfo(
                    name: LetterSpacingDeclaration.Name,
                    converter: LetterSpacingDeclaration.Converter,
                    initialValue: LetterSpacingDeclaration.InitialValue,
                    flags: LetterSpacingDeclaration.Flags)
            },
            {
                FontSizeAdjustDeclaration.Name, new DeclarationInfo(
                    name: FontSizeAdjustDeclaration.Name,
                    converter: FontSizeAdjustDeclaration.Converter,
                    initialValue: FontSizeAdjustDeclaration.InitialValue,
                    flags: FontSizeAdjustDeclaration.Flags)
            },
            {
                BreakAfterDeclaration.Name, new DeclarationInfo(
                    name: BreakAfterDeclaration.Name,
                    converter: BreakAfterDeclaration.Converter,
                    initialValue: BreakAfterDeclaration.InitialValue,
                    flags: BreakAfterDeclaration.Flags)
            },
            {
                BreakBeforeDeclaration.Name, new DeclarationInfo(
                    name: BreakBeforeDeclaration.Name,
                    converter: BreakBeforeDeclaration.Converter,
                    initialValue: BreakBeforeDeclaration.InitialValue,
                    flags: BreakBeforeDeclaration.Flags)
            },
            {
                BreakInsideDeclaration.Name, new DeclarationInfo(
                    name: BreakInsideDeclaration.Name,
                    converter: BreakInsideDeclaration.Converter,
                    initialValue: BreakInsideDeclaration.InitialValue,
                    flags: BreakInsideDeclaration.Flags)
            },
            {
                PageBreakAfterDeclaration.Name, new DeclarationInfo(
                    name: PageBreakAfterDeclaration.Name,
                    converter: PageBreakAfterDeclaration.Converter,
                    initialValue: PageBreakAfterDeclaration.InitialValue,
                    flags: PageBreakAfterDeclaration.Flags)
            },
            {
                PageBreakBeforeDeclaration.Name, new DeclarationInfo(
                    name: PageBreakBeforeDeclaration.Name,
                    converter: PageBreakBeforeDeclaration.Converter,
                    initialValue: PageBreakBeforeDeclaration.InitialValue,
                    flags: PageBreakBeforeDeclaration.Flags)
            },
            {
                PageBreakInsideDeclaration.Name, new DeclarationInfo(
                    name: PageBreakInsideDeclaration.Name,
                    converter: PageBreakInsideDeclaration.Converter,
                    initialValue: PageBreakInsideDeclaration.InitialValue,
                    flags: PageBreakInsideDeclaration.Flags)
            },
            {
                TransformOriginDeclaration.Name, new DeclarationInfo(
                    name: TransformOriginDeclaration.Name,
                    converter: TransformOriginDeclaration.Converter,
                    initialValue: TransformOriginDeclaration.InitialValue,
                    flags: TransformOriginDeclaration.Flags)
            },
            {
                TransformDeclaration.Name, new DeclarationInfo(
                    name: TransformDeclaration.Name,
                    converter: TransformDeclaration.Converter,
                    initialValue: TransformDeclaration.InitialValue,
                    flags: TransformDeclaration.Flags)
            },
            {
                TransformStyleDeclaration.Name, new DeclarationInfo(
                    name: TransformStyleDeclaration.Name,
                    converter: TransformStyleDeclaration.Converter,
                    initialValue: TransformStyleDeclaration.InitialValue,
                    flags: TransformStyleDeclaration.Flags)
            },
            {
                TranslateDeclaration.Name, new DeclarationInfo(
                    name: TranslateDeclaration.Name,
                    converter: TranslateDeclaration.Converter,
                    initialValue: TranslateDeclaration.InitialValue,
                    flags: TranslateDeclaration.Flags)
            },
            {
                ColumnCountDeclaration.Name, new DeclarationInfo(
                    name: ColumnCountDeclaration.Name,
                    converter: ColumnCountDeclaration.Converter,
                    initialValue: ColumnCountDeclaration.InitialValue,
                    flags: ColumnCountDeclaration.Flags,
                    shorthands: ColumnCountDeclaration.Shorthands)
            },
            {
                ColumnFillDeclaration.Name, new DeclarationInfo(
                    name: ColumnFillDeclaration.Name,
                    converter: ColumnFillDeclaration.Converter,
                    initialValue: ColumnFillDeclaration.InitialValue,
                    flags: ColumnFillDeclaration.Flags)
            },
            {
                ColumnGapDeclaration.Name, new DeclarationInfo(
                    name: ColumnGapDeclaration.Name,
                    converter: ColumnGapDeclaration.Converter,
                    initialValue: ColumnGapDeclaration.InitialValue,
                    shorthands: ColumnGapDeclaration.Shorthands,
                    flags: ColumnGapDeclaration.Flags)
            },
            {
                RowGapDeclaration.Name, new DeclarationInfo(
                    name: RowGapDeclaration.Name,
                    converter: RowGapDeclaration.Converter,
                    initialValue: RowGapDeclaration.InitialValue,
                    shorthands: RowGapDeclaration.Shorthands,
                    flags: RowGapDeclaration.Flags)
            },
            {
                GapDeclaration.Name, new DeclarationInfo(
                    name: GapDeclaration.Name,
                    converter: GapDeclaration.Converter,
                    initialValue: GapDeclaration.InitialValue,
                    longhands: GapDeclaration.Longhands,
                    flags: GapDeclaration.Flags)
            },
            {
                ColumnSpanDeclaration.Name, new DeclarationInfo(
                    name: ColumnSpanDeclaration.Name,
                    converter: ColumnSpanDeclaration.Converter,
                    initialValue: ColumnSpanDeclaration.InitialValue,
                    flags: ColumnSpanDeclaration.Flags)
            },
            {
                ColumnWidthDeclaration.Name, new DeclarationInfo(
                    name: ColumnWidthDeclaration.Name,
                    converter: ColumnWidthDeclaration.Converter,
                    initialValue: ColumnWidthDeclaration.InitialValue,
                    flags: ColumnWidthDeclaration.Flags,
                    shorthands: ColumnWidthDeclaration.Shorthands)
            },
            {
                BorderCollapseDeclaration.Name, new DeclarationInfo(
                    name: BorderCollapseDeclaration.Name,
                    converter: BorderCollapseDeclaration.Converter,
                    initialValue: BorderCollapseDeclaration.InitialValue,
                    flags: BorderCollapseDeclaration.Flags)
            },
            {
                BorderSpacingDeclaration.Name, new DeclarationInfo(
                    name: BorderSpacingDeclaration.Name,
                    converter: BorderSpacingDeclaration.Converter,
                    initialValue: BorderSpacingDeclaration.InitialValue,
                    flags: BorderSpacingDeclaration.Flags)
            },
            {
                WordBreakDeclaration.Name, new DeclarationInfo(
                    name: WordBreakDeclaration.Name,
                    converter: WordBreakDeclaration.Converter,
                    initialValue: WordBreakDeclaration.InitialValue,
                    flags: WordBreakDeclaration.Flags)
            },
            {
                WhiteSpaceDeclaration.Name, new DeclarationInfo(
                    name: WhiteSpaceDeclaration.Name,
                    converter: WhiteSpaceDeclaration.Converter,
                    initialValue: WhiteSpaceDeclaration.InitialValue,
                    flags: WhiteSpaceDeclaration.Flags)
            },
            {
                VerticalAlignDeclaration.Name, new DeclarationInfo(
                    name: VerticalAlignDeclaration.Name,
                    converter: VerticalAlignDeclaration.Converter,
                    initialValue: VerticalAlignDeclaration.InitialValue,
                    flags: VerticalAlignDeclaration.Flags)
            },
            {
                TextShadowDeclaration.Name, new DeclarationInfo(
                    name: TextShadowDeclaration.Name,
                    converter: TextShadowDeclaration.Converter,
                    initialValue: TextShadowDeclaration.InitialValue,
                    flags: TextShadowDeclaration.Flags)
            },
            {
                TextJustifyDeclaration.Name, new DeclarationInfo(
                    name: TextJustifyDeclaration.Name,
                    converter: TextJustifyDeclaration.Converter,
                    initialValue: TextJustifyDeclaration.InitialValue,
                    flags: TextJustifyDeclaration.Flags)
            },
            {
                TextIndentDeclaration.Name, new DeclarationInfo(
                    name: TextIndentDeclaration.Name,
                    converter: TextIndentDeclaration.Converter,
                    initialValue: TextIndentDeclaration.InitialValue,
                    flags: TextIndentDeclaration.Flags)
            },
            {
                TextAnchorDeclaration.Name, new DeclarationInfo(
                    name: TextAnchorDeclaration.Name,
                    converter: TextAnchorDeclaration.Converter,
                    initialValue: TextAnchorDeclaration.InitialValue,
                    flags: TextAnchorDeclaration.Flags)
            },
            {
                TextAlignDeclaration.Name, new DeclarationInfo(
                    name: TextAlignDeclaration.Name,
                    converter: TextAlignDeclaration.Converter,
                    initialValue: TextAlignDeclaration.InitialValue,
                    flags: TextAlignDeclaration.Flags)
            },
            {
                TextAlignLastDeclaration.Name, new DeclarationInfo(
                    name: TextAlignLastDeclaration.Name,
                    converter: TextAlignLastDeclaration.Converter,
                    initialValue: TextAlignLastDeclaration.InitialValue,
                    flags: TextAlignLastDeclaration.Flags)
            },
            {
                TextTransformDeclaration.Name, new DeclarationInfo(
                    name: TextTransformDeclaration.Name,
                    converter: TextTransformDeclaration.Converter,
                    initialValue: TextTransformDeclaration.InitialValue,
                    flags: TextTransformDeclaration.Flags)
            },
            {
                ListStyleImageDeclaration.Name, new DeclarationInfo(
                    name: ListStyleImageDeclaration.Name,
                    converter: ListStyleImageDeclaration.Converter,
                    initialValue: ListStyleImageDeclaration.InitialValue,
                    flags: ListStyleImageDeclaration.Flags,
                    shorthands: ListStyleImageDeclaration.Shorthands)
            },
            {
                ListStylePositionDeclaration.Name, new DeclarationInfo(
                    name: ListStylePositionDeclaration.Name,
                    converter: ListStylePositionDeclaration.Converter,
                    initialValue: ListStylePositionDeclaration.InitialValue,
                    flags: ListStylePositionDeclaration.Flags,
                    shorthands: ListStylePositionDeclaration.Shorthands)
            },
            {
                ListStyleTypeDeclaration.Name, new DeclarationInfo(
                    name: ListStyleTypeDeclaration.Name,
                    converter: ListStyleTypeDeclaration.Converter,
                    initialValue: ListStyleTypeDeclaration.InitialValue,
                    flags: ListStyleTypeDeclaration.Flags,
                    shorthands: ListStyleTypeDeclaration.Shorthands)
            },
            {
                FontFamilyDeclaration.Name, new DeclarationInfo(
                    name: FontFamilyDeclaration.Name,
                    converter: FontFamilyDeclaration.Converter,
                    initialValue: FontFamilyDeclaration.InitialValue,
                    flags: FontFamilyDeclaration.Flags,
                    shorthands: FontFamilyDeclaration.Shorthands)
            },
            {
                FontSizeDeclaration.Name, new DeclarationInfo(
                    name: FontSizeDeclaration.Name,
                    converter: FontSizeDeclaration.Converter,
                    initialValue: FontSizeDeclaration.InitialValue,
                    flags: FontSizeDeclaration.Flags,
                    shorthands: FontSizeDeclaration.Shorthands)
            },
            {
                FontStyleDeclaration.Name, new DeclarationInfo(
                    name: FontStyleDeclaration.Name,
                    converter: FontStyleDeclaration.Converter,
                    initialValue: FontStyleDeclaration.InitialValue,
                    flags: FontStyleDeclaration.Flags,
                    shorthands: FontStyleDeclaration.Shorthands)
            },
            {
                FontStretchDeclaration.Name, new DeclarationInfo(
                    name: FontStretchDeclaration.Name,
                    converter: FontStretchDeclaration.Converter,
                    initialValue: FontStretchDeclaration.InitialValue,
                    flags: FontStretchDeclaration.Flags)
            },
            {
                FontVariantDeclaration.Name, new DeclarationInfo(
                    name: FontVariantDeclaration.Name,
                    converter: FontVariantDeclaration.Converter,
                    initialValue: FontVariantDeclaration.InitialValue,
                    flags: FontVariantDeclaration.Flags,
                    shorthands: FontVariantDeclaration.Shorthands,
                    longhands: FontVariantDeclaration.Longhands)
            },
            {
                FontVariantCapsDeclaration.Name, new DeclarationInfo(
                    name: FontVariantCapsDeclaration.Name,
                    converter: FontVariantCapsDeclaration.Converter,
                    initialValue: FontVariantCapsDeclaration.InitialValue,
                    flags: FontVariantCapsDeclaration.Flags,
                    shorthands: FontVariantCapsDeclaration.Shorthands)
            },
            {
                FontVariantNumericDeclaration.Name, new DeclarationInfo(
                    name: FontVariantNumericDeclaration.Name,
                    converter: FontVariantNumericDeclaration.Converter,
                    initialValue: FontVariantNumericDeclaration.InitialValue,
                    flags: FontVariantNumericDeclaration.Flags)
            },
            {
                FontVariantEastAsianDeclaration.Name, new DeclarationInfo(
                    name: FontVariantEastAsianDeclaration.Name,
                    converter: FontVariantEastAsianDeclaration.Converter,
                    initialValue: FontVariantEastAsianDeclaration.InitialValue,
                    flags: FontVariantEastAsianDeclaration.Flags)
            },
            {
                FontVariantLigaturesDeclaration.Name, new DeclarationInfo(
                    name: FontVariantLigaturesDeclaration.Name,
                    converter: FontVariantLigaturesDeclaration.Converter,
                    initialValue: FontVariantLigaturesDeclaration.InitialValue,
                    flags: FontVariantLigaturesDeclaration.Flags)
            },
            {
                TransformBoxDeclaration.Name, new DeclarationInfo(
                    name: TransformBoxDeclaration.Name,
                    converter: TransformBoxDeclaration.Converter,
                    initialValue: TransformBoxDeclaration.InitialValue,
                    flags: TransformBoxDeclaration.Flags)
            },
            {
                TransitionBehaviorDeclaration.Name, new DeclarationInfo(
                    name: TransitionBehaviorDeclaration.Name,
                    converter: TransitionBehaviorDeclaration.Converter,
                    initialValue: TransitionBehaviorDeclaration.InitialValue,
                    flags: TransitionBehaviorDeclaration.Flags)
            },
            {
                FontWeightDeclaration.Name, new DeclarationInfo(
                    name: FontWeightDeclaration.Name,
                    converter: FontWeightDeclaration.Converter,
                    initialValue: FontWeightDeclaration.InitialValue,
                    flags: FontWeightDeclaration.Flags,
                    shorthands: FontWeightDeclaration.Shorthands)
            },
            {
                FontDisplayDeclaration.Name, new DeclarationInfo(
                    name: FontDisplayDeclaration.Name,
                    converter: FontDisplayDeclaration.Converter,
                    initialValue: FontDisplayDeclaration.InitialValue,
                    flags: FontDisplayDeclaration.Flags)
            },
            {
                FontFeatureSettingsDeclaration.Name, new DeclarationInfo(
                    name: FontFeatureSettingsDeclaration.Name,
                    converter: FontFeatureSettingsDeclaration.Converter,
                    initialValue: FontFeatureSettingsDeclaration.InitialValue,
                    flags: FontFeatureSettingsDeclaration.Flags)
            },
            {
                SizeAdjustDeclaration.Name, new DeclarationInfo(
                    name: SizeAdjustDeclaration.Name,
                    converter: SizeAdjustDeclaration.Converter,
                    initialValue: SizeAdjustDeclaration.InitialValue,
                    flags: SizeAdjustDeclaration.Flags)
            },
            {
                AscentOverrideDeclaration.Name, new DeclarationInfo(
                    name: AscentOverrideDeclaration.Name,
                    converter: AscentOverrideDeclaration.Converter,
                    initialValue: AscentOverrideDeclaration.InitialValue,
                    flags: AscentOverrideDeclaration.Flags)
            },
            {
                DescentOverrideDeclaration.Name, new DeclarationInfo(
                    name: DescentOverrideDeclaration.Name,
                    converter: DescentOverrideDeclaration.Converter,
                    initialValue: DescentOverrideDeclaration.InitialValue,
                    flags: DescentOverrideDeclaration.Flags)
            },
            {
                LineGapOverrideDeclaration.Name, new DeclarationInfo(
                    name: LineGapOverrideDeclaration.Name,
                    converter: LineGapOverrideDeclaration.Converter,
                    initialValue: LineGapOverrideDeclaration.InitialValue,
                    flags: LineGapOverrideDeclaration.Flags)
            },
            {
                FontKerningDeclaration.Name, new DeclarationInfo(
                    name: FontKerningDeclaration.Name,
                    converter: FontKerningDeclaration.Converter,
                    initialValue: FontKerningDeclaration.InitialValue,
                    flags: FontKerningDeclaration.Flags,
                    shorthands: FontKerningDeclaration.Shorthands)
            },
            {
                FontLanguageOverrideDeclaration.Name, new DeclarationInfo(
                    name: FontLanguageOverrideDeclaration.Name,
                    converter: FontLanguageOverrideDeclaration.Converter,
                    initialValue: FontLanguageOverrideDeclaration.InitialValue,
                    flags: FontLanguageOverrideDeclaration.Flags,
                    shorthands: FontLanguageOverrideDeclaration.Shorthands)
            },
            {
                FontOpticalSizingDeclaration.Name, new DeclarationInfo(
                    name: FontOpticalSizingDeclaration.Name,
                    converter: FontOpticalSizingDeclaration.Converter,
                    initialValue: FontOpticalSizingDeclaration.InitialValue,
                    flags: FontOpticalSizingDeclaration.Flags,
                    shorthands: FontOpticalSizingDeclaration.Shorthands)
            },
            {
                FontPaletteDeclaration.Name, new DeclarationInfo(
                    name: FontPaletteDeclaration.Name,
                    converter: FontPaletteDeclaration.Converter,
                    initialValue: FontPaletteDeclaration.InitialValue,
                    flags: FontPaletteDeclaration.Flags,
                    shorthands: FontPaletteDeclaration.Shorthands)
            },
            {
                FontSynthesisDeclaration.Name, new DeclarationInfo(
                    name: FontSynthesisDeclaration.Name,
                    converter: FontSynthesisDeclaration.Converter,
                    initialValue: FontSynthesisDeclaration.InitialValue,
                    flags: FontSynthesisDeclaration.Flags,
                    longhands: FontSynthesisDeclaration.Longhands)
            },
            {
                FontSynthesisWeightDeclaration.Name, new DeclarationInfo(
                    name: FontSynthesisWeightDeclaration.Name,
                    converter: FontSynthesisWeightDeclaration.Converter,
                    initialValue: FontSynthesisWeightDeclaration.InitialValue,
                    flags: FontSynthesisWeightDeclaration.Flags,
                    shorthands: FontSynthesisWeightDeclaration.Shorthands)
            },
            {
                FontSynthesisStyleDeclaration.Name, new DeclarationInfo(
                    name: FontSynthesisStyleDeclaration.Name,
                    converter: FontSynthesisStyleDeclaration.Converter,
                    initialValue: FontSynthesisStyleDeclaration.InitialValue,
                    flags: FontSynthesisStyleDeclaration.Flags,
                    shorthands: FontSynthesisStyleDeclaration.Shorthands)
            },
            {
                FontSynthesisSmallCapsDeclaration.Name, new DeclarationInfo(
                    name: FontSynthesisSmallCapsDeclaration.Name,
                    converter: FontSynthesisSmallCapsDeclaration.Converter,
                    initialValue: FontSynthesisSmallCapsDeclaration.InitialValue,
                    flags: FontSynthesisSmallCapsDeclaration.Flags,
                    shorthands: FontSynthesisSmallCapsDeclaration.Shorthands)
            },
            {
                FontVariationSettingsDeclaration.Name, new DeclarationInfo(
                    name: FontVariationSettingsDeclaration.Name,
                    converter: FontVariationSettingsDeclaration.Converter,
                    initialValue: FontVariationSettingsDeclaration.InitialValue,
                    flags: FontVariationSettingsDeclaration.Flags,
                    shorthands: FontVariationSettingsDeclaration.Shorthands)
            },
            {
                UnicodeRangeDeclaration.Name, new DeclarationInfo(
                    name: UnicodeRangeDeclaration.Name,
                    converter: UnicodeRangeDeclaration.Converter,
                    initialValue: UnicodeRangeDeclaration.InitialValue,
                    flags: UnicodeRangeDeclaration.Flags)
            },
            {
                SrcDeclaration.Name, new DeclarationInfo(
                    name: SrcDeclaration.Name,
                    converter: SrcDeclaration.Converter,
                    initialValue: SrcDeclaration.InitialValue,
                    flags: SrcDeclaration.Flags)
            },
            {
                ColumnRuleWidthDeclaration.Name, new DeclarationInfo(
                    name: ColumnRuleWidthDeclaration.Name,
                    converter: ColumnRuleWidthDeclaration.Converter,
                    initialValue: ColumnRuleWidthDeclaration.InitialValue,
                    flags: ColumnRuleWidthDeclaration.Flags,
                    shorthands: ColumnRuleWidthDeclaration.Shorthands)
            },
            {
                ColumnRuleStyleDeclaration.Name, new DeclarationInfo(
                    name: ColumnRuleStyleDeclaration.Name,
                    converter: ColumnRuleStyleDeclaration.Converter,
                    initialValue: ColumnRuleStyleDeclaration.InitialValue,
                    flags: ColumnRuleStyleDeclaration.Flags,
                    shorthands: ColumnRuleStyleDeclaration.Shorthands)
            },
            {
                ColumnRuleColorDeclaration.Name, new DeclarationInfo(
                    name: ColumnRuleColorDeclaration.Name,
                    converter: ColumnRuleColorDeclaration.Converter,
                    initialValue: ColumnRuleColorDeclaration.InitialValue,
                    flags: ColumnRuleColorDeclaration.Flags,
                    shorthands: ColumnRuleColorDeclaration.Shorthands)
            },
            {
                PaddingBlockEndDeclaration.Name, new DeclarationInfo(
                    name: PaddingBlockEndDeclaration.Name,
                    converter: PaddingBlockEndDeclaration.Converter,
                    initialValue: PaddingBlockEndDeclaration.InitialValue,
                    flags: PaddingBlockEndDeclaration.Flags,
                    shorthands: PaddingBlockEndDeclaration.Shorthands)
            },
            {
                PaddingBlockStartDeclaration.Name, new DeclarationInfo(
                    name: PaddingBlockStartDeclaration.Name,
                    converter: PaddingBlockStartDeclaration.Converter,
                    initialValue: PaddingBlockStartDeclaration.InitialValue,
                    flags: PaddingBlockStartDeclaration.Flags,
                    shorthands: PaddingBlockStartDeclaration.Shorthands)
            },
            {
                PaddingInlineEndDeclaration.Name, new DeclarationInfo(
                    name: PaddingInlineEndDeclaration.Name,
                    converter: PaddingInlineEndDeclaration.Converter,
                    initialValue: PaddingInlineEndDeclaration.InitialValue,
                    flags: PaddingInlineEndDeclaration.Flags,
                    shorthands: PaddingInlineEndDeclaration.Shorthands)
            },
            {
                PaddingInlineStartDeclaration.Name, new DeclarationInfo(
                    name: PaddingInlineStartDeclaration.Name,
                    converter: PaddingInlineStartDeclaration.Converter,
                    initialValue: PaddingInlineStartDeclaration.InitialValue,
                    flags: PaddingInlineStartDeclaration.Flags,
                    shorthands: PaddingInlineStartDeclaration.Shorthands)
            },
            {
                PaddingTopDeclaration.Name, new DeclarationInfo(
                    name: PaddingTopDeclaration.Name,
                    converter: PaddingTopDeclaration.Converter,
                    initialValue: PaddingTopDeclaration.InitialValue,
                    flags: PaddingTopDeclaration.Flags,
                    shorthands: PaddingTopDeclaration.Shorthands)
            },
            {
                PaddingRightDeclaration.Name, new DeclarationInfo(
                    name: PaddingRightDeclaration.Name,
                    converter: PaddingRightDeclaration.Converter,
                    initialValue: PaddingRightDeclaration.InitialValue,
                    flags: PaddingRightDeclaration.Flags,
                    shorthands: PaddingRightDeclaration.Shorthands)
            },
            {
                PaddingLeftDeclaration.Name, new DeclarationInfo(
                    name: PaddingLeftDeclaration.Name,
                    converter: PaddingLeftDeclaration.Converter,
                    initialValue: PaddingLeftDeclaration.InitialValue,
                    flags: PaddingLeftDeclaration.Flags,
                    shorthands: PaddingLeftDeclaration.Shorthands)
            },
            {
                PaddingBottomDeclaration.Name, new DeclarationInfo(
                    name: PaddingBottomDeclaration.Name,
                    converter: PaddingBottomDeclaration.Converter,
                    initialValue: PaddingBottomDeclaration.InitialValue,
                    flags: PaddingBottomDeclaration.Flags,
                    shorthands: PaddingBottomDeclaration.Shorthands)
            },
                        {
                MarginBlockEndDeclaration.Name, new DeclarationInfo(
                    name: MarginBlockEndDeclaration.Name,
                    converter: MarginBlockEndDeclaration.Converter,
                    initialValue: MarginBlockEndDeclaration.InitialValue,
                    flags: MarginBlockEndDeclaration.Flags,
                    shorthands: MarginBlockEndDeclaration.Shorthands)
            },
            {
                MarginBlockStartDeclaration.Name, new DeclarationInfo(
                    name: MarginBlockStartDeclaration.Name,
                    converter: MarginBlockStartDeclaration.Converter,
                    initialValue: MarginBlockStartDeclaration.InitialValue,
                    flags: MarginBlockStartDeclaration.Flags,
                    shorthands: MarginBlockStartDeclaration.Shorthands)
            },
            {
                MarginInlineEndDeclaration.Name, new DeclarationInfo(
                    name: MarginInlineEndDeclaration.Name,
                    converter: MarginInlineEndDeclaration.Converter,
                    initialValue: MarginInlineEndDeclaration.InitialValue,
                    flags: MarginInlineEndDeclaration.Flags,
                    shorthands: MarginInlineEndDeclaration.Shorthands)
            },
            {
                MarginInlineStartDeclaration.Name, new DeclarationInfo(
                    name: MarginInlineStartDeclaration.Name,
                    converter: MarginInlineStartDeclaration.Converter,
                    initialValue: MarginInlineStartDeclaration.InitialValue,
                    flags: MarginInlineStartDeclaration.Flags,
                    shorthands: MarginInlineStartDeclaration.Shorthands)
            },
            {
                MarginTopDeclaration.Name, new DeclarationInfo(
                    name: MarginTopDeclaration.Name,
                    converter: MarginTopDeclaration.Converter,
                    initialValue: MarginTopDeclaration.InitialValue,
                    flags: MarginTopDeclaration.Flags,
                    shorthands: MarginTopDeclaration.Shorthands)
            },
            {
                MarginRightDeclaration.Name, new DeclarationInfo(
                    name: MarginRightDeclaration.Name,
                    converter: MarginRightDeclaration.Converter,
                    initialValue: MarginRightDeclaration.InitialValue,
                    flags: MarginRightDeclaration.Flags,
                    shorthands: MarginRightDeclaration.Shorthands)
            },
            {
                MarginLeftDeclaration.Name, new DeclarationInfo(
                    name: MarginLeftDeclaration.Name,
                    converter: MarginLeftDeclaration.Converter,
                    initialValue: MarginLeftDeclaration.InitialValue,
                    flags: MarginLeftDeclaration.Flags,
                    shorthands: MarginLeftDeclaration.Shorthands)
            },
            {
                MarginBottomDeclaration.Name, new DeclarationInfo(
                    name: MarginBottomDeclaration.Name,
                    converter: MarginBottomDeclaration.Converter,
                    initialValue: MarginBottomDeclaration.InitialValue,
                    flags: MarginBottomDeclaration.Flags,
                    shorthands: MarginBottomDeclaration.Shorthands)
            },
            {
                BorderTopRightRadiusDeclaration.Name, new DeclarationInfo(
                    name: BorderTopRightRadiusDeclaration.Name,
                    converter: BorderTopRightRadiusDeclaration.Converter,
                    initialValue: BorderTopRightRadiusDeclaration.InitialValue,
                    flags: BorderTopRightRadiusDeclaration.Flags,
                    shorthands: BorderTopRightRadiusDeclaration.Shorthands)
            },
            {
                BorderTopLeftRadiusDeclaration.Name, new DeclarationInfo(
                    name: BorderTopLeftRadiusDeclaration.Name,
                    converter: BorderTopLeftRadiusDeclaration.Converter,
                    initialValue: BorderTopLeftRadiusDeclaration.InitialValue,
                    flags: BorderTopLeftRadiusDeclaration.Flags,
                    shorthands: BorderTopLeftRadiusDeclaration.Shorthands)
            },
            {
                BorderBottomRightRadiusDeclaration.Name, new DeclarationInfo(
                    name: BorderBottomRightRadiusDeclaration.Name,
                    converter: BorderBottomRightRadiusDeclaration.Converter,
                    initialValue: BorderBottomRightRadiusDeclaration.InitialValue,
                    flags: BorderBottomRightRadiusDeclaration.Flags,
                    shorthands: BorderBottomRightRadiusDeclaration.Shorthands)
            },
            {
                BorderBottomLeftRadiusDeclaration.Name, new DeclarationInfo(
                    name: BorderBottomLeftRadiusDeclaration.Name,
                    converter: BorderBottomLeftRadiusDeclaration.Converter,
                    initialValue: BorderBottomLeftRadiusDeclaration.InitialValue,
                    flags: BorderBottomLeftRadiusDeclaration.Flags,
                    shorthands: BorderBottomLeftRadiusDeclaration.Shorthands)
            },
            {
                OutlineWidthDeclaration.Name, new DeclarationInfo(
                    name: OutlineWidthDeclaration.Name,
                    converter: OutlineWidthDeclaration.Converter,
                    initialValue: OutlineWidthDeclaration.InitialValue,
                    flags: OutlineWidthDeclaration.Flags,
                    shorthands: OutlineWidthDeclaration.Shorthands)
            },
            {
                OutlineStyleDeclaration.Name, new DeclarationInfo(
                    name: OutlineStyleDeclaration.Name,
                    converter: OutlineStyleDeclaration.Converter,
                    initialValue: OutlineStyleDeclaration.InitialValue,
                    flags: OutlineStyleDeclaration.Flags,
                    shorthands: OutlineStyleDeclaration.Shorthands)
            },
            {
                OutlineColorDeclaration.Name, new DeclarationInfo(
                    name: OutlineColorDeclaration.Name,
                    converter: OutlineColorDeclaration.Converter,
                    initialValue: OutlineColorDeclaration.InitialValue,
                    flags: OutlineColorDeclaration.Flags,
                    shorthands: OutlineColorDeclaration.Shorthands)
            },
            {
                OutlineOffsetDeclaration.Name, new DeclarationInfo(
                    name: OutlineOffsetDeclaration.Name,
                    converter: OutlineOffsetDeclaration.Converter,
                    initialValue: OutlineOffsetDeclaration.InitialValue,
                    flags: OutlineOffsetDeclaration.Flags)
            },
            {
                TextDecorationStyleDeclaration.Name, new DeclarationInfo(
                    name: TextDecorationStyleDeclaration.Name,
                    converter: TextDecorationStyleDeclaration.Converter,
                    initialValue: TextDecorationStyleDeclaration.InitialValue,
                    flags: TextDecorationStyleDeclaration.Flags,
                    shorthands: TextDecorationStyleDeclaration.Shorthands)
            },
            {
                TextDecorationLineDeclaration.Name, new DeclarationInfo(
                    name: TextDecorationLineDeclaration.Name,
                    converter: TextDecorationLineDeclaration.Converter,
                    initialValue: TextDecorationLineDeclaration.InitialValue,
                    flags: TextDecorationLineDeclaration.Flags,
                    shorthands: TextDecorationLineDeclaration.Shorthands)
            },
            {
                TextDecorationColorDeclaration.Name, new DeclarationInfo(
                    name: TextDecorationColorDeclaration.Name,
                    converter: TextDecorationColorDeclaration.Converter,
                    initialValue: TextDecorationColorDeclaration.InitialValue,
                    flags: TextDecorationColorDeclaration.Flags,
                    shorthands: TextDecorationColorDeclaration.Shorthands)
            },
            {
                TransitionTimingFunctionDeclaration.Name, new DeclarationInfo(
                    name: TransitionTimingFunctionDeclaration.Name,
                    converter: TransitionTimingFunctionDeclaration.Converter,
                    initialValue: TransitionTimingFunctionDeclaration.InitialValue,
                    flags: TransitionTimingFunctionDeclaration.Flags,
                    shorthands: TransitionTimingFunctionDeclaration.Shorthands)
            },
            {
                TransitionPropertyDeclaration.Name, new DeclarationInfo(
                    name: TransitionPropertyDeclaration.Name,
                    converter: TransitionPropertyDeclaration.Converter,
                    initialValue: TransitionPropertyDeclaration.InitialValue,
                    flags: TransitionPropertyDeclaration.Flags,
                    shorthands: TransitionPropertyDeclaration.Shorthands)
            },
            {
                TransitionDurationDeclaration.Name, new DeclarationInfo(
                    name: TransitionDurationDeclaration.Name,
                    converter: TransitionDurationDeclaration.Converter,
                    initialValue: TransitionDurationDeclaration.InitialValue,
                    flags: TransitionDurationDeclaration.Flags,
                    shorthands: TransitionDurationDeclaration.Shorthands)
            },
            {
                TransitionDelayDeclaration.Name, new DeclarationInfo(
                    name: TransitionDelayDeclaration.Name,
                    converter: TransitionDelayDeclaration.Converter,
                    initialValue: TransitionDelayDeclaration.InitialValue,
                    flags: TransitionDelayDeclaration.Flags,
                    shorthands: TransitionDelayDeclaration.Shorthands)
            },
            {
                BorderImageWidthDeclaration.Name, new DeclarationInfo(
                    name: BorderImageWidthDeclaration.Name,
                    converter: BorderImageWidthDeclaration.Converter,
                    initialValue: BorderImageWidthDeclaration.InitialValue,
                    flags: BorderImageWidthDeclaration.Flags,
                    shorthands: BorderImageWidthDeclaration.Shorthands)
            },
            {
                BorderImageSourceDeclaration.Name, new DeclarationInfo(
                    name: BorderImageSourceDeclaration.Name,
                    converter: BorderImageSourceDeclaration.Converter,
                    initialValue: BorderImageSourceDeclaration.InitialValue,
                    flags: BorderImageSourceDeclaration.Flags,
                    shorthands: BorderImageSourceDeclaration.Shorthands)
            },
            {
                BorderImageSliceDeclaration.Name, new DeclarationInfo(
                    name: BorderImageSliceDeclaration.Name,
                    converter: BorderImageSliceDeclaration.Converter,
                    initialValue: BorderImageSliceDeclaration.InitialValue,
                    flags: BorderImageSliceDeclaration.Flags,
                    shorthands: BorderImageSliceDeclaration.Shorthands)
            },
            {
                BorderImageRepeatDeclaration.Name, new DeclarationInfo(
                    name: BorderImageRepeatDeclaration.Name,
                    converter: BorderImageRepeatDeclaration.Converter,
                    initialValue: BorderImageRepeatDeclaration.InitialValue,
                    flags: BorderImageRepeatDeclaration.Flags,
                    shorthands: BorderImageRepeatDeclaration.Shorthands)
            },
            {
                BorderImageOutsetDeclaration.Name, new DeclarationInfo(
                    name: BorderImageOutsetDeclaration.Name,
                    converter: BorderImageOutsetDeclaration.Converter,
                    initialValue: BorderImageOutsetDeclaration.InitialValue,
                    flags: BorderImageOutsetDeclaration.Flags,
                    shorthands: BorderImageOutsetDeclaration.Shorthands)
            },
            {
                AnimationTimingFunctionDeclaration.Name, new DeclarationInfo(
                    name: AnimationTimingFunctionDeclaration.Name,
                    converter: AnimationTimingFunctionDeclaration.Converter,
                    initialValue: AnimationTimingFunctionDeclaration.InitialValue,
                    flags: AnimationTimingFunctionDeclaration.Flags,
                    shorthands: AnimationTimingFunctionDeclaration.Shorthands)
            },
            {
                AnimationPlayStateDeclaration.Name, new DeclarationInfo(
                    name: AnimationPlayStateDeclaration.Name,
                    converter: AnimationPlayStateDeclaration.Converter,
                    initialValue: AnimationPlayStateDeclaration.InitialValue,
                    flags: AnimationPlayStateDeclaration.Flags,
                    shorthands: AnimationPlayStateDeclaration.Shorthands)
            },
            {
                AnimationNameDeclaration.Name, new DeclarationInfo(
                    name: AnimationNameDeclaration.Name,
                    converter: AnimationNameDeclaration.Converter,
                    initialValue: AnimationNameDeclaration.InitialValue,
                    flags: AnimationNameDeclaration.Flags,
                    shorthands: AnimationNameDeclaration.Shorthands)
            },
            {
                AnimationCompositionDeclaration.Name, new DeclarationInfo(
                    name: AnimationCompositionDeclaration.Name,
                    converter: AnimationCompositionDeclaration.Converter,
                    initialValue: AnimationCompositionDeclaration.InitialValue,
                    flags: AnimationCompositionDeclaration.Flags)
            },
            {
                AnimationTimelineDeclaration.Name, new DeclarationInfo(
                    name: AnimationTimelineDeclaration.Name,
                    converter: AnimationTimelineDeclaration.Converter,
                    initialValue: AnimationTimelineDeclaration.InitialValue,
                    flags: AnimationTimelineDeclaration.Flags)
            },
            {
                AnimationRangeStartDeclaration.Name, new DeclarationInfo(
                    name: AnimationRangeStartDeclaration.Name,
                    converter: AnimationRangeStartDeclaration.Converter,
                    initialValue: AnimationRangeStartDeclaration.InitialValue,
                    flags: AnimationRangeStartDeclaration.Flags,
                    shorthands: AnimationRangeStartDeclaration.Shorthands)
            },
            {
                AnimationRangeEndDeclaration.Name, new DeclarationInfo(
                    name: AnimationRangeEndDeclaration.Name,
                    converter: AnimationRangeEndDeclaration.Converter,
                    initialValue: AnimationRangeEndDeclaration.InitialValue,
                    flags: AnimationRangeEndDeclaration.Flags,
                    shorthands: AnimationRangeEndDeclaration.Shorthands)
            },
            {
                AnimationRangeDeclaration.Name, new DeclarationInfo(
                    name: AnimationRangeDeclaration.Name,
                    converter: AnimationRangeDeclaration.Converter,
                    longhands: AnimationRangeDeclaration.Longhands,
                    flags: AnimationRangeDeclaration.Flags)
            },
            {
                AnimationIterationCountDeclaration.Name, new DeclarationInfo(
                    name: AnimationIterationCountDeclaration.Name,
                    converter: AnimationIterationCountDeclaration.Converter,
                    initialValue: AnimationIterationCountDeclaration.InitialValue,
                    flags: AnimationIterationCountDeclaration.Flags,
                    shorthands: AnimationIterationCountDeclaration.Shorthands)
            },
            {
                AnimationFillModeDeclaration.Name, new DeclarationInfo(
                    name: AnimationFillModeDeclaration.Name,
                    converter: AnimationFillModeDeclaration.Converter,
                    initialValue: AnimationFillModeDeclaration.InitialValue,
                    flags: AnimationFillModeDeclaration.Flags,
                    shorthands: AnimationFillModeDeclaration.Shorthands)
            },
            {
                AnimationDurationDeclaration.Name, new DeclarationInfo(
                    name: AnimationDurationDeclaration.Name,
                    converter: AnimationDurationDeclaration.Converter,
                    initialValue: AnimationDurationDeclaration.InitialValue,
                    flags: AnimationDurationDeclaration.Flags,
                    shorthands: AnimationDurationDeclaration.Shorthands)
            },
            {
                AnimationDirectionDeclaration.Name, new DeclarationInfo(
                    name: AnimationDirectionDeclaration.Name,
                    converter: AnimationDirectionDeclaration.Converter,
                    initialValue: AnimationDirectionDeclaration.InitialValue,
                    flags: AnimationDirectionDeclaration.Flags,
                    shorthands: AnimationDirectionDeclaration.Shorthands)
            },
            {
                AnimationDelayDeclaration.Name, new DeclarationInfo(
                    name: AnimationDelayDeclaration.Name,
                    converter: AnimationDelayDeclaration.Converter,
                    initialValue: AnimationDelayDeclaration.InitialValue,
                    flags: AnimationDelayDeclaration.Flags,
                    shorthands: AnimationDelayDeclaration.Shorthands)
            },
            {
                BackgroundSizeDeclaration.Name, new DeclarationInfo(
                    name: BackgroundSizeDeclaration.Name,
                    converter: BackgroundSizeDeclaration.Converter,
                    initialValue: BackgroundSizeDeclaration.InitialValue,
                    flags: BackgroundSizeDeclaration.Flags,
                    shorthands: BackgroundSizeDeclaration.Shorthands)
            },
            {
                BackgroundRepeatDeclaration.Name, new DeclarationInfo(
                    name: BackgroundRepeatDeclaration.Name,
                    converter: BackgroundRepeatDeclaration.Converter,
                    initialValue: BackgroundRepeatDeclaration.InitialValue,
                    flags: BackgroundRepeatDeclaration.Flags,
                    longhands: BackgroundRepeatDeclaration.Longhands,
                    shorthands: BackgroundRepeatDeclaration.Shorthands)
            },
            {
                BackgroundRepeatXDeclaration.Name, new DeclarationInfo(
                    name: BackgroundRepeatXDeclaration.Name,
                    converter: BackgroundRepeatXDeclaration.Converter,
                    initialValue: BackgroundRepeatXDeclaration.InitialValue,
                    flags: BackgroundRepeatXDeclaration.Flags,
                    shorthands: BackgroundRepeatXDeclaration.Shorthands)
            },
            {
                BackgroundRepeatYDeclaration.Name, new DeclarationInfo(
                    name: BackgroundRepeatYDeclaration.Name,
                    converter: BackgroundRepeatYDeclaration.Converter,
                    initialValue: BackgroundRepeatYDeclaration.InitialValue,
                    flags: BackgroundRepeatYDeclaration.Flags,
                    shorthands: BackgroundRepeatYDeclaration.Shorthands)
            },
            {
                BackgroundPositionDeclaration.Name, new DeclarationInfo(
                    name: BackgroundPositionDeclaration.Name,
                    converter: BackgroundPositionDeclaration.Converter,
                    initialValue: BackgroundPositionDeclaration.InitialValue,
                    flags: BackgroundPositionDeclaration.Flags,
                    shorthands: BackgroundPositionDeclaration.Shorthands,
                    longhands: BackgroundPositionDeclaration.Longhands)
            },
            {
                BackgroundPositionXDeclaration.Name, new DeclarationInfo(
                    name: BackgroundPositionXDeclaration.Name,
                    converter: BackgroundPositionXDeclaration.Converter,
                    initialValue: BackgroundPositionXDeclaration.InitialValue,
                    flags: BackgroundPositionXDeclaration.Flags,
                    shorthands: BackgroundPositionXDeclaration.Shorthands)
            },
            {
                BackgroundPositionYDeclaration.Name, new DeclarationInfo(
                    name: BackgroundPositionYDeclaration.Name,
                    converter: BackgroundPositionYDeclaration.Converter,
                    initialValue: BackgroundPositionYDeclaration.InitialValue,
                    flags: BackgroundPositionYDeclaration.Flags,
                    shorthands: BackgroundPositionYDeclaration.Shorthands)
            },
            {
                BackgroundOriginDeclaration.Name, new DeclarationInfo(
                    name: BackgroundOriginDeclaration.Name,
                    converter: BackgroundOriginDeclaration.Converter,
                    initialValue: BackgroundOriginDeclaration.InitialValue,
                    flags: BackgroundOriginDeclaration.Flags,
                    shorthands: BackgroundOriginDeclaration.Shorthands)
            },
            {
                BackgroundImageDeclaration.Name, new DeclarationInfo(
                    name: BackgroundImageDeclaration.Name,
                    converter: BackgroundImageDeclaration.Converter,
                    initialValue: BackgroundImageDeclaration.InitialValue,
                    flags: BackgroundImageDeclaration.Flags,
                    shorthands: BackgroundImageDeclaration.Shorthands)
            },
            {
                AccentColorDeclaration.Name, new DeclarationInfo(
                    name: AccentColorDeclaration.Name,
                    converter: AccentColorDeclaration.Converter,
                    initialValue: AccentColorDeclaration.InitialValue,
                    flags: AccentColorDeclaration.Flags)
            },
            {
                AppearanceDeclaration.Name, new DeclarationInfo(
                    name: AppearanceDeclaration.Name,
                    converter: AppearanceDeclaration.Converter,
                    initialValue: AppearanceDeclaration.InitialValue,
                    flags: AppearanceDeclaration.Flags)
            },
            {
                BackgroundColorDeclaration.Name, new DeclarationInfo(
                    name: BackgroundColorDeclaration.Name,
                    converter: BackgroundColorDeclaration.Converter,
                    initialValue: BackgroundColorDeclaration.InitialValue,
                    flags: BackgroundColorDeclaration.Flags,
                    shorthands: BackgroundColorDeclaration.Shorthands)
            },
            {
                BackgroundClipDeclaration.Name, new DeclarationInfo(
                    name: BackgroundClipDeclaration.Name,
                    converter: BackgroundClipDeclaration.Converter,
                    initialValue: BackgroundClipDeclaration.InitialValue,
                    flags: BackgroundClipDeclaration.Flags,
                    shorthands: BackgroundClipDeclaration.Shorthands)
            },
            {
                BackdropFilterDeclaration.Name, new DeclarationInfo(
                    name: BackdropFilterDeclaration.Name,
                    converter: BackdropFilterDeclaration.Converter,
                    initialValue: BackdropFilterDeclaration.InitialValue,
                    flags: BackdropFilterDeclaration.Flags)
            },
            {
                BackgroundAttachmentDeclaration.Name, new DeclarationInfo(
                    name: BackgroundAttachmentDeclaration.Name,
                    converter: BackgroundAttachmentDeclaration.Converter,
                    initialValue: BackgroundAttachmentDeclaration.InitialValue,
                    flags: BackgroundAttachmentDeclaration.Flags,
                    shorthands: BackgroundAttachmentDeclaration.Shorthands)
            },
            {
                BackgroundBlendModeDeclaration.Name, new DeclarationInfo(
                    name: BackgroundBlendModeDeclaration.Name,
                    converter: BackgroundBlendModeDeclaration.Converter,
                    initialValue: BackgroundBlendModeDeclaration.InitialValue,
                    flags: BackgroundBlendModeDeclaration.Flags,
                    shorthands: BackgroundBlendModeDeclaration.Shorthands)
            },
            {
                BorderTopWidthDeclaration.Name, new DeclarationInfo(
                    name: BorderTopWidthDeclaration.Name,
                    converter: BorderTopWidthDeclaration.Converter,
                    initialValue: BorderTopWidthDeclaration.InitialValue,
                    flags: BorderTopWidthDeclaration.Flags,
                    shorthands: BorderTopWidthDeclaration.Shorthands)
            },
            {
                BorderTopStyleDeclaration.Name, new DeclarationInfo(
                    name: BorderTopStyleDeclaration.Name,
                    converter: BorderTopStyleDeclaration.Converter,
                    initialValue: BorderTopStyleDeclaration.InitialValue,
                    flags: BorderTopStyleDeclaration.Flags,
                    shorthands: BorderTopStyleDeclaration.Shorthands)
            },
            {
                BorderTopColorDeclaration.Name, new DeclarationInfo(
                    name: BorderTopColorDeclaration.Name,
                    converter: BorderTopColorDeclaration.Converter,
                    initialValue: BorderTopColorDeclaration.InitialValue,
                    flags: BorderTopColorDeclaration.Flags,
                    shorthands: BorderTopColorDeclaration.Shorthands)
            },
            {
                BorderRightWidthDeclaration.Name, new DeclarationInfo(
                    name: BorderRightWidthDeclaration.Name,
                    converter: BorderRightWidthDeclaration.Converter,
                    initialValue: BorderRightWidthDeclaration.InitialValue,
                    flags: BorderRightWidthDeclaration.Flags,
                    shorthands: BorderRightWidthDeclaration.Shorthands)
            },
            {
                BorderRightStyleDeclaration.Name, new DeclarationInfo(
                    name: BorderRightStyleDeclaration.Name,
                    converter: BorderRightStyleDeclaration.Converter,
                    initialValue: BorderRightStyleDeclaration.InitialValue,
                    flags: BorderRightStyleDeclaration.Flags,
                    shorthands: BorderRightStyleDeclaration.Shorthands)
            },
            {
                BorderRightColorDeclaration.Name, new DeclarationInfo(
                    name: BorderRightColorDeclaration.Name,
                    converter: BorderRightColorDeclaration.Converter,
                    initialValue: BorderRightColorDeclaration.InitialValue,
                    flags: BorderRightColorDeclaration.Flags,
                    shorthands: BorderRightColorDeclaration.Shorthands)
            },
            {
                BorderLeftWidthDeclaration.Name, new DeclarationInfo(
                    name: BorderLeftWidthDeclaration.Name,
                    converter: BorderLeftWidthDeclaration.Converter,
                    initialValue: BorderLeftWidthDeclaration.InitialValue,
                    flags: BorderLeftWidthDeclaration.Flags,
                    shorthands: BorderLeftWidthDeclaration.Shorthands)
            },
            {
                BorderLeftStyleDeclaration.Name, new DeclarationInfo(
                    name: BorderLeftStyleDeclaration.Name,
                    converter: BorderLeftStyleDeclaration.Converter,
                    initialValue: BorderLeftStyleDeclaration.InitialValue,
                    flags: BorderLeftStyleDeclaration.Flags,
                    shorthands: BorderLeftStyleDeclaration.Shorthands)
            },
            {
                BorderLeftColorDeclaration.Name, new DeclarationInfo(
                    name: BorderLeftColorDeclaration.Name,
                    converter: BorderLeftColorDeclaration.Converter,
                    initialValue: BorderLeftColorDeclaration.InitialValue,
                    flags: BorderLeftColorDeclaration.Flags,
                    shorthands: BorderLeftColorDeclaration.Shorthands)
            },
            {
                BorderBottomWidthDeclaration.Name, new DeclarationInfo(
                    name: BorderBottomWidthDeclaration.Name,
                    converter: BorderBottomWidthDeclaration.Converter,
                    initialValue: BorderBottomWidthDeclaration.InitialValue,
                    flags: BorderBottomWidthDeclaration.Flags,
                    shorthands: BorderBottomWidthDeclaration.Shorthands)
            },
            {
                BorderBottomStyleDeclaration.Name, new DeclarationInfo(
                    name: BorderBottomStyleDeclaration.Name,
                    converter: BorderBottomStyleDeclaration.Converter,
                    initialValue: BorderBottomStyleDeclaration.InitialValue,
                    flags: BorderBottomStyleDeclaration.Flags,
                    shorthands: BorderBottomStyleDeclaration.Shorthands)
            },
            {
                BorderBottomColorDeclaration.Name, new DeclarationInfo(
                    name: BorderBottomColorDeclaration.Name,
                    converter: BorderBottomColorDeclaration.Converter,
                    initialValue: BorderBottomColorDeclaration.InitialValue,
                    flags: BorderBottomColorDeclaration.Flags,
                    shorthands: BorderBottomColorDeclaration.Shorthands)
            },
            {
                AnimationDeclaration.Name, new DeclarationInfo(
                    name: AnimationDeclaration.Name,
                    converter: AnimationDeclaration.Converter,
                    initialValue: AnimationDeclaration.InitialValue,
                    flags: AnimationDeclaration.Flags,
                    longhands: AnimationDeclaration.Longhands)
            },
            {
                BackgroundDeclaration.Name, new DeclarationInfo(
                    name: BackgroundDeclaration.Name,
                    converter: BackgroundDeclaration.Converter,
                    initialValue: BackgroundDeclaration.InitialValue,
                    flags: BackgroundDeclaration.Flags,
                    longhands: BackgroundDeclaration.Longhands)
            },
            {
                TransitionDeclaration.Name, new DeclarationInfo(
                    name: TransitionDeclaration.Name,
                    converter: TransitionDeclaration.Converter,
                    initialValue: TransitionDeclaration.InitialValue,
                    flags: TransitionDeclaration.Flags,
                    longhands: TransitionDeclaration.Longhands)
            },
            {
                TextDecorationDeclaration.Name, new DeclarationInfo(
                    name: TextDecorationDeclaration.Name,
                    converter: TextDecorationDeclaration.Converter,
                    initialValue: TextDecorationDeclaration.InitialValue,
                    flags: TextDecorationDeclaration.Flags,
                    longhands: TextDecorationDeclaration.Longhands)
            },
            {
                OutlineDeclaration.Name, new DeclarationInfo(
                    name: OutlineDeclaration.Name,
                    converter: OutlineDeclaration.Converter,
                    initialValue: OutlineDeclaration.InitialValue,
                    flags: OutlineDeclaration.Flags,
                    longhands: OutlineDeclaration.Longhands)
            },
            {
                ListStyleDeclaration.Name, new DeclarationInfo(
                    name: ListStyleDeclaration.Name,
                    converter: ListStyleDeclaration.Converter,
                    initialValue: ListStyleDeclaration.InitialValue,
                    flags: ListStyleDeclaration.Flags,
                    longhands: ListStyleDeclaration.Longhands)
            },
            {
                FontDeclaration.Name, new DeclarationInfo(
                    name: FontDeclaration.Name,
                    converter: FontDeclaration.Converter,
                    initialValue: FontDeclaration.InitialValue,
                    flags: FontDeclaration.Flags,
                    longhands: FontDeclaration.Longhands)
            },
            {
                ColumnsDeclaration.Name, new DeclarationInfo(
                    name: ColumnsDeclaration.Name,
                    converter: ColumnsDeclaration.Converter,
                    initialValue: ColumnsDeclaration.InitialValue,
                    flags: ColumnsDeclaration.Flags,
                    longhands: ColumnsDeclaration.Longhands)
            },
            {
                ColumnRuleDeclaration.Name, new DeclarationInfo(
                    name: ColumnRuleDeclaration.Name,
                    converter: ColumnRuleDeclaration.Converter,
                    initialValue: ColumnRuleDeclaration.InitialValue,
                    flags: ColumnRuleDeclaration.Flags,
                    longhands: ColumnRuleDeclaration.Longhands)
            },
            {
                PaddingDeclaration.Name, new DeclarationInfo(
                    name: PaddingDeclaration.Name,
                    converter: PaddingDeclaration.Converter,
                    initialValue: PaddingDeclaration.InitialValue,
                    flags: PaddingDeclaration.Flags,
                    longhands: PaddingDeclaration.Longhands)
            },
            {
                PaddingBlockDeclaration.Name, new DeclarationInfo(
                    name: PaddingBlockDeclaration.Name,
                    converter: PaddingBlockDeclaration.Converter,
                    initialValue: PaddingBlockDeclaration.InitialValue,
                    flags: PaddingBlockDeclaration.Flags,
                    longhands: PaddingBlockDeclaration.Longhands)
            },
            {
                PaddingInlineDeclaration.Name, new DeclarationInfo(
                    name: PaddingInlineDeclaration.Name,
                    converter: PaddingInlineDeclaration.Converter,
                    initialValue: PaddingInlineDeclaration.InitialValue,
                    flags: PaddingInlineDeclaration.Flags,
                    longhands: PaddingInlineDeclaration.Longhands)
            },
            {
                MarginDeclaration.Name, new DeclarationInfo(
                    name: MarginDeclaration.Name,
                    converter: MarginDeclaration.Converter,
                    initialValue: MarginDeclaration.InitialValue,
                    flags: MarginDeclaration.Flags,
                    longhands: MarginDeclaration.Longhands)
            },
            {
                MarginBlockDeclaration.Name, new DeclarationInfo(
                    name: MarginBlockDeclaration.Name,
                    converter: MarginBlockDeclaration.Converter,
                    initialValue: MarginBlockDeclaration.InitialValue,
                    flags: MarginBlockDeclaration.Flags,
                    longhands: MarginBlockDeclaration.Longhands)
            },
            {
                MarginInlineDeclaration.Name, new DeclarationInfo(
                    name: MarginInlineDeclaration.Name,
                    converter: MarginInlineDeclaration.Converter,
                    initialValue: MarginInlineDeclaration.InitialValue,
                    flags: MarginInlineDeclaration.Flags,
                    longhands: MarginInlineDeclaration.Longhands)
            },
            {
                MixBlendModeDeclaration.Name, new DeclarationInfo(
                    name: MixBlendModeDeclaration.Name,
                    converter: MixBlendModeDeclaration.Converter,
                    initialValue: MixBlendModeDeclaration.InitialValue,
                    flags: MixBlendModeDeclaration.Flags)
            },
            {
                BorderRadiusDeclaration.Name, new DeclarationInfo(
                    name: BorderRadiusDeclaration.Name,
                    converter: BorderRadiusDeclaration.Converter,
                    initialValue: BorderRadiusDeclaration.InitialValue,
                    flags: BorderRadiusDeclaration.Flags,
                    longhands: BorderRadiusDeclaration.Longhands)
            },
            {
                BorderImageDeclaration.Name, new DeclarationInfo(
                    name: BorderImageDeclaration.Name,
                    converter: BorderImageDeclaration.Converter,
                    initialValue: BorderImageDeclaration.InitialValue,
                    flags: BorderImageDeclaration.Flags,
                    longhands: BorderImageDeclaration.Longhands)
            },
            {
                BorderWidthDeclaration.Name, new DeclarationInfo(
                    name: BorderWidthDeclaration.Name,
                    converter: BorderWidthDeclaration.Converter,
                    initialValue: BorderWidthDeclaration.InitialValue,
                    flags: BorderWidthDeclaration.Flags,
                    shorthands: BorderWidthDeclaration.Shorthands,
                    longhands: BorderWidthDeclaration.Longhands)
            },
            {
                BorderTopDeclaration.Name, new DeclarationInfo(
                    name: BorderTopDeclaration.Name,
                    converter: BorderTopDeclaration.Converter,
                    initialValue: BorderTopDeclaration.InitialValue,
                    flags: BorderTopDeclaration.Flags,
                    shorthands: BorderTopDeclaration.Shorthands,
                    longhands: BorderTopDeclaration.Longhands)
            },
            {
                BorderStyleDeclaration.Name, new DeclarationInfo(
                    name: BorderStyleDeclaration.Name,
                    converter: BorderStyleDeclaration.Converter,
                    initialValue: BorderStyleDeclaration.InitialValue,
                    flags: BorderStyleDeclaration.Flags,
                    shorthands: BorderStyleDeclaration.Shorthands,
                    longhands: BorderStyleDeclaration.Longhands)
            },
            {
                BorderRightDeclaration.Name, new DeclarationInfo(
                    name: BorderRightDeclaration.Name,
                    converter: BorderRightDeclaration.Converter,
                    initialValue: BorderRightDeclaration.InitialValue,
                    flags: BorderRightDeclaration.Flags,
                    shorthands: BorderRightDeclaration.Shorthands,
                    longhands: BorderRightDeclaration.Longhands)
            },
            {
                BorderLeftDeclaration.Name, new DeclarationInfo(
                    name: BorderLeftDeclaration.Name,
                    converter: BorderLeftDeclaration.Converter,
                    initialValue: BorderLeftDeclaration.InitialValue,
                    flags: BorderLeftDeclaration.Flags,
                    shorthands: BorderLeftDeclaration.Shorthands,
                    longhands: BorderLeftDeclaration.Longhands)
            },
            {
                BorderColorDeclaration.Name, new DeclarationInfo(
                    name: BorderColorDeclaration.Name,
                    converter: BorderColorDeclaration.Converter,
                    initialValue: BorderColorDeclaration.InitialValue,
                    flags: BorderColorDeclaration.Flags,
                    shorthands: BorderColorDeclaration.Shorthands,
                    longhands: BorderColorDeclaration.Longhands)
            },
            {
                BorderBottomDeclaration.Name, new DeclarationInfo(
                    name: BorderBottomDeclaration.Name,
                    converter: BorderBottomDeclaration.Converter,
                    initialValue: BorderBottomDeclaration.InitialValue,
                    flags: BorderBottomDeclaration.Flags,
                    shorthands: BorderBottomDeclaration.Shorthands,
                    longhands: BorderBottomDeclaration.Longhands)
            },
            {
                BorderDeclaration.Name, new DeclarationInfo(
                    name: BorderDeclaration.Name,
                    converter: BorderDeclaration.Converter,
                    initialValue: BorderDeclaration.InitialValue,
                    flags: BorderDeclaration.Flags,
                    longhands: BorderDeclaration.Longhands)
            },
            {
                ResizeDeclaration.Name, new DeclarationInfo(
                    name: ResizeDeclaration.Name,
                    converter: ResizeDeclaration.Converter,
                    initialValue: ResizeDeclaration.InitialValue,
                    flags: ResizeDeclaration.Flags)
            },
            {
                RotateDeclaration.Name, new DeclarationInfo(
                    name: RotateDeclaration.Name,
                    converter: RotateDeclaration.Converter,
                    initialValue: RotateDeclaration.InitialValue,
                    flags: RotateDeclaration.Flags)
            },
            {
                RubyAlignDeclaration.Name, new DeclarationInfo(
                    name: RubyAlignDeclaration.Name,
                    converter: RubyAlignDeclaration.Converter,
                    initialValue: RubyAlignDeclaration.InitialValue,
                    flags: RubyAlignDeclaration.Flags)
            },
            {
                RubyOverhangDeclaration.Name, new DeclarationInfo(
                    name: RubyOverhangDeclaration.Name,
                    converter: RubyOverhangDeclaration.Converter,
                    initialValue: RubyOverhangDeclaration.InitialValue,
                    flags: RubyOverhangDeclaration.Flags)
            },
            {
                RubyPositionDeclaration.Name, new DeclarationInfo(
                    name: RubyPositionDeclaration.Name,
                    converter: RubyPositionDeclaration.Converter,
                    initialValue: RubyPositionDeclaration.InitialValue,
                    flags: RubyPositionDeclaration.Flags)
            },
            {
                ScaleDeclaration.Name, new DeclarationInfo(
                    name: ScaleDeclaration.Name,
                    converter: ScaleDeclaration.Converter,
                    initialValue: ScaleDeclaration.InitialValue,
                    flags: ScaleDeclaration.Flags)
            },
            {
                Scrollbar3dLightColorDeclaration.Name, new DeclarationInfo(
                    name: Scrollbar3dLightColorDeclaration.Name,
                    converter: Scrollbar3dLightColorDeclaration.Converter,
                    initialValue: Scrollbar3dLightColorDeclaration.InitialValue,
                    flags: Scrollbar3dLightColorDeclaration.Flags)
            },
            {
                ScrollbarArrowColorDeclaration.Name, new DeclarationInfo(
                    name: ScrollbarArrowColorDeclaration.Name,
                    converter: ScrollbarArrowColorDeclaration.Converter,
                    initialValue: ScrollbarArrowColorDeclaration.InitialValue,
                    flags: ScrollbarArrowColorDeclaration.Flags)
            },
            {
                ScrollbarBaseColorDeclaration.Name, new DeclarationInfo(
                    name: ScrollbarBaseColorDeclaration.Name,
                    converter: ScrollbarBaseColorDeclaration.Converter,
                    initialValue: ScrollbarBaseColorDeclaration.InitialValue,
                    flags: ScrollbarBaseColorDeclaration.Flags)
            },
            {
                ScrollbarDarkshadowColorDeclaration.Name, new DeclarationInfo(
                    name: ScrollbarDarkshadowColorDeclaration.Name,
                    converter: ScrollbarDarkshadowColorDeclaration.Converter,
                    initialValue: ScrollbarDarkshadowColorDeclaration.InitialValue,
                    flags: ScrollbarDarkshadowColorDeclaration.Flags)
            },
            {
                ScrollbarFaceColorDeclaration.Name, new DeclarationInfo(
                    name: ScrollbarFaceColorDeclaration.Name,
                    converter: ScrollbarFaceColorDeclaration.Converter,
                    initialValue: ScrollbarFaceColorDeclaration.InitialValue,
                    flags: ScrollbarFaceColorDeclaration.Flags)
            },
            {
                ScrollbarHighlightColorDeclaration.Name, new DeclarationInfo(
                    name: ScrollbarHighlightColorDeclaration.Name,
                    converter: ScrollbarHighlightColorDeclaration.Converter,
                    initialValue: ScrollbarHighlightColorDeclaration.InitialValue,
                    flags: ScrollbarHighlightColorDeclaration.Flags)
            },
            {
                ScrollbarShadowColorDeclaration.Name, new DeclarationInfo(
                    name: ScrollbarShadowColorDeclaration.Name,
                    converter: ScrollbarShadowColorDeclaration.Converter,
                    initialValue: ScrollbarShadowColorDeclaration.InitialValue,
                    flags: ScrollbarShadowColorDeclaration.Flags)
            },
            {
                ScrollbarTrackColorDeclaration.Name, new DeclarationInfo(
                    name: ScrollbarTrackColorDeclaration.Name,
                    converter: ScrollbarTrackColorDeclaration.Converter,
                    initialValue: ScrollbarTrackColorDeclaration.InitialValue,
                    flags: ScrollbarTrackColorDeclaration.Flags)
            },
            {
                ScrollbarWidthDeclaration.Name, new DeclarationInfo(
                    name: ScrollbarWidthDeclaration.Name,
                    converter: ScrollbarWidthDeclaration.Converter,
                    initialValue: ScrollbarWidthDeclaration.InitialValue,
                    flags: ScrollbarWidthDeclaration.Flags)
            },
            {
                ScrollbarColorDeclaration.Name, new DeclarationInfo(
                    name: ScrollbarColorDeclaration.Name,
                    converter: ScrollbarColorDeclaration.Converter,
                    initialValue: ScrollbarColorDeclaration.InitialValue,
                    flags: ScrollbarColorDeclaration.Flags)
            },
            {
                ScrollbarGutterDeclaration.Name, new DeclarationInfo(
                    name: ScrollbarGutterDeclaration.Name,
                    converter: ScrollbarGutterDeclaration.Converter,
                    initialValue: ScrollbarGutterDeclaration.InitialValue,
                    flags: ScrollbarGutterDeclaration.Flags)
            },
            {
                PointerEventsDeclaration.Name, new DeclarationInfo(
                    name: PointerEventsDeclaration.Name,
                    converter: PointerEventsDeclaration.Converter,
                    initialValue: PointerEventsDeclaration.InitialValue,
                    flags: PointerEventsDeclaration.Flags)
            },
            {
                OrderDeclaration.Name, new DeclarationInfo(
                    name: OrderDeclaration.Name,
                    converter: OrderDeclaration.Converter,
                    initialValue: OrderDeclaration.InitialValue,
                    flags: OrderDeclaration.Flags)
            },
            {
                FlexShrinkDeclaration.Name, new DeclarationInfo(
                    name: FlexShrinkDeclaration.Name,
                    converter: FlexShrinkDeclaration.Converter,
                    initialValue: FlexShrinkDeclaration.InitialValue,
                    shorthands: FlexShrinkDeclaration.Shorthands,
                    flags: FlexShrinkDeclaration.Flags)
            },
            {
                FlexGrowDeclaration.Name, new DeclarationInfo(
                    name: FlexGrowDeclaration.Name,
                    converter: FlexGrowDeclaration.Converter,
                    initialValue: FlexGrowDeclaration.InitialValue,
                    shorthands: FlexGrowDeclaration.Shorthands,
                    flags: FlexGrowDeclaration.Flags)
            },
            {
                FlexBasisDeclaration.Name, new DeclarationInfo(
                    name: FlexBasisDeclaration.Name,
                    converter: FlexBasisDeclaration.Converter,
                    initialValue: FlexBasisDeclaration.InitialValue,
                    shorthands: FlexBasisDeclaration.Shorthands,
                    flags: FlexBasisDeclaration.Flags)
            },
            {
                JustifyContentDeclaration.Name, new DeclarationInfo(
                    name: JustifyContentDeclaration.Name,
                    converter: JustifyContentDeclaration.Converter,
                    initialValue: JustifyContentDeclaration.InitialValue,
                    flags: JustifyContentDeclaration.Flags)
            },
            {
                AlignContentDeclaration.Name, new DeclarationInfo(
                    name: AlignContentDeclaration.Name,
                    converter: AlignContentDeclaration.Converter,
                    initialValue: AlignContentDeclaration.InitialValue,
                    flags: AlignContentDeclaration.Flags)
            },
            {
                AlignSelfDeclaration.Name, new DeclarationInfo(
                    name: AlignSelfDeclaration.Name,
                    converter: AlignSelfDeclaration.Converter,
                    initialValue: AlignSelfDeclaration.InitialValue,
                    flags: AlignSelfDeclaration.Flags)
            },
            {
                AlignItemsDeclaration.Name, new DeclarationInfo(
                    name: AlignItemsDeclaration.Name,
                    converter: AlignItemsDeclaration.Converter,
                    initialValue: AlignItemsDeclaration.InitialValue,
                    flags: AlignItemsDeclaration.Flags)
            },
            {
                JustifyItemsDeclaration.Name, new DeclarationInfo(
                    name: JustifyItemsDeclaration.Name,
                    converter: JustifyItemsDeclaration.Converter,
                    initialValue: JustifyItemsDeclaration.InitialValue,
                    flags: JustifyItemsDeclaration.Flags)
            },
            {
                JustifySelfDeclaration.Name, new DeclarationInfo(
                    name: JustifySelfDeclaration.Name,
                    converter: JustifySelfDeclaration.Converter,
                    initialValue: JustifySelfDeclaration.InitialValue,
                    flags: JustifySelfDeclaration.Flags)
            },
            {
                PlaceContentDeclaration.Name, new DeclarationInfo(
                    name: PlaceContentDeclaration.Name,
                    converter: PlaceContentDeclaration.Converter,
                    longhands: PlaceContentDeclaration.Longhands,
                    flags: PlaceContentDeclaration.Flags)
            },
            {
                PlaceItemsDeclaration.Name, new DeclarationInfo(
                    name: PlaceItemsDeclaration.Name,
                    converter: PlaceItemsDeclaration.Converter,
                    longhands: PlaceItemsDeclaration.Longhands,
                    flags: PlaceItemsDeclaration.Flags)
            },
            {
                PlaceSelfDeclaration.Name, new DeclarationInfo(
                    name: PlaceSelfDeclaration.Name,
                    converter: PlaceSelfDeclaration.Converter,
                    longhands: PlaceSelfDeclaration.Longhands,
                    flags: PlaceSelfDeclaration.Flags)
            },
            {
                FlexDirectionDeclaration.Name, new DeclarationInfo(
                    name: FlexDirectionDeclaration.Name,
                    converter: FlexDirectionDeclaration.Converter,
                    initialValue: FlexDirectionDeclaration.InitialValue,
                    shorthands: FlexDirectionDeclaration.Shorthands,
                    flags: FlexDirectionDeclaration.Flags)
            },
            {
                FlexWrapDeclaration.Name, new DeclarationInfo(
                    name: FlexWrapDeclaration.Name,
                    converter: FlexWrapDeclaration.Converter,
                    initialValue: FlexWrapDeclaration.InitialValue,
                    shorthands: FlexWrapDeclaration.Shorthands,
                    flags: FlexWrapDeclaration.Flags)
            },
            {
                FlexDeclaration.Name, new DeclarationInfo(
                    name: FlexDeclaration.Name,
                    converter: FlexDeclaration.Converter,
                    initialValue: FlexDeclaration.InitialValue,
                    longhands: FlexDeclaration.Longhands,
                    flags: FlexDeclaration.Flags)
            },
            {
                FlexFlowDeclaration.Name, new DeclarationInfo(
                    name: FlexFlowDeclaration.Name,
                    converter: FlexFlowDeclaration.Converter,
                    initialValue: FlexFlowDeclaration.InitialValue,
                    longhands: FlexFlowDeclaration.Longhands,
                    flags: FlexFlowDeclaration.Flags)
            },
            {
                GridTemplateColumnsDeclaration.Name, new DeclarationInfo(
                    name: GridTemplateColumnsDeclaration.Name,
                    converter: GridTemplateColumnsDeclaration.Converter,
                    initialValue: GridTemplateColumnsDeclaration.InitialValue,
                    shorthands: GridTemplateAreasDeclaration.Shorthands,
                    flags: GridTemplateColumnsDeclaration.Flags)
            },
            {
                GridTemplateRowsDeclaration.Name, new DeclarationInfo(
                    name: GridTemplateRowsDeclaration.Name,
                    converter: GridTemplateRowsDeclaration.Converter,
                    initialValue: GridTemplateRowsDeclaration.InitialValue,
                    shorthands: GridTemplateAreasDeclaration.Shorthands,
                    flags: GridTemplateRowsDeclaration.Flags)
            },
            {
                GridTemplateAreasDeclaration.Name, new DeclarationInfo(
                    name: GridTemplateAreasDeclaration.Name,
                    converter: GridTemplateAreasDeclaration.Converter,
                    initialValue: GridTemplateAreasDeclaration.InitialValue,
                    shorthands: GridTemplateAreasDeclaration.Shorthands,
                    flags: GridTemplateAreasDeclaration.Flags)
            },
            {
                GridTemplateDeclaration.Name, new DeclarationInfo(
                    name: GridTemplateDeclaration.Name,
                    converter: GridTemplateDeclaration.Converter,
                    initialValue: GridTemplateDeclaration.InitialValue,
                    longhands: GridTemplateDeclaration.Longhands,
                    flags: GridTemplateDeclaration.Flags)
            },
            {
                GridAutoColumnsDeclaration.Name, new DeclarationInfo(
                    name: GridAutoColumnsDeclaration.Name,
                    converter: GridAutoColumnsDeclaration.Converter,
                    initialValue: GridAutoColumnsDeclaration.InitialValue,
                    flags: GridAutoColumnsDeclaration.Flags)
            },
            {
                GridAutoRowsDeclaration.Name, new DeclarationInfo(
                    name: GridAutoRowsDeclaration.Name,
                    converter: GridAutoRowsDeclaration.Converter,
                    initialValue: GridAutoRowsDeclaration.InitialValue,
                    flags: GridAutoRowsDeclaration.Flags)
            },
            {
                GridAutoFlowDeclaration.Name, new DeclarationInfo(
                    name: GridAutoFlowDeclaration.Name,
                    converter: GridAutoFlowDeclaration.Converter,
                    initialValue: GridAutoFlowDeclaration.InitialValue,
                    flags: GridAutoFlowDeclaration.Flags)
            },
            {
                GridDeclaration.Name, new DeclarationInfo(
                    name: GridDeclaration.Name,
                    converter: GridDeclaration.Converter,
                    initialValue: GridDeclaration.InitialValue,
                    longhands: GridDeclaration.Longhands,
                    flags: GridDeclaration.Flags)
            },
            {
                GridRowStartDeclaration.Name, new DeclarationInfo(
                    name: GridRowStartDeclaration.Name,
                    converter: GridRowStartDeclaration.Converter,
                    initialValue: GridRowStartDeclaration.InitialValue,
                    shorthands: GridRowStartDeclaration.Shorthands,
                    flags: GridRowStartDeclaration.Flags)
            },
            {
                GridColumnStartDeclaration.Name, new DeclarationInfo(
                    name: GridColumnStartDeclaration.Name,
                    converter: GridColumnStartDeclaration.Converter,
                    initialValue: GridColumnStartDeclaration.InitialValue,
                    shorthands: GridColumnStartDeclaration.Shorthands,
                    flags: GridColumnStartDeclaration.Flags)
            },
            {
                GridRowEndDeclaration.Name, new DeclarationInfo(
                    name: GridRowEndDeclaration.Name,
                    converter: GridRowEndDeclaration.Converter,
                    initialValue: GridRowEndDeclaration.InitialValue,
                    shorthands: GridRowEndDeclaration.Shorthands,
                    flags: GridRowEndDeclaration.Flags)
            },
            {
                GridColumnEndDeclaration.Name, new DeclarationInfo(
                    name: GridColumnEndDeclaration.Name,
                    converter: GridColumnEndDeclaration.Converter,
                    initialValue: GridColumnEndDeclaration.InitialValue,
                    shorthands: GridColumnEndDeclaration.Shorthands,
                    flags: GridColumnEndDeclaration.Flags)
            },
            {
                GridRowDeclaration.Name, new DeclarationInfo(
                    name: GridRowDeclaration.Name,
                    converter: GridRowDeclaration.Converter,
                    initialValue: GridRowDeclaration.InitialValue,
                    longhands: GridRowDeclaration.Longhands,
                    flags: GridRowDeclaration.Flags)
            },
            {
                GridColumnDeclaration.Name, new DeclarationInfo(
                    name: GridColumnDeclaration.Name,
                    converter: GridColumnDeclaration.Converter,
                    initialValue: GridColumnDeclaration.InitialValue,
                    longhands: GridColumnDeclaration.Longhands,
                    flags: GridColumnDeclaration.Flags)
            },
            {
                GridAreaDeclaration.Name, new DeclarationInfo(
                    name: GridAreaDeclaration.Name,
                    converter: GridAreaDeclaration.Converter,
                    initialValue: GridAreaDeclaration.InitialValue,
                    longhands: GridAreaDeclaration.Longhands,
                    flags: GridAreaDeclaration.Flags)
            },
            {
                GridRowGapDeclaration.Name, new DeclarationInfo(
                    name: GridRowGapDeclaration.Name,
                    converter: GridRowGapDeclaration.Converter,
                    initialValue: GridRowGapDeclaration.InitialValue,
                    shorthands: GridRowGapDeclaration.Shorthands,
                    flags: GridRowGapDeclaration.Flags)
            },
            {
                GridColumnGapDeclaration.Name, new DeclarationInfo(
                    name: GridColumnGapDeclaration.Name,
                    converter: GridColumnGapDeclaration.Converter,
                    initialValue: GridColumnGapDeclaration.InitialValue,
                    shorthands: GridColumnGapDeclaration.Shorthands,
                    flags: GridColumnGapDeclaration.Flags)
            },
            {
                GridGapDeclaration.Name, new DeclarationInfo(
                    name: GridGapDeclaration.Name,
                    converter: GridGapDeclaration.Converter,
                    initialValue: GridGapDeclaration.InitialValue,
                    longhands: GridGapDeclaration.Longhands,
                    flags: GridGapDeclaration.Flags)
            },
            {
                FillDeclaration.Name, new DeclarationInfo(
                    name: FillDeclaration.Name,
                    converter: FillDeclaration.Converter,
                    initialValue: FillDeclaration.InitialValue,
                    flags: FillDeclaration.Flags)
            },
            {
                ScrollSnapTypeDeclaration.Name, new DeclarationInfo(
                    name: ScrollSnapTypeDeclaration.Name,
                    converter: ScrollSnapTypeDeclaration.Converter,
                    initialValue: ScrollSnapTypeDeclaration.InitialValue,
                    flags: ScrollSnapTypeDeclaration.Flags)
            },
            // Scroll behavior and snap stop
            {
                ScrollBehaviorDeclaration.Name, new DeclarationInfo(
                    name: ScrollBehaviorDeclaration.Name,
                    converter: ScrollBehaviorDeclaration.Converter,
                    initialValue: ScrollBehaviorDeclaration.InitialValue,
                    flags: ScrollBehaviorDeclaration.Flags)
            },
            {
                ScrollSnapStopDeclaration.Name, new DeclarationInfo(
                    name: ScrollSnapStopDeclaration.Name,
                    converter: ScrollSnapStopDeclaration.Converter,
                    initialValue: ScrollSnapStopDeclaration.InitialValue,
                    flags: ScrollSnapStopDeclaration.Flags)
            },
            // Scroll margin — physical shorthand + sides
            {
                ScrollMarginDeclaration.Name, new DeclarationInfo(
                    name: ScrollMarginDeclaration.Name,
                    converter: ScrollMarginDeclaration.Converter,
                    initialValue: ScrollMarginDeclaration.InitialValue,
                    flags: ScrollMarginDeclaration.Flags,
                    longhands: ScrollMarginDeclaration.Longhands)
            },
            {
                ScrollMarginTopDeclaration.Name, new DeclarationInfo(
                    name: ScrollMarginTopDeclaration.Name,
                    converter: ScrollMarginTopDeclaration.Converter,
                    initialValue: ScrollMarginTopDeclaration.InitialValue,
                    flags: ScrollMarginTopDeclaration.Flags,
                    shorthands: ScrollMarginTopDeclaration.Shorthands)
            },
            {
                ScrollMarginRightDeclaration.Name, new DeclarationInfo(
                    name: ScrollMarginRightDeclaration.Name,
                    converter: ScrollMarginRightDeclaration.Converter,
                    initialValue: ScrollMarginRightDeclaration.InitialValue,
                    flags: ScrollMarginRightDeclaration.Flags,
                    shorthands: ScrollMarginRightDeclaration.Shorthands)
            },
            {
                ScrollMarginBottomDeclaration.Name, new DeclarationInfo(
                    name: ScrollMarginBottomDeclaration.Name,
                    converter: ScrollMarginBottomDeclaration.Converter,
                    initialValue: ScrollMarginBottomDeclaration.InitialValue,
                    flags: ScrollMarginBottomDeclaration.Flags,
                    shorthands: ScrollMarginBottomDeclaration.Shorthands)
            },
            {
                ScrollMarginLeftDeclaration.Name, new DeclarationInfo(
                    name: ScrollMarginLeftDeclaration.Name,
                    converter: ScrollMarginLeftDeclaration.Converter,
                    initialValue: ScrollMarginLeftDeclaration.InitialValue,
                    flags: ScrollMarginLeftDeclaration.Flags,
                    shorthands: ScrollMarginLeftDeclaration.Shorthands)
            },
            // Scroll margin — logical block
            {
                ScrollMarginBlockDeclaration.Name, new DeclarationInfo(
                    name: ScrollMarginBlockDeclaration.Name,
                    converter: ScrollMarginBlockDeclaration.Converter,
                    initialValue: ScrollMarginBlockDeclaration.InitialValue,
                    flags: ScrollMarginBlockDeclaration.Flags,
                    longhands: ScrollMarginBlockDeclaration.Longhands)
            },
            {
                ScrollMarginBlockStartDeclaration.Name, new DeclarationInfo(
                    name: ScrollMarginBlockStartDeclaration.Name,
                    converter: ScrollMarginBlockStartDeclaration.Converter,
                    initialValue: ScrollMarginBlockStartDeclaration.InitialValue,
                    flags: ScrollMarginBlockStartDeclaration.Flags,
                    shorthands: ScrollMarginBlockStartDeclaration.Shorthands)
            },
            {
                ScrollMarginBlockEndDeclaration.Name, new DeclarationInfo(
                    name: ScrollMarginBlockEndDeclaration.Name,
                    converter: ScrollMarginBlockEndDeclaration.Converter,
                    initialValue: ScrollMarginBlockEndDeclaration.InitialValue,
                    flags: ScrollMarginBlockEndDeclaration.Flags,
                    shorthands: ScrollMarginBlockEndDeclaration.Shorthands)
            },
            // Scroll margin — logical inline
            {
                ScrollMarginInlineDeclaration.Name, new DeclarationInfo(
                    name: ScrollMarginInlineDeclaration.Name,
                    converter: ScrollMarginInlineDeclaration.Converter,
                    initialValue: ScrollMarginInlineDeclaration.InitialValue,
                    flags: ScrollMarginInlineDeclaration.Flags,
                    longhands: ScrollMarginInlineDeclaration.Longhands)
            },
            {
                ScrollMarginInlineStartDeclaration.Name, new DeclarationInfo(
                    name: ScrollMarginInlineStartDeclaration.Name,
                    converter: ScrollMarginInlineStartDeclaration.Converter,
                    initialValue: ScrollMarginInlineStartDeclaration.InitialValue,
                    flags: ScrollMarginInlineStartDeclaration.Flags,
                    shorthands: ScrollMarginInlineStartDeclaration.Shorthands)
            },
            {
                ScrollMarginInlineEndDeclaration.Name, new DeclarationInfo(
                    name: ScrollMarginInlineEndDeclaration.Name,
                    converter: ScrollMarginInlineEndDeclaration.Converter,
                    initialValue: ScrollMarginInlineEndDeclaration.InitialValue,
                    flags: ScrollMarginInlineEndDeclaration.Flags,
                    shorthands: ScrollMarginInlineEndDeclaration.Shorthands)
            },
            // CSS Shapes
            {
                ShapeOutsideDeclaration.Name, new DeclarationInfo(
                    name: ShapeOutsideDeclaration.Name,
                    converter: ShapeOutsideDeclaration.Converter,
                    initialValue: ShapeOutsideDeclaration.InitialValue,
                    flags: ShapeOutsideDeclaration.Flags)
            },
            {
                ShapeMarginDeclaration.Name, new DeclarationInfo(
                    name: ShapeMarginDeclaration.Name,
                    converter: ShapeMarginDeclaration.Converter,
                    initialValue: ShapeMarginDeclaration.InitialValue,
                    flags: ShapeMarginDeclaration.Flags)
            },
            {
                ShapeImageThresholdDeclaration.Name, new DeclarationInfo(
                    name: ShapeImageThresholdDeclaration.Name,
                    converter: ShapeImageThresholdDeclaration.Converter,
                    initialValue: ShapeImageThresholdDeclaration.InitialValue,
                    flags: ShapeImageThresholdDeclaration.Flags)
            },
            {
                ShapeRenderingDeclaration.Name, new DeclarationInfo(
                    name: ShapeRenderingDeclaration.Name,
                    converter: ShapeRenderingDeclaration.Converter,
                    initialValue: ShapeRenderingDeclaration.InitialValue,
                    flags: ShapeRenderingDeclaration.Flags)
            },
            // Scroll padding — physical shorthand + sides
            {
                ScrollPaddingDeclaration.Name, new DeclarationInfo(
                    name: ScrollPaddingDeclaration.Name,
                    converter: ScrollPaddingDeclaration.Converter,
                    initialValue: ScrollPaddingDeclaration.InitialValue,
                    flags: ScrollPaddingDeclaration.Flags,
                    longhands: ScrollPaddingDeclaration.Longhands)
            },
            {
                ScrollPaddingTopDeclaration.Name, new DeclarationInfo(
                    name: ScrollPaddingTopDeclaration.Name,
                    converter: ScrollPaddingTopDeclaration.Converter,
                    initialValue: ScrollPaddingTopDeclaration.InitialValue,
                    flags: ScrollPaddingTopDeclaration.Flags,
                    shorthands: ScrollPaddingTopDeclaration.Shorthands)
            },
            {
                ScrollPaddingRightDeclaration.Name, new DeclarationInfo(
                    name: ScrollPaddingRightDeclaration.Name,
                    converter: ScrollPaddingRightDeclaration.Converter,
                    initialValue: ScrollPaddingRightDeclaration.InitialValue,
                    flags: ScrollPaddingRightDeclaration.Flags,
                    shorthands: ScrollPaddingRightDeclaration.Shorthands)
            },
            {
                ScrollPaddingBottomDeclaration.Name, new DeclarationInfo(
                    name: ScrollPaddingBottomDeclaration.Name,
                    converter: ScrollPaddingBottomDeclaration.Converter,
                    initialValue: ScrollPaddingBottomDeclaration.InitialValue,
                    flags: ScrollPaddingBottomDeclaration.Flags,
                    shorthands: ScrollPaddingBottomDeclaration.Shorthands)
            },
            {
                ScrollPaddingLeftDeclaration.Name, new DeclarationInfo(
                    name: ScrollPaddingLeftDeclaration.Name,
                    converter: ScrollPaddingLeftDeclaration.Converter,
                    initialValue: ScrollPaddingLeftDeclaration.InitialValue,
                    flags: ScrollPaddingLeftDeclaration.Flags,
                    shorthands: ScrollPaddingLeftDeclaration.Shorthands)
            },
            // Scroll padding — logical block
            {
                ScrollPaddingBlockDeclaration.Name, new DeclarationInfo(
                    name: ScrollPaddingBlockDeclaration.Name,
                    converter: ScrollPaddingBlockDeclaration.Converter,
                    initialValue: ScrollPaddingBlockDeclaration.InitialValue,
                    flags: ScrollPaddingBlockDeclaration.Flags,
                    longhands: ScrollPaddingBlockDeclaration.Longhands)
            },
            {
                ScrollPaddingBlockStartDeclaration.Name, new DeclarationInfo(
                    name: ScrollPaddingBlockStartDeclaration.Name,
                    converter: ScrollPaddingBlockStartDeclaration.Converter,
                    initialValue: ScrollPaddingBlockStartDeclaration.InitialValue,
                    flags: ScrollPaddingBlockStartDeclaration.Flags,
                    shorthands: ScrollPaddingBlockStartDeclaration.Shorthands)
            },
            {
                ScrollPaddingBlockEndDeclaration.Name, new DeclarationInfo(
                    name: ScrollPaddingBlockEndDeclaration.Name,
                    converter: ScrollPaddingBlockEndDeclaration.Converter,
                    initialValue: ScrollPaddingBlockEndDeclaration.InitialValue,
                    flags: ScrollPaddingBlockEndDeclaration.Flags,
                    shorthands: ScrollPaddingBlockEndDeclaration.Shorthands)
            },
            // Scroll padding — logical inline
            {
                ScrollPaddingInlineDeclaration.Name, new DeclarationInfo(
                    name: ScrollPaddingInlineDeclaration.Name,
                    converter: ScrollPaddingInlineDeclaration.Converter,
                    initialValue: ScrollPaddingInlineDeclaration.InitialValue,
                    flags: ScrollPaddingInlineDeclaration.Flags,
                    longhands: ScrollPaddingInlineDeclaration.Longhands)
            },
            {
                ScrollPaddingInlineStartDeclaration.Name, new DeclarationInfo(
                    name: ScrollPaddingInlineStartDeclaration.Name,
                    converter: ScrollPaddingInlineStartDeclaration.Converter,
                    initialValue: ScrollPaddingInlineStartDeclaration.InitialValue,
                    flags: ScrollPaddingInlineStartDeclaration.Flags,
                    shorthands: ScrollPaddingInlineStartDeclaration.Shorthands)
            },
            {
                ScrollPaddingInlineEndDeclaration.Name, new DeclarationInfo(
                    name: ScrollPaddingInlineEndDeclaration.Name,
                    converter: ScrollPaddingInlineEndDeclaration.Converter,
                    initialValue: ScrollPaddingInlineEndDeclaration.InitialValue,
                    flags: ScrollPaddingInlineEndDeclaration.Flags,
                    shorthands: ScrollPaddingInlineEndDeclaration.Shorthands)
            },
            // Overscroll behavior
            {
                OverscrollBehaviorDeclaration.Name, new DeclarationInfo(
                    name: OverscrollBehaviorDeclaration.Name,
                    converter: OverscrollBehaviorDeclaration.Converter,
                    initialValue: OverscrollBehaviorDeclaration.InitialValue,
                    flags: OverscrollBehaviorDeclaration.Flags,
                    longhands: OverscrollBehaviorDeclaration.Longhands)
            },
            {
                OverscrollBehaviorXDeclaration.Name, new DeclarationInfo(
                    name: OverscrollBehaviorXDeclaration.Name,
                    converter: OverscrollBehaviorXDeclaration.Converter,
                    initialValue: OverscrollBehaviorXDeclaration.InitialValue,
                    flags: OverscrollBehaviorXDeclaration.Flags,
                    shorthands: OverscrollBehaviorXDeclaration.Shorthands)
            },
            {
                OverscrollBehaviorYDeclaration.Name, new DeclarationInfo(
                    name: OverscrollBehaviorYDeclaration.Name,
                    converter: OverscrollBehaviorYDeclaration.Converter,
                    initialValue: OverscrollBehaviorYDeclaration.InitialValue,
                    flags: OverscrollBehaviorYDeclaration.Flags,
                    shorthands: OverscrollBehaviorYDeclaration.Shorthands)
            },
            {
                OverscrollBehaviorBlockDeclaration.Name, new DeclarationInfo(
                    name: OverscrollBehaviorBlockDeclaration.Name,
                    converter: OverscrollBehaviorBlockDeclaration.Converter,
                    initialValue: OverscrollBehaviorBlockDeclaration.InitialValue,
                    flags: OverscrollBehaviorBlockDeclaration.Flags)
            },
            {
                OverscrollBehaviorInlineDeclaration.Name, new DeclarationInfo(
                    name: OverscrollBehaviorInlineDeclaration.Name,
                    converter: OverscrollBehaviorInlineDeclaration.Converter,
                    initialValue: OverscrollBehaviorInlineDeclaration.InitialValue,
                    flags: OverscrollBehaviorInlineDeclaration.Flags)
            },
            {
                IsolationDeclaration.Name, new DeclarationInfo(
                    name: IsolationDeclaration.Name,
                    converter: IsolationDeclaration.Converter,
                    initialValue: IsolationDeclaration.InitialValue,
                    flags: IsolationDeclaration.Flags)
            },
            // CSS Logical Properties — inset
            {
                InsetDeclaration.Name, new DeclarationInfo(
                    name: InsetDeclaration.Name,
                    converter: InsetDeclaration.Converter,
                    initialValue: InsetDeclaration.InitialValue,
                    flags: InsetDeclaration.Flags,
                    longhands: InsetDeclaration.Longhands)
            },
            {
                InsetBlockDeclaration.Name, new DeclarationInfo(
                    name: InsetBlockDeclaration.Name,
                    converter: InsetBlockDeclaration.Converter,
                    initialValue: InsetBlockDeclaration.InitialValue,
                    flags: InsetBlockDeclaration.Flags,
                    longhands: InsetBlockDeclaration.Longhands)
            },
            {
                InsetBlockStartDeclaration.Name, new DeclarationInfo(
                    name: InsetBlockStartDeclaration.Name,
                    converter: InsetBlockStartDeclaration.Converter,
                    initialValue: InsetBlockStartDeclaration.InitialValue,
                    flags: InsetBlockStartDeclaration.Flags,
                    shorthands: InsetBlockStartDeclaration.Shorthands)
            },
            {
                InsetBlockEndDeclaration.Name, new DeclarationInfo(
                    name: InsetBlockEndDeclaration.Name,
                    converter: InsetBlockEndDeclaration.Converter,
                    initialValue: InsetBlockEndDeclaration.InitialValue,
                    flags: InsetBlockEndDeclaration.Flags,
                    shorthands: InsetBlockEndDeclaration.Shorthands)
            },
            {
                InsetInlineDeclaration.Name, new DeclarationInfo(
                    name: InsetInlineDeclaration.Name,
                    converter: InsetInlineDeclaration.Converter,
                    initialValue: InsetInlineDeclaration.InitialValue,
                    flags: InsetInlineDeclaration.Flags,
                    longhands: InsetInlineDeclaration.Longhands)
            },
            {
                InsetInlineStartDeclaration.Name, new DeclarationInfo(
                    name: InsetInlineStartDeclaration.Name,
                    converter: InsetInlineStartDeclaration.Converter,
                    initialValue: InsetInlineStartDeclaration.InitialValue,
                    flags: InsetInlineStartDeclaration.Flags,
                    shorthands: InsetInlineStartDeclaration.Shorthands)
            },
            {
                InsetInlineEndDeclaration.Name, new DeclarationInfo(
                    name: InsetInlineEndDeclaration.Name,
                    converter: InsetInlineEndDeclaration.Converter,
                    initialValue: InsetInlineEndDeclaration.InitialValue,
                    flags: InsetInlineEndDeclaration.Flags,
                    shorthands: InsetInlineEndDeclaration.Shorthands)
            },
            // CSS Logical Properties — border-block
            {
                BorderBlockDeclaration.Name, new DeclarationInfo(
                    name: BorderBlockDeclaration.Name,
                    converter: BorderBlockDeclaration.Converter,
                    initialValue: BorderBlockDeclaration.InitialValue,
                    flags: BorderBlockDeclaration.Flags,
                    longhands: BorderBlockDeclaration.Longhands)
            },
            {
                BorderBlockStartDeclaration.Name, new DeclarationInfo(
                    name: BorderBlockStartDeclaration.Name,
                    converter: BorderBlockStartDeclaration.Converter,
                    initialValue: BorderBlockStartDeclaration.InitialValue,
                    flags: BorderBlockStartDeclaration.Flags,
                    shorthands: BorderBlockStartDeclaration.Shorthands,
                    longhands: BorderBlockStartDeclaration.Longhands)
            },
            {
                BorderBlockEndDeclaration.Name, new DeclarationInfo(
                    name: BorderBlockEndDeclaration.Name,
                    converter: BorderBlockEndDeclaration.Converter,
                    initialValue: BorderBlockEndDeclaration.InitialValue,
                    flags: BorderBlockEndDeclaration.Flags,
                    shorthands: BorderBlockEndDeclaration.Shorthands,
                    longhands: BorderBlockEndDeclaration.Longhands)
            },
            {
                BorderBlockColorDeclaration.Name, new DeclarationInfo(
                    name: BorderBlockColorDeclaration.Name,
                    converter: BorderBlockColorDeclaration.Converter,
                    initialValue: BorderBlockColorDeclaration.InitialValue,
                    flags: BorderBlockColorDeclaration.Flags,
                    shorthands: BorderBlockColorDeclaration.Shorthands,
                    longhands: BorderBlockColorDeclaration.Longhands)
            },
            {
                BorderBlockStyleDeclaration.Name, new DeclarationInfo(
                    name: BorderBlockStyleDeclaration.Name,
                    converter: BorderBlockStyleDeclaration.Converter,
                    initialValue: BorderBlockStyleDeclaration.InitialValue,
                    flags: BorderBlockStyleDeclaration.Flags,
                    shorthands: BorderBlockStyleDeclaration.Shorthands,
                    longhands: BorderBlockStyleDeclaration.Longhands)
            },
            {
                BorderBlockWidthDeclaration.Name, new DeclarationInfo(
                    name: BorderBlockWidthDeclaration.Name,
                    converter: BorderBlockWidthDeclaration.Converter,
                    initialValue: BorderBlockWidthDeclaration.InitialValue,
                    flags: BorderBlockWidthDeclaration.Flags,
                    shorthands: BorderBlockWidthDeclaration.Shorthands,
                    longhands: BorderBlockWidthDeclaration.Longhands)
            },
            {
                BorderBlockStartColorDeclaration.Name, new DeclarationInfo(
                    name: BorderBlockStartColorDeclaration.Name,
                    converter: BorderBlockStartColorDeclaration.Converter,
                    initialValue: BorderBlockStartColorDeclaration.InitialValue,
                    flags: BorderBlockStartColorDeclaration.Flags,
                    shorthands: BorderBlockStartColorDeclaration.Shorthands)
            },
            {
                BorderBlockStartStyleDeclaration.Name, new DeclarationInfo(
                    name: BorderBlockStartStyleDeclaration.Name,
                    converter: BorderBlockStartStyleDeclaration.Converter,
                    initialValue: BorderBlockStartStyleDeclaration.InitialValue,
                    flags: BorderBlockStartStyleDeclaration.Flags,
                    shorthands: BorderBlockStartStyleDeclaration.Shorthands)
            },
            {
                BorderBlockStartWidthDeclaration.Name, new DeclarationInfo(
                    name: BorderBlockStartWidthDeclaration.Name,
                    converter: BorderBlockStartWidthDeclaration.Converter,
                    initialValue: BorderBlockStartWidthDeclaration.InitialValue,
                    flags: BorderBlockStartWidthDeclaration.Flags,
                    shorthands: BorderBlockStartWidthDeclaration.Shorthands)
            },
            {
                BorderBlockEndColorDeclaration.Name, new DeclarationInfo(
                    name: BorderBlockEndColorDeclaration.Name,
                    converter: BorderBlockEndColorDeclaration.Converter,
                    initialValue: BorderBlockEndColorDeclaration.InitialValue,
                    flags: BorderBlockEndColorDeclaration.Flags,
                    shorthands: BorderBlockEndColorDeclaration.Shorthands)
            },
            {
                BorderBlockEndStyleDeclaration.Name, new DeclarationInfo(
                    name: BorderBlockEndStyleDeclaration.Name,
                    converter: BorderBlockEndStyleDeclaration.Converter,
                    initialValue: BorderBlockEndStyleDeclaration.InitialValue,
                    flags: BorderBlockEndStyleDeclaration.Flags,
                    shorthands: BorderBlockEndStyleDeclaration.Shorthands)
            },
            {
                BorderBlockEndWidthDeclaration.Name, new DeclarationInfo(
                    name: BorderBlockEndWidthDeclaration.Name,
                    converter: BorderBlockEndWidthDeclaration.Converter,
                    initialValue: BorderBlockEndWidthDeclaration.InitialValue,
                    flags: BorderBlockEndWidthDeclaration.Flags,
                    shorthands: BorderBlockEndWidthDeclaration.Shorthands)
            },
            // CSS Logical Properties — border-inline
            {
                BorderInlineDeclaration.Name, new DeclarationInfo(
                    name: BorderInlineDeclaration.Name,
                    converter: BorderInlineDeclaration.Converter,
                    initialValue: BorderInlineDeclaration.InitialValue,
                    flags: BorderInlineDeclaration.Flags,
                    longhands: BorderInlineDeclaration.Longhands)
            },
            {
                BorderInlineStartDeclaration.Name, new DeclarationInfo(
                    name: BorderInlineStartDeclaration.Name,
                    converter: BorderInlineStartDeclaration.Converter,
                    initialValue: BorderInlineStartDeclaration.InitialValue,
                    flags: BorderInlineStartDeclaration.Flags,
                    shorthands: BorderInlineStartDeclaration.Shorthands,
                    longhands: BorderInlineStartDeclaration.Longhands)
            },
            {
                BorderInlineEndDeclaration.Name, new DeclarationInfo(
                    name: BorderInlineEndDeclaration.Name,
                    converter: BorderInlineEndDeclaration.Converter,
                    initialValue: BorderInlineEndDeclaration.InitialValue,
                    flags: BorderInlineEndDeclaration.Flags,
                    shorthands: BorderInlineEndDeclaration.Shorthands,
                    longhands: BorderInlineEndDeclaration.Longhands)
            },
            {
                BorderInlineColorDeclaration.Name, new DeclarationInfo(
                    name: BorderInlineColorDeclaration.Name,
                    converter: BorderInlineColorDeclaration.Converter,
                    initialValue: BorderInlineColorDeclaration.InitialValue,
                    flags: BorderInlineColorDeclaration.Flags,
                    shorthands: BorderInlineColorDeclaration.Shorthands,
                    longhands: BorderInlineColorDeclaration.Longhands)
            },
            {
                BorderInlineStyleDeclaration.Name, new DeclarationInfo(
                    name: BorderInlineStyleDeclaration.Name,
                    converter: BorderInlineStyleDeclaration.Converter,
                    initialValue: BorderInlineStyleDeclaration.InitialValue,
                    flags: BorderInlineStyleDeclaration.Flags,
                    shorthands: BorderInlineStyleDeclaration.Shorthands,
                    longhands: BorderInlineStyleDeclaration.Longhands)
            },
            {
                BorderInlineWidthDeclaration.Name, new DeclarationInfo(
                    name: BorderInlineWidthDeclaration.Name,
                    converter: BorderInlineWidthDeclaration.Converter,
                    initialValue: BorderInlineWidthDeclaration.InitialValue,
                    flags: BorderInlineWidthDeclaration.Flags,
                    shorthands: BorderInlineWidthDeclaration.Shorthands,
                    longhands: BorderInlineWidthDeclaration.Longhands)
            },
            {
                BorderInlineStartColorDeclaration.Name, new DeclarationInfo(
                    name: BorderInlineStartColorDeclaration.Name,
                    converter: BorderInlineStartColorDeclaration.Converter,
                    initialValue: BorderInlineStartColorDeclaration.InitialValue,
                    flags: BorderInlineStartColorDeclaration.Flags,
                    shorthands: BorderInlineStartColorDeclaration.Shorthands)
            },
            {
                BorderInlineStartStyleDeclaration.Name, new DeclarationInfo(
                    name: BorderInlineStartStyleDeclaration.Name,
                    converter: BorderInlineStartStyleDeclaration.Converter,
                    initialValue: BorderInlineStartStyleDeclaration.InitialValue,
                    flags: BorderInlineStartStyleDeclaration.Flags,
                    shorthands: BorderInlineStartStyleDeclaration.Shorthands)
            },
            {
                BorderInlineStartWidthDeclaration.Name, new DeclarationInfo(
                    name: BorderInlineStartWidthDeclaration.Name,
                    converter: BorderInlineStartWidthDeclaration.Converter,
                    initialValue: BorderInlineStartWidthDeclaration.InitialValue,
                    flags: BorderInlineStartWidthDeclaration.Flags,
                    shorthands: BorderInlineStartWidthDeclaration.Shorthands)
            },
            {
                BorderInlineEndColorDeclaration.Name, new DeclarationInfo(
                    name: BorderInlineEndColorDeclaration.Name,
                    converter: BorderInlineEndColorDeclaration.Converter,
                    initialValue: BorderInlineEndColorDeclaration.InitialValue,
                    flags: BorderInlineEndColorDeclaration.Flags,
                    shorthands: BorderInlineEndColorDeclaration.Shorthands)
            },
            {
                BorderInlineEndStyleDeclaration.Name, new DeclarationInfo(
                    name: BorderInlineEndStyleDeclaration.Name,
                    converter: BorderInlineEndStyleDeclaration.Converter,
                    initialValue: BorderInlineEndStyleDeclaration.InitialValue,
                    flags: BorderInlineEndStyleDeclaration.Flags,
                    shorthands: BorderInlineEndStyleDeclaration.Shorthands)
            },
            {
                BorderInlineEndWidthDeclaration.Name, new DeclarationInfo(
                    name: BorderInlineEndWidthDeclaration.Name,
                    converter: BorderInlineEndWidthDeclaration.Converter,
                    initialValue: BorderInlineEndWidthDeclaration.InitialValue,
                    flags: BorderInlineEndWidthDeclaration.Flags,
                    shorthands: BorderInlineEndWidthDeclaration.Shorthands)
            },
            // CSS Logical Properties — logical border radii
            {
                BorderStartStartRadiusDeclaration.Name, new DeclarationInfo(
                    name: BorderStartStartRadiusDeclaration.Name,
                    converter: BorderStartStartRadiusDeclaration.Converter,
                    initialValue: BorderStartStartRadiusDeclaration.InitialValue,
                    flags: BorderStartStartRadiusDeclaration.Flags)
            },
            {
                BorderStartEndRadiusDeclaration.Name, new DeclarationInfo(
                    name: BorderStartEndRadiusDeclaration.Name,
                    converter: BorderStartEndRadiusDeclaration.Converter,
                    initialValue: BorderStartEndRadiusDeclaration.InitialValue,
                    flags: BorderStartEndRadiusDeclaration.Flags)
            },
            {
                BorderEndStartRadiusDeclaration.Name, new DeclarationInfo(
                    name: BorderEndStartRadiusDeclaration.Name,
                    converter: BorderEndStartRadiusDeclaration.Converter,
                    initialValue: BorderEndStartRadiusDeclaration.InitialValue,
                    flags: BorderEndStartRadiusDeclaration.Flags)
            },
            {
                BorderEndEndRadiusDeclaration.Name, new DeclarationInfo(
                    name: BorderEndEndRadiusDeclaration.Name,
                    converter: BorderEndEndRadiusDeclaration.Converter,
                    initialValue: BorderEndEndRadiusDeclaration.InitialValue,
                    flags: BorderEndEndRadiusDeclaration.Flags)
            },
            {
                ImageRenderingDeclaration.Name, new DeclarationInfo(
                    name: ImageRenderingDeclaration.Name,
                    converter: ImageRenderingDeclaration.Converter,
                    initialValue: ImageRenderingDeclaration.InitialValue,
                    flags: ImageRenderingDeclaration.Flags)
            },
            {
                ImageOrientationDeclaration.Name, new DeclarationInfo(
                    name: ImageOrientationDeclaration.Name,
                    converter: ImageOrientationDeclaration.Converter,
                    initialValue: ImageOrientationDeclaration.InitialValue,
                    flags: ImageOrientationDeclaration.Flags)
            },
            {
                ViewTransitionNameDeclaration.Name, new DeclarationInfo(
                    name: ViewTransitionNameDeclaration.Name,
                    converter: ViewTransitionNameDeclaration.Converter,
                    initialValue: ViewTransitionNameDeclaration.InitialValue,
                    flags: ViewTransitionNameDeclaration.Flags)
            },
            {
                ViewTransitionClassDeclaration.Name, new DeclarationInfo(
                    name: ViewTransitionClassDeclaration.Name,
                    converter: ViewTransitionClassDeclaration.Converter,
                    initialValue: ViewTransitionClassDeclaration.InitialValue,
                    flags: ViewTransitionClassDeclaration.Flags)
            },
            {
                UserSelectDeclaration.Name, new DeclarationInfo(
                    name: UserSelectDeclaration.Name,
                    converter: UserSelectDeclaration.Converter,
                    initialValue: UserSelectDeclaration.InitialValue,
                    flags: UserSelectDeclaration.Flags)
            },
            {
                TextUnderlineOffsetDeclaration.Name, new DeclarationInfo(
                    name: TextUnderlineOffsetDeclaration.Name,
                    converter: TextUnderlineOffsetDeclaration.Converter,
                    initialValue: TextUnderlineOffsetDeclaration.InitialValue,
                    flags: TextUnderlineOffsetDeclaration.Flags,
                    shorthands: TextUnderlineOffsetDeclaration.Shorthands)
            },
            {
                TextDecorationThicknessDeclaration.Name, new DeclarationInfo(
                    name: TextDecorationThicknessDeclaration.Name,
                    converter: TextDecorationThicknessDeclaration.Converter,
                    initialValue: TextDecorationThicknessDeclaration.InitialValue,
                    flags: TextDecorationThicknessDeclaration.Flags,
                    shorthands: TextDecorationThicknessDeclaration.Shorthands)
            },
            {
                TextDecorationSkipInkDeclaration.Name, new DeclarationInfo(
                    name: TextDecorationSkipInkDeclaration.Name,
                    converter: TextDecorationSkipInkDeclaration.Converter,
                    initialValue: TextDecorationSkipInkDeclaration.InitialValue,
                    flags: TextDecorationSkipInkDeclaration.Flags,
                    shorthands: TextDecorationSkipInkDeclaration.Shorthands)
            },
            {
                TextWrapDeclaration.Name, new DeclarationInfo(
                    name: TextWrapDeclaration.Name,
                    converter: TextWrapDeclaration.Converter,
                    initialValue: TextWrapDeclaration.InitialValue,
                    flags: TextWrapDeclaration.Flags)
            },
            {
                TextWrapModeDeclaration.Name, new DeclarationInfo(
                    name: TextWrapModeDeclaration.Name,
                    converter: TextWrapModeDeclaration.Converter,
                    initialValue: TextWrapModeDeclaration.InitialValue,
                    flags: TextWrapModeDeclaration.Flags)
            },
            {
                TextWrapStyleDeclaration.Name, new DeclarationInfo(
                    name: TextWrapStyleDeclaration.Name,
                    converter: TextWrapStyleDeclaration.Converter,
                    initialValue: TextWrapStyleDeclaration.InitialValue,
                    flags: TextWrapStyleDeclaration.Flags)
            },
            {
                WhiteSpaceCollapseDeclaration.Name, new DeclarationInfo(
                    name: WhiteSpaceCollapseDeclaration.Name,
                    converter: WhiteSpaceCollapseDeclaration.Converter,
                    initialValue: WhiteSpaceCollapseDeclaration.InitialValue,
                    flags: WhiteSpaceCollapseDeclaration.Flags)
            },
            {
                TabSizeDeclaration.Name, new DeclarationInfo(
                    name: TabSizeDeclaration.Name,
                    converter: TabSizeDeclaration.Converter,
                    initialValue: TabSizeDeclaration.InitialValue,
                    flags: TabSizeDeclaration.Flags)
            },
            {
                HyphensDeclaration.Name, new DeclarationInfo(
                    name: HyphensDeclaration.Name,
                    converter: HyphensDeclaration.Converter,
                    initialValue: HyphensDeclaration.InitialValue,
                    flags: HyphensDeclaration.Flags)
            },
            {
                HyphenateCharacterDeclaration.Name, new DeclarationInfo(
                    name: HyphenateCharacterDeclaration.Name,
                    converter: HyphenateCharacterDeclaration.Converter,
                    initialValue: HyphenateCharacterDeclaration.InitialValue,
                    flags: HyphenateCharacterDeclaration.Flags)
            },
            {
                HypenatateLimitCharsDeclaration.Name, new DeclarationInfo(
                    name: HypenatateLimitCharsDeclaration.Name,
                    converter: HypenatateLimitCharsDeclaration.Converter,
                    initialValue: HypenatateLimitCharsDeclaration.InitialValue,
                    flags: HypenatateLimitCharsDeclaration.Flags)
            },
            {
                LineBreakDeclaration.Name, new DeclarationInfo(
                    name: LineBreakDeclaration.Name,
                    converter: LineBreakDeclaration.Converter,
                    initialValue: LineBreakDeclaration.InitialValue,
                    flags: LineBreakDeclaration.Flags)
            },
            {
                InitialLetterDeclaration.Name, new DeclarationInfo(
                    name: InitialLetterDeclaration.Name,
                    converter: InitialLetterDeclaration.Converter,
                    initialValue: InitialLetterDeclaration.InitialValue,
                    flags: InitialLetterDeclaration.Flags)
            },
            {
                InitialLetterAlignDeclaration.Name, new DeclarationInfo(
                    name: InitialLetterAlignDeclaration.Name,
                    converter: InitialLetterAlignDeclaration.Converter,
                    initialValue: InitialLetterAlignDeclaration.InitialValue,
                    flags: InitialLetterAlignDeclaration.Flags)
            },
            {
                HangingPunctuationDeclaration.Name, new DeclarationInfo(
                    name: HangingPunctuationDeclaration.Name,
                    converter: HangingPunctuationDeclaration.Converter,
                    initialValue: HangingPunctuationDeclaration.InitialValue,
                    flags: HangingPunctuationDeclaration.Flags)
            },
            {
                MaskImageDeclaration.Name, new DeclarationInfo(
                    name: MaskImageDeclaration.Name,
                    converter: MaskImageDeclaration.Converter,
                    initialValue: MaskImageDeclaration.InitialValue,
                    flags: MaskImageDeclaration.Flags,
                    shorthands: MaskImageDeclaration.Shorthands)
            },
            {
                MaskModeDeclaration.Name, new DeclarationInfo(
                    name: MaskModeDeclaration.Name,
                    converter: MaskModeDeclaration.Converter,
                    initialValue: MaskModeDeclaration.InitialValue,
                    flags: MaskModeDeclaration.Flags,
                    shorthands: MaskModeDeclaration.Shorthands)
            },
            {
                MaskRepeatDeclaration.Name, new DeclarationInfo(
                    name: MaskRepeatDeclaration.Name,
                    converter: MaskRepeatDeclaration.Converter,
                    initialValue: MaskRepeatDeclaration.InitialValue,
                    flags: MaskRepeatDeclaration.Flags,
                    shorthands: MaskRepeatDeclaration.Shorthands)
            },
            {
                MaskPositionDeclaration.Name, new DeclarationInfo(
                    name: MaskPositionDeclaration.Name,
                    converter: MaskPositionDeclaration.Converter,
                    initialValue: MaskPositionDeclaration.InitialValue,
                    flags: MaskPositionDeclaration.Flags,
                    shorthands: MaskPositionDeclaration.Shorthands)
            },
            {
                MaskClipDeclaration.Name, new DeclarationInfo(
                    name: MaskClipDeclaration.Name,
                    converter: MaskClipDeclaration.Converter,
                    initialValue: MaskClipDeclaration.InitialValue,
                    flags: MaskClipDeclaration.Flags,
                    shorthands: MaskClipDeclaration.Shorthands)
            },
            {
                MaskOriginDeclaration.Name, new DeclarationInfo(
                    name: MaskOriginDeclaration.Name,
                    converter: MaskOriginDeclaration.Converter,
                    initialValue: MaskOriginDeclaration.InitialValue,
                    flags: MaskOriginDeclaration.Flags,
                    shorthands: MaskOriginDeclaration.Shorthands)
            },
            {
                MaskSizeDeclaration.Name, new DeclarationInfo(
                    name: MaskSizeDeclaration.Name,
                    converter: MaskSizeDeclaration.Converter,
                    initialValue: MaskSizeDeclaration.InitialValue,
                    flags: MaskSizeDeclaration.Flags,
                    shorthands: MaskSizeDeclaration.Shorthands)
            },
            {
                MaskCompositeDeclaration.Name, new DeclarationInfo(
                    name: MaskCompositeDeclaration.Name,
                    converter: MaskCompositeDeclaration.Converter,
                    initialValue: MaskCompositeDeclaration.InitialValue,
                    flags: MaskCompositeDeclaration.Flags,
                    shorthands: MaskCompositeDeclaration.Shorthands)
            },
            {
                MaskTypeDeclaration.Name, new DeclarationInfo(
                    name: MaskTypeDeclaration.Name,
                    converter: MaskTypeDeclaration.Converter,
                    initialValue: MaskTypeDeclaration.InitialValue,
                    flags: MaskTypeDeclaration.Flags)
            },
            {
                MaskBorderDeclaration.Name, new DeclarationInfo(
                    name: MaskBorderDeclaration.Name,
                    converter: MaskBorderDeclaration.Converter,
                    initialValue: MaskBorderDeclaration.InitialValue,
                    flags: MaskBorderDeclaration.Flags)
            },
            {
                MaskBorderSourceDeclaration.Name, new DeclarationInfo(
                    name: MaskBorderSourceDeclaration.Name,
                    converter: MaskBorderSourceDeclaration.Converter,
                    initialValue: MaskBorderSourceDeclaration.InitialValue,
                    flags: MaskBorderSourceDeclaration.Flags,
                    shorthands: MaskBorderSourceDeclaration.Shorthands)
            },
            {
                MaskBorderSliceDeclaration.Name, new DeclarationInfo(
                    name: MaskBorderSliceDeclaration.Name,
                    converter: MaskBorderSliceDeclaration.Converter,
                    initialValue: MaskBorderSliceDeclaration.InitialValue,
                    flags: MaskBorderSliceDeclaration.Flags,
                    shorthands: MaskBorderSliceDeclaration.Shorthands)
            },
            {
                MaskBorderWidthDeclaration.Name, new DeclarationInfo(
                    name: MaskBorderWidthDeclaration.Name,
                    converter: MaskBorderWidthDeclaration.Converter,
                    initialValue: MaskBorderWidthDeclaration.InitialValue,
                    flags: MaskBorderWidthDeclaration.Flags,
                    shorthands: MaskBorderWidthDeclaration.Shorthands)
            },
            {
                MaskBorderOutsetDeclaration.Name, new DeclarationInfo(
                    name: MaskBorderOutsetDeclaration.Name,
                    converter: MaskBorderOutsetDeclaration.Converter,
                    initialValue: MaskBorderOutsetDeclaration.InitialValue,
                    flags: MaskBorderOutsetDeclaration.Flags,
                    shorthands: MaskBorderOutsetDeclaration.Shorthands)
            },
            {
                MaskBorderRepeatDeclaration.Name, new DeclarationInfo(
                    name: MaskBorderRepeatDeclaration.Name,
                    converter: MaskBorderRepeatDeclaration.Converter,
                    initialValue: MaskBorderRepeatDeclaration.InitialValue,
                    flags: MaskBorderRepeatDeclaration.Flags,
                    shorthands: MaskBorderRepeatDeclaration.Shorthands)
            },
            {
                MaskBorderModeDeclaration.Name, new DeclarationInfo(
                    name: MaskBorderModeDeclaration.Name,
                    converter: MaskBorderModeDeclaration.Converter,
                    initialValue: MaskBorderModeDeclaration.InitialValue,
                    flags: MaskBorderModeDeclaration.Flags,
                    shorthands: MaskBorderModeDeclaration.Shorthands)
            },
        };

        /// <summary>
        /// Gets the names of the registered declarations.
        /// </summary>
        internal IEnumerable<String> Names => _declarations.Keys;

        /// <summary>
        /// Registers a new declaration for the given name. Throws an exception if another
        /// declaration for the given property name is already added.
        /// </summary>
        /// <param name="propertyName">The name of the property.</param>
        /// <param name="converter">The converter to use.</param>
        public void Register(String propertyName, DeclarationInfo converter) => _declarations.Add(propertyName, converter);

        /// <summary>
        /// Unregisters an existing declaration.
        /// </summary>
        /// <param name="propertyName">The name of the property.</param>
        /// <returns>The registered declaration, if any.</returns>
        public DeclarationInfo Unregister(String propertyName)
        {
            if (_declarations.TryGetValue(propertyName, out DeclarationInfo info))
            {
                _declarations.Remove(propertyName);
            }

            return info;
        }

        /// <summary>
        /// Creates a default declaration for the given property.
        /// </summary>
        /// <param name="propertyName">The name of the property.</param>
        /// <returns>The default (any) declaration.</returns>
        protected virtual DeclarationInfo CreateDefault(String propertyName)
        {
            if (propertyName.StartsWith("--", StringComparison.Ordinal))
            {
                return new DeclarationInfo(propertyName, ValueConverters.Any, flags: PropertyFlags.Inherited);
            }

            return new DeclarationInfo(propertyName, ValueConverters.Any, flags: PropertyFlags.Unknown);
        }

        /// <summary>
        /// Gets an existing declaration for the given property name.
        /// </summary>
        /// <param name="propertyName">The name of the property.</param>
        /// <returns>The associated declaration.</returns>
        public DeclarationInfo Create(String propertyName)
        {
            var info = default(DeclarationInfo);

            if (!String.IsNullOrEmpty(propertyName) && _declarations.TryGetValue(propertyName, out info))
            {
                return info;
            }

            // custom properties are looked up constantly (e.g., inheriting the thousands of a
            // design system), but each info is the same for the same name (unless a derived
            // factory creates them otherwise)
            if (propertyName is not null && propertyName.StartsWith("--", StringComparison.Ordinal) && GetType() == typeof(DefaultDeclarationFactory))
            {
                if (_customProperties.TryGetValue(propertyName, out info))
                {
                    return info;
                }

                info = CreateDefault(propertyName);

                if (_customProperties.Count < MaxCachedCustomProperties)
                {
                    _customProperties.TryAdd(propertyName, info);
                }

                return info;
            }

            return CreateDefault(propertyName);
        }
    }
}
