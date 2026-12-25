namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css;
    using AngleSharp.Dom;
    using System;
    using System.Text.RegularExpressions;

    /// <summary>
    /// Take a regular expression.
    /// </summary>
    sealed class RegexpFunction : DocumentFunction
    {
        #region Fields

        // the pattern is the one of the style sheet, i.e., it may backtrack forever
        private static readonly TimeSpan Timeout = TimeSpan.FromMilliseconds(250);

        private readonly Regex? _regex;

        #endregion

        #region ctor

        public RegexpFunction(String url)
            : base(FunctionNames.Regexp, url)
        {
            _regex = CreateRegex(url);
        }

        #endregion

        #region Methods

        public override Boolean Matches(Url url)
        {
            try
            {
                return _regex is not null && _regex.IsMatch(url.Href);
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        private static Regex? CreateRegex(String? pattern)
        {
            try
            {
                return pattern is null ? null : new Regex(pattern, RegexOptions.ECMAScript | RegexOptions.CultureInvariant, Timeout);
            }
            catch (ArgumentException)
            {
                // an invalid pattern matches no document
                return null;
            }
        }

        #endregion
    }
}
