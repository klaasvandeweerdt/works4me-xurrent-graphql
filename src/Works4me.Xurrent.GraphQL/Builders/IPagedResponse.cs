using System.Collections.Generic;

namespace Works4me.Xurrent.GraphQL.Builders
{
    /// <summary>
    /// Exposes the parts of a response page needed by the shared pagination engine.
    /// </summary>
    internal interface IPagedResponse
    {
        /// <summary>
        /// Gets the returned items.
        /// </summary>
        IEnumerable<IDataItem> Items { get; }

        /// <summary>
        /// Gets the continuation information returned for this page.
        /// </summary>
        PageInfo PageInfo { get; }

        /// <summary>
        /// Merges the completed page into this connection.
        /// </summary>
        /// <param name="page">The completed page.</param>
        void Merge(IPagedResponse page);
    }
}
