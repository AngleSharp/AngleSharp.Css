#nullable disable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Css.Parser;
    using AngleSharp.Text;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    /// Represents the base class for all style-rule similar rules.
    /// </summary>
    abstract class CssDeclarationRule : CssRule, ICssProperties
    {
        #region Fields

        private readonly List<ICssProperty> _declarations;
        private readonly HashSet<String> _contained;
        private readonly String _name;

        #endregion

        #region ctor

        internal CssDeclarationRule(ICssStyleSheet owner, CssRuleType type, String name, HashSet<String> contained)
            : base(owner, type)
        {
            _declarations = new List<ICssProperty>();
            _contained = contained;
            _name = name;
        }

        #endregion

        #region Properties

        public String this[String propertyName] => GetValue(propertyName);

        public Int32 Length => _declarations.Count;

        #endregion

        #region Methods

        public ICssProperty GetProperty(String propertyName) =>
            _declarations.Find(m => m.Name.Is(propertyName));

        public String GetPropertyValue(String propertyName) => GetValue(propertyName);

        public String GetPropertyPriority(String propertyName) => null;

        public void SetProperty(String propertyName, String propertyValue, String priority = null) =>
            SetValue(propertyName, propertyValue);

        public String RemoveProperty(String propertyName)
        {
            for (var i = 0; i < _declarations.Count; i++)
            {
                var declaration = _declarations[i];

                if (declaration.Name.Is(propertyName))
                {
                    _declarations.RemoveAt(i);
                    return declaration.Value;
                }
            }

            return null;
        }

        public IEnumerator<ICssProperty> GetEnumerator() => _declarations.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public override void ToCss(TextWriter writer, IStyleFormatter formatter)
        {
            var block = formatter.BlockDeclarations(_declarations);
            writer.Write(formatter.Rule(_name, null, block));
        }

        #endregion

        #region Helpers

        protected void ReplaceWith(CssDeclarationRule rule)
        {
            _declarations.Clear();
            _declarations.AddRange(rule._declarations);
        }

        private ICssProperty CreateNewProperty(String propertyName)
        {
            // Descriptors of the rule itself are always created. Anything else is
            // kept only when unknown declarations are included - the same switch
            // that preserves them in ordinary style rules. Without it the
            // declaration would be dropped silently.
            if (_contained.Contains(propertyName) || Owner.Context.IsAllowingUnknownDeclarations())
            {
                return Owner.Context.CreateProperty(propertyName);
            }

            return null;
        }

        protected String GetValue(String propertyName)
        {
            foreach (var declaration in _declarations)
            {
                if (declaration.Name.Is(propertyName))
                {
                    return declaration.Value;
                }
            }

            return String.Empty;
        }

        protected void SetValue(String propertyName, String valueText)
        {
            if (!String.IsNullOrEmpty(valueText))
            {
                var property = CreateNewProperty(propertyName);

                if (property is null)
                {
                    return;
                }

                property.Value = valueText;

                if (property.RawValue is null)
                {
                    // The value is not valid for this declaration; ignore it instead
                    // of storing an empty declaration that would serialize as "name: ".
                    return;
                }

                for (var i = 0; i < _declarations.Count; i++)
                {
                    if (_declarations[i].Name.Is(propertyName))
                    {
                        _declarations[i] = property;
                        return;
                    }
                }

                _declarations.Add(property);
            }
            else
            {
                RemoveProperty(propertyName);
            }
        }

        #endregion

    }
}
