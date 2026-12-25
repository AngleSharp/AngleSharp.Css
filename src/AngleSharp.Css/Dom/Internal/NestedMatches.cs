#nullable enable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Dom;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Remembers which elements the rules enclosing a nested rule match, for the time the nested
    /// rule is matched against an element. A nested rule asks its parent once per &amp; and
    /// ancestor, and the parent does the same, so without this the time is exponential in the
    /// nesting depth (e.g. for &amp;&amp; { &amp;&amp; { ... } }).
    /// </summary>
    static class NestedMatches
    {
        [ThreadStatic]
        private static Dictionary<Key, Result>? _results;

        [ThreadStatic]
        private static Int32 _active;

        /// <summary>
        /// Keeps the results until the outermost scope is disposed: in between, neither the
        /// elements nor the rules change.
        /// </summary>
        public static Scope Begin()
        {
            _active++;
            return default;
        }

        public static Boolean TryGet(Object source, IElement element, IElement? scope, out Boolean matches, out Priority specificity)
        {
            if (_results is not null && _results.TryGetValue(new Key(source, element, scope), out var result))
            {
                matches = result.Matches;
                specificity = result.Specificity;
                return true;
            }

            matches = false;
            specificity = Priority.Zero;
            return false;
        }

        public static void Set(Object source, IElement element, IElement? scope, Boolean matches, Priority specificity) =>
            (_results ??= new Dictionary<Key, Result>())[new Key(source, element, scope)] = new Result(matches, specificity);

        public readonly struct Scope : IDisposable
        {
            public void Dispose()
            {
                if (--_active == 0)
                {
                    // holds on to elements otherwise
                    _results = null;
                }
            }
        }

        private readonly struct Result
        {
            public Result(Boolean matches, Priority specificity)
            {
                Matches = matches;
                Specificity = specificity;
            }

            public Boolean Matches { get; }

            public Priority Specificity { get; }
        }

        private readonly struct Key : IEquatable<Key>
        {
            private readonly Object _source;
            private readonly IElement _element;
            private readonly IElement? _scope;

            public Key(Object source, IElement element, IElement? scope)
            {
                _source = source;
                _element = element;
                _scope = scope;
            }

            public Boolean Equals(Key other) =>
                ReferenceEquals(_source, other._source) && ReferenceEquals(_element, other._element) && ReferenceEquals(_scope, other._scope);

            public override Boolean Equals(Object? obj) => obj is Key other && Equals(other);

            public override Int32 GetHashCode() =>
                unchecked((RuntimeHelpers.GetHashCode(_source) * 31 + RuntimeHelpers.GetHashCode(_element)) * 31 + (_scope is null ? 0 : RuntimeHelpers.GetHashCode(_scope)));
        }
    }
}
