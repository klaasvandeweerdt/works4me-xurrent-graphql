using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Works4me.Xurrent.GraphQL.Tests.Unit.Builders
{
    /// <summary>
    /// Verifies that nested user pagination returns the same users for bulk and single-CI queries.
    /// </summary>
    public sealed class ConfigurationItemPaginationSpecs
    {
        /// <summary>
        /// Verifies that the next root page starts its user connection from the first page.
        /// </summary>
        [Fact]
        public async Task GetAsync_ReturnsSameUsersForBulkAndSingleConfigurationItemQueries()
        {
            const string targetId = "target-ci";
            object firstCiUserPage = CreateConfigurationItem("first-ci", "first-ci-user-1", "first-ci-users-1");
            object firstCiLastUserPage = CreateConfigurationItem("first-ci", "first-ci-user-2");
            object targetUserPage = CreateConfigurationItem(targetId, "target-user-1", "target-ci-users-1");
            object targetLastUserPage = CreateConfigurationItem(targetId, "target-user-2");

            using (PaginationHandler handler = new(
                ("configurationItems(first:1)", "users(first:1)", new { configurationItems = CreatePage(firstCiUserPage, "ci-page-1") }),
                ("page0:node(id:\"first-ci\")", "users(first:1 after: \"first-ci-users-1\")", new { page0 = firstCiLastUserPage }),
                ("configurationItems(first:1 after: \"ci-page-1\")", "users(first:1)", new { configurationItems = CreatePage(targetUserPage) }),
                ("page0:node(id:\"target-ci\")", "users(first:1 after: \"target-ci-users-1\")", new { page0 = targetLastUserPage }),
                ("node(id: \"target-ci\")", "users(first:1)", new { node = targetUserPage }),
                ("page0:node(id:\"target-ci\")", "users(first:1 after: \"target-ci-users-1\")", new { page0 = targetLastUserPage })))
            {
                using (XurrentClient client = new(new AuthenticationToken("ci-pagination-unit-test"), "test-account", "example.invalid") { DefaultItemsPerRequest = 1 })
                {
                    FieldInfo httpClientField = typeof(XurrentClient).GetField("_httpClient", BindingFlags.Instance | BindingFlags.NonPublic)!;
                    ((HttpClient)httpClientField.GetValue(client)!).Dispose();
                    httpClientField.SetValue(client, new HttpClient(handler, disposeHandler: false));

                    CancellationToken ct = TestContext.Current.CancellationToken;
                    PersonQuery users = new PersonQuery().ItemsPerRequest(1).Select(PersonField.Id);
                    ReadOnlyDataCollection<ConfigurationItem> bulk = await client.GetAsync(new ConfigurationItemQuery().SelectUsers(users), ct);
                    ReadOnlyDataCollection<ConfigurationItem> direct = await client.GetAsync(new ConfigurationItemQuery().WithId(targetId).SelectUsers(users), ct);

                    Assert.Equal(new[] { "first-ci", targetId }, bulk.Select(ci => ci.Id).OrderBy(id => id, System.StringComparer.Ordinal));
                    ConfigurationItem bulkTarget = Assert.Single(bulk, ci => ci.Id == targetId);
                    ConfigurationItem directTarget = Assert.Single(direct);
                    Assert.Equal(targetId, directTarget.Id);

                    string[] expected = { "target-user-1", "target-user-2" };
                    Assert.NotNull(bulkTarget.Users);
                    Assert.NotNull(directTarget.Users);
                    Assert.Equal(expected, bulkTarget.Users.Select(user => user.Id).OrderBy(id => id, System.StringComparer.Ordinal));
                    Assert.Equal(expected, directTarget.Users.Select(user => user.Id).OrderBy(id => id, System.StringComparer.Ordinal));
                    Assert.Empty(handler.PendingRequests);
                }
            }
        }

        /// <summary>
        /// Creates a CI response with one page of its users.
        /// </summary>
        /// <param name="id">The CI ID.</param>
        /// <param name="userId">The user ID returned on this page.</param>
        /// <param name="cursor">The cursor for continuing user pagination, if any.</param>
        /// <returns>The CI response object.</returns>
        private static object CreateConfigurationItem(string id, string userId, string? cursor = null)
        {
            return new { id, users = CreatePage(new { id = userId }, cursor) };
        }

        /// <summary>
        /// Creates a GraphQL connection response containing a single node.
        /// </summary>
        /// <param name="node">The node returned on this page.</param>
        /// <param name="cursor">The cursor for continuing pagination, if any.</param>
        /// <returns>The connection response object.</returns>
        private static object CreatePage(object node, string? cursor = null)
        {
            return new { nodes = new[] { node }, pageInfo = new { endCursor = cursor, hasNextPage = cursor is not null } };
        }

        /// <summary>
        /// Checks outgoing pagination arguments and supplies the corresponding mock responses.
        /// </summary>
        private sealed class PaginationHandler : HttpMessageHandler
        {
            /// <summary>
            /// Gets the requests that the client has yet to send.
            /// </summary>
            public Queue<(string Root, string Users, object Data)> PendingRequests { get; }

            /// <summary>
            /// Initializes the handler with the expected request sequence.
            /// </summary>
            /// <param name="requests">The expected root and user arguments and response data.</param>
            public PaginationHandler(params (string Root, string Users, object Data)[] requests)
            {
                PendingRequests = new(requests);
            }

            /// <summary>
            /// Validates a query and returns its queued response without making a network request.
            /// </summary>
            /// <param name="request">The GraphQL HTTP request.</param>
            /// <param name="cancellationToken">The token used to cancel the request.</param>
            /// <returns>The mocked GraphQL HTTP response.</returns>
            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Assert.NotEmpty(PendingRequests);
                (string Root, string Users, object Data) expected = PendingRequests.Dequeue();

                using (JsonDocument body = JsonDocument.Parse(await request.Content!.ReadAsStringAsync()))
                {
                    string query = body.RootElement.GetProperty("query").GetString()!;
                    Assert.Contains(expected.Root, query);
                    Assert.Contains(expected.Users, query);
                }

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(JsonSerializer.Serialize(new { data = expected.Data }), Encoding.UTF8, "application/json")
                };
            }
        }
    }
}
