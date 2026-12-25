#nullable enable
namespace AngleSharp.Css.Dom
{
    using AngleSharp.Dom;
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Implemented by what lays out a document, to tell the size of the elements that the size
    /// queries of @container rules ask for. Without one only the sizes that follow from the
    /// styles alone are known, e.g. the width of block boxes in normal flow.
    /// </summary>
    public interface ICssContainerSizeProvider
    {
        /// <summary>
        /// Gets the size of the content box of an element as known from the last layout. This is
        /// asked while styles are computed, i.e., it must neither compute styles nor lay out.
        /// </summary>
        /// <param name="element">The query container, or an ancestor of it.</param>
        /// <param name="width">The width in CSS pixels.</param>
        /// <param name="height">The height in CSS pixels.</param>
        /// <returns>True if the size is known, otherwise false.</returns>
        Boolean TryGetContentSize(IElement element, out Double width, out Double height);
    }

    /// <summary>
    /// Connects a browsing context with what knows the sizes of the elements of its documents.
    /// </summary>
    public static class CssContainerSizeExtensions
    {
        private static readonly ConditionalWeakTable<IBrowsingContext, ICssContainerSizeProvider> Providers = new();

        /// <summary>
        /// Sets what gives the sizes of query containers in the documents of the context, or
        /// removes it with null. The styles computed from then on use it.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="provider">The provider, or null.</param>
        public static void SetContainerSizeProvider(this IBrowsingContext context, ICssContainerSizeProvider? provider)
        {
            context = context ?? throw new ArgumentNullException(nameof(context));
            Providers.Remove(context);

            if (provider is not null)
            {
                Providers.Add(context, provider);
            }
        }

        internal static ICssContainerSizeProvider? GetContainerSizeProvider(this IBrowsingContext context) =>
            Providers.TryGetValue(context, out var provider) ? provider : null;
    }
}
