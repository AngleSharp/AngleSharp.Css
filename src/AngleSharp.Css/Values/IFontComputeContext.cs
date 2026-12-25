namespace AngleSharp.Css.Values;

using System;

/// <summary>
/// A compute context that knows the font sizes relevant for resolving relative lengths of an element.
/// </summary>
interface IFontComputeContext
{
    /// <summary>
    /// Gets the computed font size (in px) of the parent element.
    /// </summary>
    Double ParentFontSize { get; }

    /// <summary>
    /// Gets the computed font size (in px) of the element itself.
    /// </summary>
    Double FontSize { get; }

    /// <summary>
    /// Gets the computed font size (in px) of the root element.
    /// </summary>
    Double RootFontSize { get; }

    /// <summary>
    /// Gets the font size (in px) that rem refers to in the font-size of the element.
    /// </summary>
    Double FontSizeRemBase { get; }

    /// <summary>
    /// Gets the line height (in px) of the parent element, or the initial one for the root.
    /// </summary>
    Double ParentLineHeight { get; }

    /// <summary>
    /// Gets the line height (in px) of the element itself.
    /// </summary>
    Double LineHeight { get; }

    /// <summary>
    /// Gets the line height (in px) of the root element.
    /// </summary>
    Double RootLineHeight { get; }

    /// <summary>
    /// Gets the line height (in px) that rlh refers to in the font-size and line-height of the element.
    /// </summary>
    Double LineHeightRlhBase { get; }

    /// <summary>
    /// Gets if the inline axis of the root element is vertical.
    /// </summary>
    Boolean IsRootVertical { get; }
}
