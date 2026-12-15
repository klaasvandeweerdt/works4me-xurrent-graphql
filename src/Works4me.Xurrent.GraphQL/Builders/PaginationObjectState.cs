using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Works4me.Xurrent.GraphQL.Builders
{
    /// <summary>
    /// Stores the children and pending connections for one object occurrence in the response.
    /// </summary>
    internal sealed class PaginationObjectState
    {
        private readonly ConditionalWeakTable<IDataItem, Dictionary<string, PaginationObjectState>> _children = new();
        private readonly Dictionary<string, PaginationConnectionState> _connections = new(StringComparer.Ordinal);

        /// <summary>
        /// Gets the GraphQL ID when the object can be addressed directly.
        /// </summary>
        public string? NodeId { get; }

        /// <summary>
        /// Initializes the object state.
        /// </summary>
        /// <param name="nodeId">The GraphQL ID, if present.</param>
        public PaginationObjectState(string? nodeId)
        {
            NodeId = nodeId;
        }

        /// <summary>
        /// Gets or creates the state for a child reached through the given field.
        /// </summary>
        /// <param name="field">The field leading to the child.</param>
        /// <param name="item">The particular child instance, including objects without IDs.</param>
        /// <returns>The state for this child occurrence.</returns>
        public PaginationObjectState GetChild(string field, IDataItem item)
        {
            Dictionary<string, PaginationObjectState> occurrences = _children.GetOrCreateValue(item);
            if (!occurrences.TryGetValue(field, out PaginationObjectState? child))
            {
                string? id = item is INode node && !string.IsNullOrEmpty(node.Id) ? node.Id : null;
                child = new PaginationObjectState(id);
                occurrences.Add(field, child);
            }

            return child;
        }

        /// <summary>
        /// Stores a pending connection for this owner.
        /// </summary>
        /// <param name="field">The connection field on this owner.</param>
        /// <param name="request">The selection used to build the follow-up.</param>
        /// <param name="destination">The response page that receives the additional items.</param>
        /// <param name="cursor">The cursor returned for this connection.</param>
        /// <returns>The pending connection state.</returns>
        public PaginationConnectionState AddConnection(string field, NestedPageRequest request, IPagedResponse destination, string cursor)
        {
            PaginationConnectionState state = new(this, request, destination, cursor);
            _connections.Add(field, state);
            return state;
        }

        /// <summary>
        /// Removes a completed connection from the pending state.
        /// </summary>
        /// <param name="field">The completed connection field.</param>
        public void CompleteConnection(string field)
        {
            _connections.Remove(field);
        }
    }

    /// <summary>
    /// Tracks the continuation and merge destination for one connection on one owner.
    /// </summary>
    internal sealed class PaginationConnectionState
    {
        /// <summary>
        /// Gets the owner occurrence in the state tree.
        /// </summary>
        public PaginationObjectState Owner { get; }

        /// <summary>
        /// Gets the query details for this follow-up.
        /// </summary>
        public NestedPageRequest Request { get; }

        /// <summary>
        /// Gets the response page to merge into.
        /// </summary>
        public IPagedResponse Destination { get; }

        /// <summary>
        /// Gets or sets the cursor for the next page of this connection.
        /// </summary>
        public string Cursor { get; set; }

        /// <summary>
        /// Initializes the pending connection.
        /// </summary>
        /// <param name="owner">The owner in the state tree.</param>
        /// <param name="request">The query details for the follow-up.</param>
        /// <param name="destination">The destination of the additional items.</param>
        /// <param name="cursor">The next-page cursor.</param>
        public PaginationConnectionState(PaginationObjectState owner, NestedPageRequest request, IPagedResponse destination, string cursor)
        {
            Owner = owner;
            Request = request;
            Destination = destination;
            Cursor = cursor;
        }
    }
}
