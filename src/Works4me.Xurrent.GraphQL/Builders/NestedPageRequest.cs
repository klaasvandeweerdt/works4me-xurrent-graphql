using System.Collections.Generic;

namespace Works4me.Xurrent.GraphQL.Builders
{
    /// <summary>
    /// Describes a follow-up for one connection on one response object.
    /// </summary>
    internal sealed class NestedPageRequest
    {
        /// <summary>
        /// Gets the selection at the addressable ancestor.
        /// </summary>
        public ExecutionNode Anchor { get; }

        /// <summary>
        /// Gets the ancestor's GraphQL ID, or null when the root field addresses a singleton.
        /// </summary>
        public string? AnchorId { get; }

        /// <summary>
        /// Gets the single-object fields between the ancestor and the connection.
        /// </summary>
        public IReadOnlyList<(ExecutionNode Node, bool OnType)> Path { get; }

        /// <summary>
        /// Gets the selection for the connection and each of its inline fragments.
        /// </summary>
        public IReadOnlyList<ExecutionNode> Connection { get; }

        /// <summary>
        /// Gets whether the connection selection uses inline fragments.
        /// </summary>
        public bool OnType { get; }

        /// <summary>
        /// Initializes a request for the supplied owner, path and cursor.
        /// </summary>
        /// <param name="anchor">The selection for the addressable ancestor.</param>
        /// <param name="anchorId">The ancestor ID, if it is addressed through node.</param>
        /// <param name="path">The single-object fields leading to the connection.</param>
        /// <param name="connection">The connection selection and its fragments.</param>
        /// <param name="onType">Whether the connection uses inline fragments.</param>
        public NestedPageRequest(ExecutionNode anchor, string? anchorId, IReadOnlyList<(ExecutionNode Node, bool OnType)> path,
            IReadOnlyList<ExecutionNode> connection, bool onType)
        {
            Anchor = anchor;
            AnchorId = anchorId;
            Path = path;
            Connection = connection;
            OnType = onType;
        }

        /// <summary>
        /// Gets the query selection for an item returned by this connection.
        /// </summary>
        /// <param name="item">The returned item.</param>
        /// <returns>The selection matching the item's concrete type.</returns>
        public ExecutionNode GetItemSelection(IDataItem item)
        {
            foreach (ExecutionNode node in Connection)
            {
                if (node.DataType.IsInstanceOfType(item))
                    return node;
            }

            throw new XurrentExecutionException($"No query selection matched an item in '{Connection[0].Name}'.");
        }
    }
}
