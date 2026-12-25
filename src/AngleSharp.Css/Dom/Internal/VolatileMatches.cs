namespace AngleSharp.Css.Dom
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// The volatile rules of a collection (see StyleDependencies), i.e., the ones that may start
    /// or stop matching an element without a change that is followed.
    /// </summary>
    sealed class VolatileRules
    {
        private readonly Boolean[] _rules;
        private readonly List<Int32> _ungrouped;
        private readonly List<Int32> _pseudoUngrouped;

        public VolatileRules(Boolean[] rules, StyleRuleIndex index)
        {
            _rules = rules;
            _ungrouped = index.Ungrouped.FindAll(i => rules[i]);
            _pseudoUngrouped = index.PseudoUngrouped.FindAll(i => rules[i]);
        }

        public Boolean this[Int32 index] => _rules[index];

        /// <summary>
        /// Gets the volatile rules that are candidates for every element (or pseudo-element).
        /// </summary>
        public List<Int32> GetUngrouped(Boolean isPseudo) => isPseudo ? _pseudoUngrouped : _ungrouped;
    }

    /// <summary>
    /// What the volatile rules contributed to the explicit style of an element. As long as the
    /// element is not marked by a change (see RenderStyleCache) it has the same candidates, and
    /// all but the volatile ones match as before. So its explicit style stays the same if these
    /// still give the same matches, which is a lot cheaper to find out than running the cascade
    /// again: e.g. a:hover alone makes every link volatile.
    /// </summary>
    sealed class VolatileMatches
    {
        // only the rules that are candidates for every element, none of which matches
        private static readonly VolatileMatches None = new(null, Array.Empty<StyleCollectionExtensions.RuleMatch>());

        private readonly List<Int32>? _grouped;
        private readonly StyleCollectionExtensions.RuleMatch[] _matches;

        private VolatileMatches(List<Int32>? grouped, StyleCollectionExtensions.RuleMatch[] matches)
        {
            _grouped = grouped;
            _matches = matches;
        }

        /// <summary>
        /// Gets the candidates to match again. The ones that are candidates for every element
        /// are not held for each of them.
        /// </summary>
        public StyleRuleIndex.Candidates GetCandidates(VolatileRules rules, Boolean isPseudo) => new(rules.GetUngrouped(isPseudo), _grouped);

        /// <summary>
        /// Gets if the candidates have the given matches again.
        /// </summary>
        public Boolean IsSame(List<StyleCollectionExtensions.RuleMatch> matches)
        {
            if (matches.Count != _matches.Length)
            {
                return false;
            }

            for (var i = 0; i < _matches.Length; i++)
            {
                var former = _matches[i];
                var current = matches[i];

                // the matching selector of a list tells the priority
                if (!ReferenceEquals(former.Rule, current.Rule) || former.LayerRank != current.LayerRank || former.Priority != current.Priority)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Collects the volatile candidates and their matches while an element is matched.
        /// </summary>
        public struct Recorder
        {
            // most elements have a volatile candidate (e.g. of the default sheet), so what is
            // collected is copied from lists used again, which only takes the space needed
            [ThreadStatic]
            private static List<Int32>? _groupedBuffer;
            [ThreadStatic]
            private static List<StyleCollectionExtensions.RuleMatch>? _matchesBuffer;

            private Boolean _isVolatile;
            private List<Int32>? _grouped;
            private List<StyleCollectionExtensions.RuleMatch>? _matches;

            public void Add(Int32 index, Boolean isGrouped, List<StyleCollectionExtensions.RuleMatch> matches, Int32 start)
            {
                _isVolatile = true;

                if (isGrouped)
                {
                    (_grouped ??= Take(ref _groupedBuffer)).Add(index);
                }

                for (var i = start; i < matches.Count; i++)
                {
                    (_matches ??= Take(ref _matchesBuffer)).Add(matches[i]);
                }
            }

            /// <summary>
            /// Gives what was collected, or null if no candidate is volatile.
            /// </summary>
            public VolatileMatches? Create()
            {
                if (!_isVolatile)
                {
                    return null;
                }

                var grouped = _grouped is null ? null : new List<Int32>(_grouped);
                var matches = _matches is null ? Array.Empty<StyleCollectionExtensions.RuleMatch>() : _matches.ToArray();
                Return(ref _groupedBuffer, _grouped);
                Return(ref _matchesBuffer, _matches);
                return grouped is null && matches.Length == 0 ? None : new VolatileMatches(grouped, matches);
            }

            // matching may compute the style of another element, which then gets a list of its own
            private static List<T> Take<T>(ref List<T>? buffer)
            {
                var list = buffer ?? new List<T>();
                buffer = null;
                return list;
            }

            private static void Return<T>(ref List<T>? buffer, List<T>? list)
            {
                if (list is not null)
                {
                    list.Clear();
                    buffer = list;
                }
            }
        }
    }
}
