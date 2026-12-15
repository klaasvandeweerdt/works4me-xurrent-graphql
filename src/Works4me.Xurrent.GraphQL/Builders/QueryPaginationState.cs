using System.Collections.Generic;
using System.Linq;

namespace Works4me.Xurrent.GraphQL.Builders
{
    /// <summary>
    /// Owns the root cursor and nested pagination tree for one query execution.
    /// </summary>
    internal sealed class QueryPaginationState
    {
        private PaginationObjectState? _root;

        /// <summary>
        /// Gets the cursor used to request the current root page.
        /// </summary>
        public string? RootCursor { get; private set; }

        /// <summary>
        /// Discards the nested tree after its root page has been merged.
        /// </summary>
        public void ClearRootPage()
        {
            _root = null;
        }


        /// <summary>
        /// Gets the pending connections under the supplied root items.
        /// </summary>
        /// <param name="items">The items from the current root page.</param>
        /// <param name="selection">The selection for those items.</param>
        /// <param name="isRootSingleton">Whether a root field directly addresses the item.</param>
        /// <returns>The follow-ups for this root page.</returns>
        public List<PaginationConnectionState> BeginRootPage(IEnumerable<IDataItem> items, ExecutionNode selection, bool isRootSingleton)
        {
            List<PaginationConnectionState> requests = new();
            if (_root is not null)
                throw new XurrentExecutionException("The previous root pagination tree is still active.");

            PaginationObjectState root = new(null);
            _root = root;
            foreach (IDataItem item in items)
                AddNestedRequests(requests, root, selection.Name, item, selection, isRootSingleton);

            return requests;
        }

        /// <summary>
        /// Gets nested follow-ups under the items returned in a connection continuation.
        /// </summary>
        /// <param name="connection">The connection that produced the items.</param>
        /// <param name="page">The response page containing the items.</param>
        /// <returns>The follow-ups under the returned items.</returns>
        public static List<PaginationConnectionState> GetNestedRequests(PaginationConnectionState connection, IPagedResponse page)
        {
            List<PaginationConnectionState> requests = new();
            foreach (IDataItem item in page.Items)
                AddNestedRequests(requests, connection.Owner, connection.Request.Connection[0].Name, item, connection.Request.GetItemSelection(item), false);

            return requests;
        }

        /// <summary>
        /// Resolves each pending connection to its selection and nearest addressable ancestor.
        /// </summary>
        /// <param name="requests">The follow-up requests being collected.</param>
        /// <param name="parent">The parent scope in the current page tree.</param>
        /// <param name="field">The field through which the item was reached.</param>
        /// <param name="item">The initial item in a response path.</param>
        /// <param name="selection">The query selection for the item.</param>
        /// <param name="isRootSingleton">Whether the root field can address the item without an ID.</param>
        private static void AddNestedRequests(List<PaginationConnectionState> requests, PaginationObjectState parent, string field, IDataItem item, ExecutionNode selection, bool isRootSingleton)
        {
            foreach (ExecutionPageInfo path in SingleObjectPagination.GetPageInfo(item, selection.Depth + 1))
            {
                if (!path.HasNextPage)
                    continue;

                ExecutionNode current = selection;
                ExecutionNode anchor = selection;
                PaginationObjectState owner = parent.GetChild(field, item);
                string? anchorId = owner.NodeId;
                bool addressable = isRootSingleton || anchorId is not null;
                List<(ExecutionNode Node, bool OnType)> fields = new();
                ExecutionPageInfo segment = path;

                while (segment.Child is ExecutionPageInfo child)
                {
                    (IReadOnlyList<ExecutionNode> nodes, bool onType) = FindFollowUpSelection(current, segment.FieldName);
                    IDataItem childItem = segment.Item!;
                    current = nodes.FirstOrDefault(node => node.DataType.IsInstanceOfType(childItem))
                        ?? throw new XurrentExecutionException($"No query selection matched '{segment.FieldName}' on a pagination path.");

                    owner = owner.GetChild(segment.FieldName, childItem);
                    if (owner.NodeId is string childId)
                    {
                        anchor = current;
                        anchorId = childId;
                        addressable = true;
                        fields.Clear();
                    }
                    else
                    {
                        fields.Add((current, onType));
                        addressable &= !current.IsConnection;
                    }

                    segment = child;
                }

                if (!addressable || segment.EndCursor is not string cursor || cursor.Length == 0 || segment.Page is null)
                    throw new XurrentExecutionException($"Cannot continue '{segment.FieldName}' without an addressable owner and a continuation cursor.");

                (IReadOnlyList<ExecutionNode> connection, bool isOnType) = FindFollowUpSelection(current, segment.FieldName);
                NestedPageRequest request = new(anchor, anchorId, fields, connection, isOnType);
                requests.Add(owner.AddConnection(segment.FieldName, request, segment.Page, cursor));
            }
        }

