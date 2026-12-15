using System;

namespace Works4me.Xurrent.GraphQL.Builders
{
    /// <summary>
    /// Represents pagination state information for a specific field in a GraphQL query or response.
    /// </summary>
    internal sealed class ExecutionPageInfo
    {
        /// <summary>
        /// Gets the name of the field associated with this pagination info.
        /// </summary>
        public string FieldName { get; }

        /// <summary>
        /// Gets the type of the object under this field, used to match inline fragments.
        /// </summary>
        public Type? DataType => Item?.GetType();

        /// <summary>
        /// Gets the response item reached by this path segment.
        /// </summary>
        public IDataItem? Item { get; }

        /// <summary>
        /// Gets the destination page when this segment identifies a connection.
        /// </summary>
        public IPagedResponse? Page { get; }

        /// <summary>
        /// Gets the remainder of the path to the connection whose cursor was returned.
        /// </summary>
        public ExecutionPageInfo? Child { get; }

        /// <summary>
        /// Gets the depth in the query hierarchy at which this pagination info applies.
        /// </summary>
        public int Depth { get; }

        /// <summary>
        /// Gets the end cursor to use for fetching the next page, if available.
        /// </summary>
        public string? EndCursor { get; }

        /// <summary>
        /// Gets a value indicating whether there are more pages available for this field.
        /// </summary>
        public bool HasNextPage { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExecutionPageInfo"/> class.
        /// </summary>
        /// <param name="fieldName">The name of the field associated with this pagination info.</param>
        /// <param name="depth">The depth in the query hierarchy.</param>
        /// <param name="endCursor">The end cursor for pagination.</param>
        /// <param name="hasNextPage">True if there are additional pages to fetch; otherwise, false.</param>
        /// <param name="page">The destination page for connection segments.</param>
        public ExecutionPageInfo(string fieldName, int depth, string? endCursor, bool hasNextPage, IPagedResponse? page = null)
        {
            FieldName = fieldName;
            Depth = depth;
            EndCursor = endCursor;
            HasNextPage = hasNextPage;
            Page = page;
        }

        /// <summary>
        /// Initializes a path segment that encloses an existing connection cursor.
        /// </summary>
        /// <param name="fieldName">The name of the enclosing field.</param>
        /// <param name="item">The response object in that field.</param>
        /// <param name="child">The rest of the path and its cursor.</param>
        private ExecutionPageInfo(string fieldName, IDataItem item, ExecutionPageInfo child)
            : this(fieldName, child.Depth, child.EndCursor, child.HasNextPage)
        {
            Item = item;
            Child = child;
        }

        /// <summary>
        /// Prepends the response field and object type leading to this connection.
        /// </summary>
        /// <param name="fieldName">The GraphQL field name.</param>
        /// <param name="item">The child object in the response.</param>
        /// <returns>The cursor record with the enclosing field prepended to its path.</returns>
        public ExecutionPageInfo Prepend(string fieldName, IDataItem item)
        {
            return new ExecutionPageInfo(fieldName, item, this);
        }
    }
}
