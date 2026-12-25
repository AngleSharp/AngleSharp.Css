#nullable disable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    /// <summary>
    /// Represents the @counter-style rule.
    /// </summary>
    [DebuggerDisplay(null, Name = "CssCounterStyleRule ({StyleName})")]
    sealed class CssCounterStyleRule : CssDescriptorRule, ICssCounterStyleRule
    {
        #region Fields

        private const String SystemDescriptor = "system";
        private const String SymbolsDescriptor = "symbols";
        private const String AdditiveSymbolsDescriptor = "additive-symbols";
        private const String NegativeDescriptor = "negative";
        private const String PrefixDescriptor = "prefix";
        private const String SuffixDescriptor = "suffix";
        private const String RangeDescriptor = "range";
        private const String PadDescriptor = "pad";
        private const String SpeakAsDescriptor = "speak-as";
        private const String FallbackDescriptor = "fallback";

        private static readonly HashSet<String> Descriptors = new(StringComparer.OrdinalIgnoreCase)
        {
            SystemDescriptor,
            SymbolsDescriptor,
            AdditiveSymbolsDescriptor,
            NegativeDescriptor,
            PrefixDescriptor,
            SuffixDescriptor,
            RangeDescriptor,
            PadDescriptor,
            SpeakAsDescriptor,
            FallbackDescriptor,
        };

        #endregion

        #region ctor

        internal CssCounterStyleRule(ICssStyleSheet owner)
            : base(owner, CssRuleType.CounterStyle, RuleNames.CounterStyle)
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the counter style name argument.
        /// </summary>
        public String StyleName { get; set; }

        protected override String PreludeText => StyleName;

        String ICssCounterStyleRule.Name
        {
            get => StyleName;
            set => StyleName = value;
        }

        String ICssCounterStyleRule.System
        {
            get => GetPropertyValue(SystemDescriptor);
            set => SetProperty(SystemDescriptor, value);
        }

        String ICssCounterStyleRule.Symbols
        {
            get => GetPropertyValue(SymbolsDescriptor);
            set => SetProperty(SymbolsDescriptor, value);
        }

        String ICssCounterStyleRule.AdditiveSymbols
        {
            get => GetPropertyValue(AdditiveSymbolsDescriptor);
            set => SetProperty(AdditiveSymbolsDescriptor, value);
        }

        String ICssCounterStyleRule.Negative
        {
            get => GetPropertyValue(NegativeDescriptor);
            set => SetProperty(NegativeDescriptor, value);
        }

        String ICssCounterStyleRule.Prefix
        {
            get => GetPropertyValue(PrefixDescriptor);
            set => SetProperty(PrefixDescriptor, value);
        }

        String ICssCounterStyleRule.Suffix
        {
            get => GetPropertyValue(SuffixDescriptor);
            set => SetProperty(SuffixDescriptor, value);
        }

        String ICssCounterStyleRule.Range
        {
            get => GetPropertyValue(RangeDescriptor);
            set => SetProperty(RangeDescriptor, value);
        }

        String ICssCounterStyleRule.Pad
        {
            get => GetPropertyValue(PadDescriptor);
            set => SetProperty(PadDescriptor, value);
        }

        String ICssCounterStyleRule.SpeakAs
        {
            get => GetPropertyValue(SpeakAsDescriptor);
            set => SetProperty(SpeakAsDescriptor, value);
        }

        String ICssCounterStyleRule.Fallback
        {
            get => GetPropertyValue(FallbackDescriptor);
            set => SetProperty(FallbackDescriptor, value);
        }

        #endregion

        #region Methods

        protected override Boolean IsValidDescriptor(String name, String value) =>
            Descriptors.Contains(name) || Owner.Context.IsAllowingUnknownDeclarations();

        protected override void ReplaceWith(ICssRule rule)
        {
            var newRule = (CssCounterStyleRule)rule;
            StyleName = newRule.StyleName;
            ReplaceWith((ICssProperties)newRule);
        }

        #endregion
    }
}