        /// <summary>
        /// Finds the ordinary selection or concrete fragment selections for a response field.
        /// </summary>
        /// <param name="owner">The query selection for the owner object.</param>
        /// <param name="field">The response field name.</param>
        /// <returns>The matching selections and whether they use inline fragments.</returns>
        private static (IReadOnlyList<ExecutionNode> Nodes, bool OnType) FindFollowUpSelection(ExecutionNode owner, string field)
        {
            ExecutionNode? direct = owner.Queries.Find(node => node.Name == field);
            if (direct is not null)
                return (new[] { direct }, false);

            List<ExecutionNode> fragments = owner.OnTypeQueries.FindAll(node => node.Name == field);
            if (fragments.Count == 0)
                throw new XurrentExecutionException($"No query selection matched pagination field '{field}'.");

            return (fragments, true);
        }

        /// <summary>
        /// Takes the next group of pending connections within the per-request limits.
        /// </summary>
        /// <param name="pending">The pending follow-ups in request order.</param>
        /// <param name="batch">The connections included in the batch.</param>
        /// <returns>The selections and cursors to send to the builder.</returns>
        public static List<(NestedPageRequest Request, string Cursor)> TakeBatch(Queue<PaginationConnectionState> pending, List<PaginationConnectionState> batch)
        {
            const int maximumFollowUps = 25;
            int requestedNodes = 0;
            List<(NestedPageRequest Request, string Cursor)> followUps = new();
            while (pending.Count > 0 && batch.Count < maximumFollowUps)
            {
                PaginationConnectionState state = pending.Peek();
                int cost = ExecutionBuilder.GetNestedRequestCost(state.Request);
                if (cost > ExecutionBuilder.MaximumRequestedNodeCount)
                    throw new XurrentQueryException("The connection continuation exceeds the Xurrent GraphQL limit of 500,000 total nodes.");

                if (requestedNodes + cost > ExecutionBuilder.MaximumRequestedNodeCount)
                    break;

                followUps.Add((state.Request, state.Cursor));
                batch.Add(pending.Dequeue());
                requestedNodes += cost;
            }

            return followUps;
        }


        /// <summary>
        /// Advances the root collection after all nested follow-ups for its current page have completed.
        /// </summary>
        /// <param name="pageInfo">The continuation information for the root collection.</param>
        /// <param name="isRootCollection">Whether the root query returns a collection.</param>
        /// <returns>Whether another root page is available.</returns>
        public bool AdvanceRootPage(PageInfo pageInfo, bool isRootCollection)
        {
            if (!isRootCollection || !pageInfo.HasNextPage)
                return false;

            if (string.IsNullOrEmpty(pageInfo.EndCursor) || pageInfo.EndCursor == RootCursor)
                throw new XurrentExecutionException("The root connection did not return a new continuation cursor.");

            RootCursor = pageInfo.EndCursor;
            return true;
        }

    }
}
