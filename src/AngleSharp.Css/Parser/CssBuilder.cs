#nullable disable
namespace AngleSharp.Css.Parser
{
    using AngleSharp.Css.Dom;
    using AngleSharp.Css.Parser.Tokens;
    using AngleSharp.Dom;
    using AngleSharp.Html.Dom;
    using AngleSharp.Text;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Text.RegularExpressions;

    /// <summary>
    /// See http://dev.w3.org/csswg/css-syntax/#parsing for details.
    /// </summary>
    sealed class CssBuilder
    {
        #region Fields

        private static readonly Dictionary<String, Int32> AtRuleMap = new Dictionary<String, Int32>(StringComparer.OrdinalIgnoreCase)
        {
            { RuleNames.Media, 1 },
            { RuleNames.FontFace, 2 },
            { RuleNames.Keyframes, 3 },
            { RuleNames.Import, 4 },
            { RuleNames.Charset, 5 },
            { RuleNames.Namespace, 6 },
            { RuleNames.Page, 7 },
            { RuleNames.Supports, 8 },
            { RuleNames.ViewPort, 9 },
            { RuleNames.Document, 10 },
            { RuleNames.CounterStyle, 11 },
            { RuleNames.FontFeatureValues, 12 },
            { RuleNames.Container, 13 },
            { RuleNames.Layer, 14 },
            { RuleNames.Scope, 15 },
            { RuleNames.Property, 16 },
            { RuleNames.StartingStyle, 17 },
            { RuleNames.ViewTransition, 18 },
            { RuleNames.PositionTry, 19 },
            { RuleNames.FontPaletteValues, 20 },
            { RuleNames.ColorProfile, 21 },
        };

        private readonly CssTokenizer _tokenizer;
        private readonly CssParserOptions _options;
        private readonly IBrowsingContext _context;
        private CssRuleList _commentRuleTarget;

        // The blocks that hold rules are parsed recursively, one set of frames per level, so the
        // depth is capped (CssParserOptions.MaxNestingDepth) to keep a hostile style sheet from
        // overflowing the stack. Counted: grouping rules and style rules (nested style rules).
        private readonly Int32 _maxDepth;
        private Int32 _depth;

        // the block of a @scope rule (and of the group rules in it) may also hold declarations
        private Boolean _inScope;
        private CssGroupingRule _scopeParent;

        #endregion

        #region ctor

        public CssBuilder(CssParserOptions options, CssTokenizer tokenizer, IBrowsingContext context)
        {
            _tokenizer = tokenizer;
            _options = options;
            _context = context;
            _maxDepth = options.MaxNestingDepth > 0 ? options.MaxNestingDepth : CssParserOptions.DefaultMaxNestingDepth;
        }

        #endregion

        #region Create Rules

        public ICssRule CreateRule(ICssStyleSheet sheet, CssToken token)
        {
            if (_depth > _maxDepth)
            {
                RaiseErrorOccurred(CssParseError.NestingTooDeep, token.Position);
                JumpToRuleEnd(ref token);
                return null;
            }

            switch (token.Type)
            {
                case CssTokenType.AtKeyword:
                    return CreateAtRule(sheet, token);

                case CssTokenType.CurlyBracketOpen:
                    RaiseErrorOccurred(CssParseError.InvalidBlockStart, token.Position);
                    JumpToRuleEnd(ref token);
                    return null;

                case CssTokenType.String:
                case CssTokenType.Url:
                case CssTokenType.BadUrl:
                case CssTokenType.CurlyBracketClose:
                case CssTokenType.RoundBracketClose:
                case CssTokenType.SquareBracketClose:
                    RaiseErrorOccurred(CssParseError.InvalidToken, token.Position);
                    JumpToRuleEnd(ref token);
                    return null;

                default:
                    return CreateStyleRule(sheet, token);
            }
        }

        private ICssRule CreateStyleRule(ICssStyleSheet sheet, CssToken token)
        {
            var rule = new CssStyleRule(sheet);
            return CreateStyle(rule, token);
        }

        private ICssRule CreateAtRule(ICssStyleSheet sheet, CssToken token)
        {
            if (AtRuleMap.TryGetValue(token.Data, out var ruleId))
            {
                switch (ruleId)
                {
                    case 1: return CreateMedia(new CssMediaRule(sheet), token);
                    case 2: return CreateFontFace(new CssFontFaceRule(sheet), token);
                    case 3: return CreateKeyframes(new CssKeyframesRule(sheet), token);
                    case 4: return CreateImport(new CssImportRule(sheet), token);
                    case 5: return CreateCharset(new CssCharsetRule(sheet), token);
                    case 6: return CreateNamespace(new CssNamespaceRule(sheet), token);
                    case 7: return CreatePage(new CssPageRule(sheet), token);
                    case 8: return CreateSupports(new CssSupportsRule(sheet), token);
                    case 9: return CreateViewport(new CssViewportRule(sheet), token);
                    case 10: return CreateDocument(new CssDocumentRule(sheet), token);
                    case 11: return CreateCounterStyle(new CssCounterStyleRule(sheet), token);
                    case 12: return CreateFontFeatureValues(new CssFontFeatureValuesRule(sheet), token);
                    case 13: return CreateContainer(new CssContainerRule(sheet), token);
                    case 14: return CreateLayer(new CssLayerRule(sheet), token);
                    case 15: return CreateScope(new CssScopeRule(sheet), token);
                    case 16: return CreateProperty(new CssPropertyRule(sheet), token);
                    case 17: return CreateStartingStyle(new CssStartingStyleRule(sheet), token);
                    case 18: return CreateViewTransition(new CssViewTransitionRule(sheet), token);
                    case 19: return CreatePositionTry(new CssPositionTryRule(sheet), token);
                    case 20: return CreateFontPaletteValues(new CssFontPaletteValuesRule(sheet), token);
                    case 21: return CreateColorProfile(new CssColorProfileRule(sheet), token);
                }
            }

            if (_options.IsIncludingUnknownRules)
            {
                return CreateUnknownAtRule(sheet, token);
            }

            RaiseErrorOccurred(CssParseError.UnknownAtRule, token.Position);
            JumpToRuleEnd(ref token);
            return null;
        }

