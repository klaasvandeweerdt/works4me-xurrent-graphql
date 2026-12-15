using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Works4me.Xurrent.GraphQL.Builders
{
    internal sealed partial class ExecutionBuilder
    {
        /// <summary>
        /// Gets the root selection used to resolve response paths.
        /// </summary>
        internal ExecutionNode RootSelection => _root;

        /// <summary>
        /// Gets the estimated node cost for one aliased connection continuation.
        /// </summary>
        /// <param name="request">The selection for the continuation.</param>
        /// <returns>The requested node count including the anchor.</returns>
        public static int GetNestedRequestCost(NestedPageRequest request)
        {
            int items = request.Connection[0].ItemsPerRequest ?? 1;
            int count = AddRequestedNodeCounts(1, items);

            foreach (ExecutionNode fragment in request.Connection)
                count = AddRequestedNodeCounts(count, GetRequestedNodeCount(fragment, items, false));

            return count;
        }

        /// <summary>
        /// Builds a query for the supplied connection selections and cursors.
        /// </summary>
        /// <param name="followUps">The selections and their owner-specific cursors in alias order.</param>
        /// <returns>The GraphQL query for the batch.</returns>
        public static string BuildNestedQuery(IReadOnlyList<(NestedPageRequest Request, string Cursor)> followUps)
        {
            StringBuilder query = new("query {");
            for (int index = 0; index < followUps.Count; index++)
            {
                (NestedPageRequest request, string cursor) = followUps[index];
                query.Append(' ').Append(GetNestedAlias(index)).Append(':');
                AppendNestedFollowUp(query, request, cursor);
            }

            return query.Append('}').ToString();
        }


        /// <summary>
        /// Returns the response alias for a follow-up's position in a batch.
        /// </summary>
        /// <param name="index">The zero-based position in the batch.</param>
        /// <returns>The alias used for the request and its response.</returns>
        public static string GetNestedAlias(int index)
        {
            return $"page{index}";
        }

        /// <summary>
        /// Serializes one owner-scoped follow-up without modifying the original query selection.
        /// </summary>
        /// <param name="query">The query being built.</param>
        /// <param name="request">The owner and connection selection.</param>
        /// <param name="cursor">The cursor for this connection.</param>
        private static void AppendNestedFollowUp(StringBuilder query, NestedPageRequest request, string cursor)
        {
            if (request.AnchorId is string id)
                query.Append("node(id:").Append(JsonSerializer.Serialize(id)).Append("){id ... on ").Append(request.Anchor.DataTypeName).Append('{');
            else
                query.Append(request.Anchor.Name).Append('{');

            foreach ((ExecutionNode node, bool onType) in request.Path)
            {
                query.Append(node.Name).Append('{');
                if (onType)
                    query.Append("__typename ... on ").Append(node.DataTypeName).Append('{');
            }

            ExecutionNode connection = request.Connection[0];
            if (request.OnType)
            {
                query.Append(connection.Name).Append("(first:").Append(connection.ItemsPerRequest)
                    .Append(" after: ").Append(JsonSerializer.Serialize(cursor)).Append("){nodes{__typename ");
                AppendOnTypeSelections(query, request.Connection, connection.Depth + 1);
                query.Append("} pageInfo{endCursor hasNextPage}}");
            }
            else
            {
                AppendGraphQLQuery(query, connection, connection.Depth, false, cursor);
            }

            foreach ((ExecutionNode _, bool onType) in request.Path)
                query.Append(onType ? "}}" : "}");

            query.Append(request.AnchorId is null ? "}" : "}}");
        }
    }
}
