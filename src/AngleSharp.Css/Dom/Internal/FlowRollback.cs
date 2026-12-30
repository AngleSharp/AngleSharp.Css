namespace AngleSharp.Css.Dom
{
    using System;

    /// <summary>
    /// The writing mode and direction a cascade was rolled back with (see StyleCascade), and the
    /// way to do it again for other ones, as the ones of the element are only known once it has
    /// inherited from its parent.
    /// </summary>
    sealed class FlowRollback
    {
        private readonly LogicalProperties.Flow _flow;
        private readonly Func<LogicalProperties.Flow, CssStyleDeclaration> _create;

        public FlowRollback(LogicalProperties.Flow flow, Func<LogicalProperties.Flow, CssStyleDeclaration> create)
        {
            _flow = flow;
            _create = create;
        }

        /// <summary>
        /// Gets the declarations for the given writing mode and direction, or null if they are
        /// the ones that were used.
        /// </summary>
        public CssStyleDeclaration? GetStyle(LogicalProperties.Flow flow) => flow.Equals(_flow) ? null : _create(flow);

        /// <summary>
        /// Adds a change of the declarations that is made after the cascade.
        /// </summary>
        public FlowRollback Then(Action<CssStyleDeclaration> change) => new(_flow, flow =>
        {
            var style = _create(flow);
            change(style);
            return style;
        });
    }
}
