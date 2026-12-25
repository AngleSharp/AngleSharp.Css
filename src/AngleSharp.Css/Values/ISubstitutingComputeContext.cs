namespace AngleSharp.Css.Values
{
    using System;

    /// <summary>
    /// A context that substitutes the custom properties for all declarations of an element,
    /// within one budget (see CssSubstitutionBudget).
    /// </summary>
    interface ISubstitutingComputeContext
    {
        /// <summary>
        /// Substitutes the references of the value of the given property, if possible.
        /// </summary>
        String? Substitute(CssVariableValue value, String propertyName);
    }
}
