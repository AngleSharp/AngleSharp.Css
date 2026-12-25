namespace AngleSharp.Css.Values;

using System;

/// <summary>
/// A compute context that knows the query containers the container units (e.g. cqw) refer to.
/// </summary>
interface IContainerComputeContext
{
    /// <summary>
    /// Gets the length (in px) that is 100 of the given container unit, if known.
    /// </summary>
    Double? GetContainerSize(CssLengthValue.Unit unit);
}