        private CssCharsetRule CreateCharset(CssCharsetRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);

            if (token.Type == CssTokenType.String)
            {
                rule.CharacterSet = token.Data;
            }

            JumpToEnd(ref token);
            return rule;
        }

        private CssDocumentRule CreateDocument(CssDocumentRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            var functions = GetArgument(ref token);
            var result = rule.SetConditionText(functions, throwOnError: false);
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
            }
            else if (FillRules(rule) && result)
            {
                return rule;
            }

            return null;
        }

        private CssViewportRule CreateViewport(CssViewportRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            FillDeclarations(rule);
            return rule;
        }

        private CssFontFaceRule CreateFontFace(CssFontFaceRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            FillDeclarations(rule);
            return rule;
        }

        private CssImportRule CreateImport(CssImportRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);

            if (!token.Is(CssTokenType.String, CssTokenType.Url))
            {
                JumpToEnd(ref token);
                return null;
            }

            rule.Href = token.Data;
            token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            var media = GetArgument(ref token);

            if (!String.IsNullOrEmpty(media))
            {
                rule.Media.SetMediaText(media, throwOnError: false);
            }

            CollectTrivia(rule.Owner, ref token);
            JumpToEnd(ref token);
            return rule;
        }

        private CssKeyframesRule CreateKeyframes(CssKeyframesRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            rule.Name = GetRuleName(ref token);
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            FillKeyframeRules(rule);
            return rule;
        }

        private CssMediaRule CreateMedia(CssMediaRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            var media = GetArgument(ref token);
            rule.Media.SetMediaText(media, throwOnError: false);
            CollectTrivia(rule.Owner, ref token);

            while (token.IsNot(CssTokenType.EndOfFile, CssTokenType.CurlyBracketOpen))
            {
                if (token.Type == CssTokenType.Semicolon)
                {
                    return null;
                }

                token = NextToken();
            }

            FillRules(rule);
            return rule;
        }

        private CssNamespaceRule CreateNamespace(CssNamespaceRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            rule.Prefix = GetRuleName(ref token);
            CollectTrivia(rule.Owner, ref token);

            if (!token.Is(CssTokenType.String, CssTokenType.Url))
            {
                RaiseErrorOccurred(CssParseError.InvalidToken, token.Position);
                JumpToEnd(ref token);
                return null;
            }

            rule.NamespaceUri = token.Data;
            JumpToEnd(ref token);
            return rule;
        }

        private CssPageRule CreatePage(CssPageRule rule, CssToken current)
        {
            current = NextToken();
            var position = current.Position;
            var selectorText = GetArgument(ref current);

            rule.SelectorText = selectorText;

            if (rule.Selector is null && _options.IsToleratingInvalidSelectors)
            {
                rule.SetInvalidSelector(selectorText);
            }

            // without its selector the rule would apply to all pages
            var isValid = rule.Selector is not null || PageSelector.IsEmpty(selectorText);

            if (!isValid)
            {
                RaiseErrorOccurred(CssParseError.InvalidSelector, position);
            }

            CollectTrivia(rule.Owner, ref current);

            if (current.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(current);
                return null;
            }

            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);

            while (token.IsNot(CssTokenType.EndOfFile, CssTokenType.CurlyBracketClose))
            {
                if (token.Type == CssTokenType.AtKeyword && CssMarginRule.IsMarginBox(token.Data))
                {
                    var margin = new CssMarginRule(rule.Owner, token.Data);

                    if (MoveToInnerBlock(rule.Owner, ref token))
                    {
                        FillDeclarations(rule.Owner, margin.Style, NextToken());
                        rule.Add(margin);
                        token = NextToken();
                    }
                }
                else
                {
                    CreateDeclarationWith(rule.Owner, rule.Style, ref token);
                }

                CollectTrivia(rule.Owner, ref token);
            }

            return isValid ? rule : null;
        }

        /// <summary>
        /// Moves from an at-rule that has no prelude, and is only known in the block of its parent,
        /// to its block. Without one it is dropped, and the declarations continue after it.
        /// </summary>
        /// <returns>True if the block has just been opened.</returns>
        private Boolean MoveToInnerBlock(ICssStyleSheet owner, ref CssToken current)
        {
            var position = current.Position;
            current = NextToken();
            CollectTrivia(owner, ref current);

            if (current.Type == CssTokenType.CurlyBracketOpen)
            {
                return true;
            }

            RaiseErrorOccurred(CssParseError.InvalidToken, position);
            SkipNestedRule(ref current);
            return false;
        }

        private CssSupportsRule CreateSupports(CssSupportsRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            var conditions = GetArgument(ref token);
            var result = rule.SetConditionText(conditions, throwOnError: false);
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
            }
            else if (FillRules(rule) && result)
            {
                return rule;
            }

            return null;
        }

        private CssFontFeatureValuesRule CreateFontFeatureValues(CssFontFeatureValuesRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            rule.FamilyName = GetArgument(ref token);

            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            token = NextToken();
            CollectTrivia(rule.Owner, ref token);

            while (token.IsNot(CssTokenType.EndOfFile, CssTokenType.CurlyBracketClose))
            {
                if (token.Type == CssTokenType.AtKeyword && CssFontFeatureValuesRule.IsFeatureBlock(token.Data))
                {
                    var ruleName = token.Data;

                    if (MoveToInnerBlock(rule.Owner, ref token))
                    {
                        FillDescriptors(rule.AddFeatures(ruleName));
                        token = NextToken();
                    }
                }
                else
                {
                    CreateDeclarationWith(rule.Owner, rule, ref token);
                }

                CollectTrivia(rule.Owner, ref token);
            }

            return rule;
        }

        private CssCounterStyleRule CreateCounterStyle(CssCounterStyleRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            rule.StyleName = GetArgument(ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            FillDescriptors(rule);
            return rule;
        }

        private CssContainerRule CreateContainer(CssContainerRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            var condition = GetArgument(ref token);
            var result = rule.SetConditionText(condition, throwOnError: false);
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
            }
            else if (FillRules(rule) && result)
            {
                return rule;
            }

            return null;
        }

        private CssLayerRule CreateLayer(CssLayerRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            rule.Name = GetArgument(ref token);
            CollectTrivia(rule.Owner, ref token);

            if (token.Type == CssTokenType.Semicolon)
            {
                rule.IsStatement = true;
                return rule;
            }

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            FillRules(rule);
            return rule;
        }

        private CssScopeRule CreateScope(CssScopeRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            rule.ScopeText = GetArgument(ref token);
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            FillScope(rule);
            return rule;
        }

        private CssPropertyRule CreateProperty(CssPropertyRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            rule.Name = GetArgument(ref token);
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            FillDescriptors(rule);
            return rule;
        }

        private CssStartingStyleRule CreateStartingStyle(CssStartingStyleRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            FillRules(rule);
            return rule;
        }

        private CssViewTransitionRule CreateViewTransition(CssViewTransitionRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            FillDescriptors(rule);
            return rule;
        }

        private CssPositionTryRule CreatePositionTry(CssPositionTryRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            rule.Name = GetArgument(ref token);
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            FillDeclarations(rule.Owner, rule.Style, NextToken());
            return rule;
        }

        private CssFontPaletteValuesRule CreateFontPaletteValues(CssFontPaletteValuesRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            rule.Name = GetArgument(ref token);
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            FillDescriptors(rule);
            return rule;
        }

        private CssColorProfileRule CreateColorProfile(CssColorProfileRule rule, CssToken current)
        {
            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);
            rule.Name = GetArgument(ref token);
            CollectTrivia(rule.Owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(token);
                return null;
            }

            FillDescriptors(rule);
            return rule;
        }

        public CssStyleRule CreateStyle(CssStyleRule rule, CssToken current)
        {
            CollectTrivia(rule.Owner, ref current);
            var selectorText = GetArgument(ref current);

            // a ';' does not end the prelude of a rule outside of declarations (CSS Syntax 3,
            // consume a qualified rule), it is part of its (then invalid) selector, e.g. of the
            // rule after "a { color: red; };", which must not apply
            if (current.Type == CssTokenType.Semicolon)
            {
                var prelude = StringBuilderPool.Obtain().Append(selectorText);

                while (current.Type == CssTokenType.Semicolon)
                {
                    var next = NextToken();
                    var part = GetArgument(ref next);
                    prelude.Append(Symbols.Semicolon).Append(part);
                    current = next;
                }

                selectorText = prelude.ToPool();
            }

            rule.SelectorText = selectorText;

            if (rule.Selector is null && _options.IsToleratingInvalidSelectors)
            {
                rule.SetInvalidSelector(selectorText);
            }

            if (current.Type != CssTokenType.CurlyBracketOpen)
            {
                SkipDeclarations(current);
                return null;
            }

            // the declarations may hold nested style rules
            _depth++;
            FillNestingBlock(rule.Owner, rule, rule, NextToken());
            _depth--;
            return rule;
        }

        /// <summary>
        /// Creates a style rule nested in the declarations of another one, or in a @scope rule.
        /// Its prelude ends at a semicolon or at the end of the enclosing block (CSS Syntax 3,
        /// consume a qualified rule with nested set): the rule is then dropped, and the
        /// declarations continue after it, e.g. after the IE hack <c>*zoom: 1;</c> - before, the
        /// rest of the style sheet was lost.
        /// </summary>
        private Boolean CreateNestedStyle(ICssRule parent, ICssStyleSheet owner, ref CssToken current, CssParseError error)
        {
            var position = current.Position;
            var selectorText = GetArgument(ref current);

            if (current.Type != CssTokenType.CurlyBracketOpen)
            {
                RaiseErrorOccurred(error, position);

                if (current.Type == CssTokenType.Semicolon)
                {
                    current = NextToken();
                }

                return false;
            }

            if (_depth > _maxDepth)
            {
                // drop the rule with its block; the declarations continue after it
                RaiseErrorOccurred(CssParseError.NestingTooDeep, position);
                SkipBlock();
                current = NextToken();
                return false;
            }

            // the selector is relative to the parent
            var rule = new CssStyleRule(owner);
            rule.SetParent(parent);
            rule.SelectorText = selectorText;

            if (rule.Selector is null && _options.IsToleratingInvalidSelectors)
            {
                rule.SetInvalidSelector(selectorText);
            }

            _depth++;
            FillNestingBlock(owner, rule, rule, NextToken());
            _depth--;
            current = NextToken();

            if (rule.Selector is null)
            {
                // an invalid rule is dropped; the ones nested in it cannot match either
                RaiseErrorOccurred(CssParseError.InvalidSelector, position);
                return false;
            }

            AddNested(parent, rule);
            return true;
        }

        private static void AddNested(ICssRule parent, ICssRule rule)
        {
            if (parent is CssStyleRule style)
            {
                style.Add(rule);
            }
            else if (parent is CssGroupingRule group)
            {
                group.Add(rule);
            }
        }

        /// <summary>
        /// Creates a group rule nested in the declarations of a style rule (CSS Nesting 1, 3.2).
        /// Its declarations apply to the elements of the style rule, and its nested style rules are
        /// relative to the style rule. Only in a @scope rule both are relative to the scope. Other
        /// at-rules are not allowed there: they are dropped, and the declarations continue after them.
        /// </summary>
        private Boolean CreateNestedGroup(ICssRule parent, ICssStyleSheet owner, ref CssToken current)
        {
            var position = current.Position;
            AtRuleMap.TryGetValue(current.Data, out var ruleId);
            CssGroupingRule group = ruleId switch
            {
                1 => new CssMediaRule(owner),
                8 => new CssSupportsRule(owner),
                13 => new CssContainerRule(owner),
                14 => new CssLayerRule(owner),
                15 => new CssScopeRule(owner),
                17 => new CssStartingStyleRule(owner),
                _ => null,
            };

            if (group is null)
            {
                RaiseErrorOccurred(CssParseError.UnknownAtRule, position);
                SkipNestedRule(ref current);
                return false;
            }

            var token = NextToken();
            CollectTrivia(owner, ref token);
            var prelude = GetArgument(ref token);
            var isValid = true;

            switch (group)
            {
                case CssMediaRule media:
                    media.Media.SetMediaText(prelude, throwOnError: false);
                    break;
                case CssSupportsRule supports:
                    isValid = supports.SetConditionText(prelude, throwOnError: false);
                    break;
                case CssContainerRule container:
                    isValid = container.SetConditionText(prelude, throwOnError: false);
                    break;
                case CssLayerRule layer:
                    layer.Name = prelude;
                    break;
                case CssScopeRule scope:
                    scope.ScopeText = prelude;
                    break;
                default:
                    isValid = prelude.Length == 0;
                    break;
            }

            CollectTrivia(owner, ref token);

            if (token.Type != CssTokenType.CurlyBracketOpen)
            {
                // the declarations continue after the semicolon (or end with the block); this is
                // also a @layer statement, which is only allowed outside of style rules
                RaiseErrorOccurred(CssParseError.InvalidToken, position);
                current = token.Type == CssTokenType.Semicolon ? NextToken() : token;
                return false;
            }

            if (_depth > _maxDepth)
            {
                RaiseErrorOccurred(CssParseError.NestingTooDeep, position);
                SkipBlock();
                current = NextToken();
                return false;
            }

            group.SetParent(parent);

            if (group is CssScopeRule scoped)
            {
                FillScope(scoped);
            }
            else
            {
                _depth++;
                FillNestingBlock(owner, group, null, NextToken());
                _depth--;
            }

            current = NextToken();

            if (isValid)
            {
                AddNested(parent, group);
            }

            return isValid;
        }

        /// <summary>
        /// Skips a rule in declarations where it is not allowed: it ends with its semicolon or
        /// block, or before the end of the enclosing block.
        /// </summary>
        private void SkipNestedRule(ref CssToken current)
        {
            while (current.IsNot(CssTokenType.EndOfFile, CssTokenType.CurlyBracketClose))
            {
                var type = current.Type;

                if (type == CssTokenType.CurlyBracketOpen)
                {
                    SkipBlock();
                }

                current = NextToken();

                if (type == CssTokenType.CurlyBracketOpen || type == CssTokenType.Semicolon)
                {
                    return;
                }
            }
        }

        public CssKeyframeRule CreateKeyframeRule(CssKeyframeRule rule, CssToken current)
        {
            CollectTrivia(rule.Owner, ref current);
            var position = current.Position;
            rule.KeyText = GetArgument(ref current);

            if (rule.Key is null)
            {
                RaiseErrorOccurred(CssParseError.InvalidKeyframe, position);
                JumpToRuleEnd(ref current);
                return null;
            }

            FillDeclarations(rule.Owner, rule.Style, NextToken());
            return rule;
        }

        private CssKeyframesRule FillKeyframeRules(CssKeyframesRule parentRule)
        {
            var token = NextToken();
            CollectTrivia(parentRule.Owner, ref token);

            while (token.IsNot(CssTokenType.EndOfFile, CssTokenType.CurlyBracketClose))
            {
                var rule = CreateKeyframeRule(new CssKeyframeRule(parentRule.Owner), token);
                token = NextToken();
                CollectTrivia(parentRule.Owner, ref token);

                if (rule is not null)
                {
                    parentRule.Add(rule);
                }
            }

            return parentRule;
        }

        private CssDeclarationRule FillDeclarations(CssDeclarationRule rule)
        {
            var previousRuleTarget = _commentRuleTarget;

            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);

            while (token.IsNot(CssTokenType.EndOfFile, CssTokenType.CurlyBracketClose))
            {
                CreateDeclarationWith(rule.Owner, rule, ref token);
                CollectTrivia(rule.Owner, ref token);
            }

            _commentRuleTarget = previousRuleTarget;

            return rule;
        }

        private CssDescriptorRule FillDescriptors(CssDescriptorRule rule)
        {
            var previousRuleTarget = _commentRuleTarget;

            var token = NextToken();
            CollectTrivia(rule.Owner, ref token);

            while (token.IsNot(CssTokenType.EndOfFile, CssTokenType.CurlyBracketClose))
            {
                CreateDeclarationWith(rule.Owner, rule, ref token);
                CollectTrivia(rule.Owner, ref token);
            }

            _commentRuleTarget = previousRuleTarget;

            return rule;
        }

        private CssUnknownRule CreateUnknownAtRule(ICssStyleSheet sheet, CssToken current)
        {
            var token = NextToken();

            while (token.IsNot(CssTokenType.CurlyBracketOpen, CssTokenType.Semicolon, CssTokenType.EndOfFile))
            {
                token = NextToken();
            }

            if (token.Type == CssTokenType.CurlyBracketOpen)
            {
                var curly = 1;

                do
                {
                    token = NextToken();

                    switch (token.Type)
                    {
                        case CssTokenType.CurlyBracketOpen:
                            curly++;
                            break;
                        case CssTokenType.CurlyBracketClose:
                            curly--;
                            break;
                        case CssTokenType.EndOfFile:
                            curly = 0;
                            break;
                    }
                }
                while (curly != 0);
            }

            var range = new TextRange(current.Position, token.Position);
            return new CssUnknownRule(sheet, current.Data, new TextView(sheet.Source, range));
        }

        private void FillScope(CssScopeRule rule)
        {
            var previous = _inScope;
            _inScope = !_options.IsExcludingNesting;
            FillRules(rule);
            _inScope = previous;
        }

        private Boolean FillRules(CssGroupingRule group)
        {
            var previousScopeParent = _scopeParent;
            var previousRuleTarget = _commentRuleTarget;
            _commentRuleTarget = group.Rules as CssRuleList;
            _depth++;

            if (_inScope)
            {
                if (group is not CssScopeRule)
                {
                    // its rules need to know that they are in a scope
                    group.SetParent(_scopeParent);
                }

                _scopeParent = group;
            }

            var token = NextToken();
            CollectTrivia(group.Owner, ref token);

            if (_inScope)
            {
                token = FillNestingBlock(group.Owner, group, null, token);
            }

            while (token.IsNot(CssTokenType.EndOfFile, CssTokenType.CurlyBracketClose))
            {
                var rule = CreateRule(group.Owner, token);
                if (rule != null)
                {
                    group.Add(rule);
                }

                token = NextToken();
                CollectTrivia(group.Owner, ref token);
            }

            _depth--;
            _scopeParent = previousScopeParent;
            _commentRuleTarget = previousRuleTarget;

            return token.Type == CssTokenType.CurlyBracketClose;
        }

        #endregion

        #region API

        /// <summary>
        /// Creates as many rules as possible.
        /// </summary>
        /// <returns>The found rules.</returns>
        public TextPosition CreateRules(CssStyleSheet sheet)
        {
            var previousRuleTarget = _commentRuleTarget;
            _commentRuleTarget = sheet.Rules as CssRuleList;

            var token = NextToken();
            CollectTrivia(sheet, ref token);

            while (token.Type != CssTokenType.EndOfFile)
            {
                var rule = CreateRule(sheet, token);
                if (rule is not null)
                {
                    sheet.Add(rule);
                }

                token = NextToken();
                CollectTrivia(sheet, ref token);
            }

            _commentRuleTarget = previousRuleTarget;

            return token.Position;
        }

        /// <summary>
        /// Fills the given parent style with declarations given by the tokens.
        /// </summary>
        public CssStyleDeclaration FillDeclarations(ICssStyleSheet owner, CssStyleDeclaration style, CssToken token)
        {
            var previousRuleTarget = _commentRuleTarget;

            CollectTrivia(owner, ref token);

            while (token.IsNot(CssTokenType.EndOfFile, CssTokenType.CurlyBracketClose))
            {
                CreateDeclarationWith(owner, style, ref token);
                CollectTrivia(owner, ref token);
            }

            _commentRuleTarget = previousRuleTarget;
            return style;
        }

        /// <summary>
        /// Fills a block that may hold declarations and nested rules: the one of a style rule, or
        /// of a group rule nested in one (or in a @scope rule). The declarations after a rule go
        /// to a rule of their own at this place, such that they come after it in the cascade (CSS
        /// Nesting 1, 3.4).
        /// </summary>
        /// <param name="owner">The style sheet.</param>
        /// <param name="parent">The rule whose block it is.</param>
        /// <param name="leading">The rule for the declarations before any rule, if it is not one of their own.</param>
        /// <param name="token">The first token in the block.</param>
        /// <returns>The token ending the block.</returns>
        private CssToken FillNestingBlock(ICssStyleSheet owner, ICssRule parent, CssStyleRule leading, CssToken token)
        {
            var target = leading;
            var isPending = false;
            // only the at-rules allowed in a style rule are allowed in what is nested in it
            var isScope = parent is CssGroupingRule group && group.GetNestingParent() is null;

            CollectTrivia(owner, ref token);

            while (token.IsNot(CssTokenType.EndOfFile, CssTokenType.CurlyBracketClose))
            {
                Boolean hasRule;

                if (target is null)
                {
                    target = new CssStyleRule(owner)
                    {
                        IsNested = true,
                    };
                    target.SetParent(parent);
                    target.ChangeSelector(new NestedDeclarationsSelector(target));
                    isPending = true;
                }

                if (isScope && token.Type == CssTokenType.AtKeyword)
                {
                    var rule = CreateRule(owner, token);
                    hasRule = rule is not null;

                    if (hasRule)
                    {
                        AddNested(parent, rule);
                    }

                    token = NextToken();
                }
                else
                {
                    hasRule = CreateDeclarationWith(owner, target.Style, parent, ref token);
                }

                if (hasRule && !isPending)
                {
                    target = null;
                }
                else if (!hasRule && isPending && target.Style.Length > 0)
                {
                    AddNested(parent, target);
                    isPending = false;
                }

                CollectTrivia(owner, ref token);
            }

            return token;
        }

        /// <summary>
        /// Called before the property name has been detected.
        /// </summary>
        public void CreateDeclarationWith(ICssStyleSheet owner, ICssProperties properties, ref CssToken token) =>
            CreateDeclarationWith(owner, properties, null, ref token);

        /// <summary>
        /// Creates a declaration, or a rule nested in the given parent, if any.
        /// </summary>
        /// <returns>True if a rule has been added to the parent.</returns>
        private Boolean CreateDeclarationWith(ICssStyleSheet owner, ICssProperties properties, ICssRule parent, ref CssToken token)
        {
            CollectTrivia(owner, ref token);
            var first = token;
            var start = token.Position;

            if (_options.IsExcludingNesting)
            {
                parent = null;
            }

            if (parent is not null && token.Type == CssTokenType.AtKeyword)
            {
                return CreateNestedGroup(parent, owner, ref token);
            }

            // without a parent, e.g. in @font-face, a rule is not allowed: it is skipped with its
            // block, and the declarations continue after it
            var skipsRules = parent is null && !_options.IsExcludingNesting;

            if (skipsRules && token.Type == CssTokenType.AtKeyword)
            {
                RaiseErrorOccurred(CssParseError.UnknownAtRule, start);
                SkipNestedRule(ref token);
                return false;
            }

            // what is no declaration is a nested rule (CSS Syntax 3, consume a block's contents)
            if (parent is not null && token.IsPotentiallyNested())
            {
                return CreateNestedStyle(parent, owner, ref token, CssParseError.InvalidToken);
            }

            if (token.IsNot(CssTokenType.EndOfFile, CssTokenType.CurlyBracketClose, CssTokenType.Colon) &&
                token.IsNot(CssTokenType.Semicolon, CssTokenType.CurlyBracketOpen))
            {
                var name = token.Data;

                if (token.Type == CssTokenType.Delim)
                {
                    var sb = StringBuilderPool.Obtain();
                    sb.Append(name);

                    while (token.Type == CssTokenType.Delim)
                    {
                        token = NextToken();
                        sb.Append(token.Data);
                    }

                    name = sb.ToPool();
                }

                // a bracket after the delimiters, e.g. `&{ }`, still opens or closes a block
                if (token.IsNot(CssTokenType.EndOfFile, CssTokenType.CurlyBracketClose, CssTokenType.CurlyBracketOpen) && token.Type != CssTokenType.Semicolon)
                {
                    token = NextToken();
                }

                CollectTrivia(owner, ref token);

                if (token.Type == CssTokenType.Colon)
                {
                    token = NextToken();
                    CollectTrivia(owner, ref token);
                    // only the value of a custom property may have a block, which is a part of it
                    var isCustom = name.StartsWith("--", StringComparison.Ordinal);
                    var value = CreateValue(ref token, isCustom, out var important);

                    // e.g. `a:hover { }`
                    if (parent is not null && token.Type == CssTokenType.CurlyBracketOpen)
                    {
                        token = first;
                        return CreateNestedStyle(parent, owner, ref token, CssParseError.InvalidToken);
                    }

                    if (skipsRules && token.Type == CssTokenType.CurlyBracketOpen)
                    {
                        RaiseErrorOccurred(CssParseError.InvalidToken, start);
                        SkipNestedRule(ref token);
                        return false;
                    }

                    // a custom property may be empty (e.g. `--tw-blur: ;`), and is substituted as
                    // white space then, as CSS Variables 1 says: only for others it is missing
                    if (String.IsNullOrEmpty(value) && isCustom)
                    {
                        value = " ";
                    }

                    if (String.IsNullOrEmpty(value))
                    {
                        RaiseErrorOccurred(CssParseError.ValueMissing, token.Position);
                    }
                    else
                    {
                        if (!_options.IsNotResolvingRelativeUrls)
                        {
                            value = ResolveRelativeUrls(owner, value);
                        }

                        if (PresentationalHints.IsQuirksMode(owner?.OwnerNode?.Owner ?? _context.Active))
                        {
                            value = ApplyQuirks(name, value);
                        }

                        properties.SetProperty(name, value, important ? CssKeywords.Important : null);
                    }
                }
                else if (parent is not null)
                {
                    // e.g. `a.b { }`
                    token = first;
                    return CreateNestedStyle(parent, owner, ref token, CssParseError.ColonMissing);
                }
                else
                {
                    RaiseErrorOccurred(CssParseError.ColonMissing, token.Position);

                    if (skipsRules)
                    {
                        SkipNestedRule(ref token);
                        return false;
                    }
                }

                JumpToDeclEnd(ref token);
            }
            else if (token.Type != CssTokenType.EndOfFile)
            {
                RaiseErrorOccurred(CssParseError.IdentExpected, start);

                if (skipsRules)
                {
                    SkipNestedRule(ref token);
                    return false;
                }

                JumpToDeclEnd(ref token);
            }

            if (token.Type == CssTokenType.Semicolon)
            {
                token = NextToken();
            }

            return false;
        }

        #endregion

        #region Helpers

        /// <summary>
        /// The quirks mode lets some properties have lengths without a unit and colors without a
        /// hash (Quirks Mode Standard 3.3, 3.4).
        /// </summary>
        private String ApplyQuirks(String name, String value)
        {
            var isNumbers = UnitlessLengthsPattern.IsMatch(value);
            var isHexColor = HashlessColorPattern.IsMatch(value);

            if ((isNumbers || isHexColor) && _context.CreateProperty(name) is CssProperty property)
            {
                if (isNumbers && property.CanBeUnitless)
                {
                    return NumberPattern.Replace(value, "$0px");
                }

                if (isHexColor && property.CanBeHashless)
                {
                    return "#" + value.Trim();
                }
            }

            return value;
        }

        private void JumpToEnd(ref CssToken current)
        {
            while (current.IsNot(CssTokenType.EndOfFile, CssTokenType.Semicolon))
            {
                current = NextToken();
            }
        }

        /// <summary>
        /// Skips the tokens of a block whose opening curly bracket was just read, up to and
        /// including its closing one, without parsing what it holds.
        /// </summary>
        private void SkipBlock()
        {
            var curly = 1;

            do
            {
                var token = NextToken();

                switch (token.Type)
                {
                    case CssTokenType.CurlyBracketOpen:
                        curly++;
                        break;
                    case CssTokenType.CurlyBracketClose:
                        curly--;
                        break;
                    case CssTokenType.EndOfFile:
                        curly = 0;
                        break;
                }
            }
            while (curly != 0);
        }

        private void JumpToRuleEnd(ref CssToken current)
        {
            var scopes = 0;

            while (current.Type != CssTokenType.EndOfFile)
            {
                if (current.Type == CssTokenType.CurlyBracketOpen)
                {
                    scopes++;
                }
                else if (current.Type == CssTokenType.CurlyBracketClose)
                {
                    scopes--;
                }

                if (scopes <= 0 && (current.Is(CssTokenType.CurlyBracketClose, CssTokenType.Semicolon)))
                {
                    break;
                }

                current = NextToken();
            }
        }

        private void JumpToArgEnd(ref CssToken current)
        {
            var arguments = 0;

            while (current.Type != CssTokenType.EndOfFile)
            {
                if (current.Type == CssTokenType.RoundBracketOpen)
                {
                    arguments++;
                }
                else if (arguments <= 0 && current.Type == CssTokenType.RoundBracketClose)
                {
                    break;
                }
                else if (current.Type == CssTokenType.RoundBracketClose)
                {
                    arguments--;
                }

                current = NextToken();
            }
        }

        private void JumpToDeclEnd(ref CssToken current)
        {
            var scopes = 0;

            while (current.Type != CssTokenType.EndOfFile)
            {
                if (current.Type == CssTokenType.CurlyBracketOpen)
                {
                    scopes++;
                }
                else if (scopes <= 0 && (current.Is(CssTokenType.CurlyBracketClose, CssTokenType.Semicolon)))
                {
                    break;
                }
                else if (current.Type == CssTokenType.CurlyBracketClose)
                {
                    scopes--;
                }

                current = NextToken();
            }
        }

        private CssToken NextToken() => _tokenizer.Get();

        private void CollectTrivia(ICssStyleSheet owner, ref CssToken token)
        {
            while (token.Type == CssTokenType.Whitespace || token.Type == CssTokenType.Comment || token.Type == CssTokenType.Cdc || token.Type == CssTokenType.Cdo)
            {
                if (token.Type == CssTokenType.Comment)
                {
                    _commentRuleTarget?.Add(new CssCommentRule(owner, token.Data));
                }

                token = _tokenizer.Get();
            }
        }

        private void SkipDeclarations(CssToken token)
        {
            RaiseErrorOccurred(CssParseError.InvalidToken, token.Position);
            JumpToRuleEnd(ref token);
        }

        private void RaiseErrorOccurred(CssParseError code, TextPosition position) =>
            _tokenizer.RaiseErrorOccurred(code, position);

        #endregion

        #region Fill Inner

        private String CreateValue(ref CssToken token, Boolean hasBlocks, out Boolean important)
        {
            const String keyword = "important";
            var value = _tokenizer.ContentFrom(token.Position.Position, hasBlocks);
            var end = value.Length;

            while (end > 0 && value[end - 1].IsSpaceCharacter())
            {
                end--;
            }

            var keywordStart = end - keyword.Length;
            var bang = keywordStart - 1;

            // whitespace may separate the "!" from "important" (e.g., "! important")
            while (bang >= 0 && value[bang].IsSpaceCharacter())
            {
                bang--;
            }

            important = keywordStart > 0 && bang >= 0 &&
                value[bang] == Symbols.ExclamationMark &&
                String.Compare(value, keywordStart, keyword, 0, keyword.Length, StringComparison.OrdinalIgnoreCase) == 0;
            token = NextToken();

            if (!important)
            {
                return value;
            }

            end = bang;

            while (end > 0 && value[end - 1].IsSpaceCharacter())
            {
                end--;
            }

            return value.Substring(0, end);
        }

        /// <summary>
        /// Resolves the relative URLs of a declaration's value against the address of a linked
        /// or imported style sheet; those of a style element refer to the document anyway.
        /// </summary>
        private static String ResolveRelativeUrls(ICssStyleSheet owner, String value)
        {
            var constructedSheet = owner as CssStyleSheet;
            var isConstructed = constructedSheet?.IsConstructed == true;

            if (value.IndexOf("url(", StringComparison.OrdinalIgnoreCase) < 0 ||
                (!isConstructed && String.IsNullOrEmpty(owner?.Href)) ||
                (!isConstructed && owner.OwnerNode is IHtmlStyleElement))
            {
                return value;
            }

            var baseUrl = isConstructed ? constructedSheet.BaseUrl : new Url(owner.Href);

            if (baseUrl is null || baseUrl.IsInvalid)
            {
                return value;
            }

            return ReplaceUrls(value, baseUrl);
        }

        /// <summary>
        /// Resolves the URLs of each url(...) in the value, which may be quoted. This is not done
        /// with a regular expression, as one tries every url( of an incomplete value with every
        /// end: the next possible end is only searched once here.
        /// </summary>
        private static String ReplaceUrls(String value, Url baseUrl)
        {
            const String function = "url(";
            var result = default(StringBuilder);
            var copied = 0;
            var end = -1;
            var start = value.IndexOf(function, StringComparison.OrdinalIgnoreCase);

            while (start >= 0)
            {
                var next = start + function.Length;
                var index = SkipWhiteSpace(value, next);
                var quote = index < value.Length && value[index] is Symbols.DoubleQuote or Symbols.SingleQuote ? value[index].ToString() : String.Empty;
                index += quote.Length;

                if (end < index)
                {
                    end = value.IndexOfAny(UrlEnds, index);

                    if (end < 0)
                    {
                        break;
                    }
                }

                var close = end;

                if (quote.Length > 0)
                {
                    close = value[end] == quote[0] ? SkipWhiteSpace(value, end + 1) : value.Length;
                }

                if (close < value.Length && value[close] == Symbols.RoundBracketClose)
                {
                    var path = value.Substring(index, end - index);
                    next = close + 1;

                    if (path.Length > 0 && !path.StartsWith("data:", StringComparison.OrdinalIgnoreCase) && !path.StartsWith("#", StringComparison.Ordinal))
                    {
                        var url = new Url(baseUrl, path);

                        if (!url.IsInvalid)
                        {
                            result ??= new StringBuilder();
                            result.Append(value, copied, start - copied).Append(function).Append(quote).Append(url.Href).Append(quote).Append(Symbols.RoundBracketClose);
                            copied = next;
                        }
                    }
                }

                start = value.IndexOf(function, next, StringComparison.OrdinalIgnoreCase);
            }

            return result is null ? value : result.Append(value, copied, value.Length - copied).ToString();
        }

        private static Int32 SkipWhiteSpace(String value, Int32 index)
        {
            while (index < value.Length && Char.IsWhiteSpace(value[index]))
            {
                index++;
            }

            return index;
        }

        private static readonly Char[] UrlEnds = new[] { Symbols.DoubleQuote, Symbols.SingleQuote, Symbols.RoundBracketClose };

        // The digits before and after the dot must not be able to match the same characters:
        // with \d+\.?\d* the time to reject a list of numbers doubles with each of them.
        private const String Number = @"[+-]?(\d+(\.\d*)?|\.\d+)";

        private static readonly Regex NumberPattern = new Regex(Number);

        private static readonly Regex UnitlessLengthsPattern = new Regex(@"^\s*" + Number + @"(\s+" + Number + @")*\s*$");

        private static readonly Regex HashlessColorPattern = new Regex(@"^\s*([0-9a-fA-F]{3}|[0-9a-fA-F]{6})\s*$");

        private String GetArgument(ref CssToken token)
        {
            var argument = _tokenizer.ContentFrom(token.Position.Position);
            token = NextToken();
            return argument;
        }

        private String GetRuleName(ref CssToken token)
        {
            var name = String.Empty;

            if (token.Type == CssTokenType.Ident)
            {
                name = token.Data;
                token = NextToken();
            }

            return name;
        }

        #endregion
    }
}
