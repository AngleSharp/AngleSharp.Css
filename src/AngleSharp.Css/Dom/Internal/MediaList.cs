#nullable disable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Parser;
    using AngleSharp.Dom;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    /// <summary>
    /// Represents a list of media elements.
    /// </summary>
    sealed class MediaList : IMediaList
    {
        #region Fields

        private readonly IBrowsingContext _context;
        private readonly List<ICssMedium> _media;
        // what the list belongs to (see CssStyleVersion), if a sheet or a rule
        private readonly ICssStyleSheet _sheet;
        private readonly ICssRule _rule;

        private static readonly CssMedium replacementMedium = new(CssKeywords.All, inverse: true, exclusive: false);

        #endregion

        #region ctor

        internal MediaList(IBrowsingContext context)
        {
            _context = context;
            _media = new List<ICssMedium>();
        }

        internal MediaList(IBrowsingContext context, ICssStyleSheet sheet)
            : this(context)
        {
            _sheet = sheet;
        }

        internal MediaList(IBrowsingContext context, ICssRule rule)
            : this(context)
        {
            _rule = rule;
        }

        #endregion

        #region Index

        public String this[Int32 index] => _media[index].ToCss();

        #endregion

        #region Properties

        public Int32 Length => _media.Count;

        public ICssParser Parser => _context.GetService<ICssParser>();

        public IFeatureValidatorFactory ValidatorFactory => _context.GetService<IFeatureValidatorFactory>();

        public String MediaText
        {
            get => this.ToCss();
            set => SetMediaText(value, throwOnError: true);
        }

        #endregion

        #region Methods

        private void Advance()
        {
            if (_sheet is not null)
            {
                CssStyleVersion.Advance(_sheet);
            }
            else if (_rule is not null)
            {
                CssStyleVersion.Advance(_rule);
            }
        }

        public void SetMediaText(String value, Boolean throwOnError)
        {
            Advance();
            _media.Clear();
            var v = String.IsNullOrEmpty(value) ? String.Empty : value;
            var media = MediaParser.Parse(v, ValidatorFactory) ?? Enumerable.Repeat<CssMedium>(null, 1);

            if (throwOnError && media.Contains(null))
            {
                throw new DomException(DomError.Syntax);
            }

            _media.AddRange(media.Select(m => m ?? replacementMedium));
        }

        public void Add(String newMedium)
        {
            var medium = MediumParser.Parse(newMedium, ValidatorFactory) ?? throw new DomException(DomError.Syntax);
            _media.Add(medium);
            Advance();
        }

        public void Remove(String oldMedium)
        {
            var medium = MediumParser.Parse(oldMedium, ValidatorFactory) ?? throw new DomException(DomError.Syntax);

            for (var i = 0; i < _media.Count; i++)
            {
                if (_media[i].Equals(medium))
                {
                    _media.RemoveAt(i);
                    Advance();
                    return;
                }
            }

            throw new DomException(DomError.NotFound);
        }

        public void Replace(IEnumerable<ICssMedium> media)
        {
            Advance();
            _media.Clear();
            _media.AddRange(media);
        }

        public void ToCss(TextWriter writer, IStyleFormatter formatter)
        {
            if (_media.Count > 0)
            {
                _media[0].ToCss(writer, formatter);

                for (var i = 1; i < _media.Count; i++)
                {
                    writer.Write(", ");
                    _media[i].ToCss(writer, formatter);
                }
            }
        }

        #endregion

        #region IEnumerable implementation

        public IEnumerator<ICssMedium> GetEnumerator() => _media.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        #endregion
    }
}
