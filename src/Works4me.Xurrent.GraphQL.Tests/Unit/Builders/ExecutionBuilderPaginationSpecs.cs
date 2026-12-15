using System.Collections.Generic;
using Works4me.Xurrent.GraphQL.Builders;
using Xunit;

namespace Works4me.Xurrent.GraphQL.Tests.Unit.Builders
{
    public class ExecutionBuilderPaginationSpecs
    {
        [Fact]
        public void Pagination_ResetsNotesWhenAdvancingRequestPage()
        {
            RequestQuery query = new RequestQuery()
                .Select(RequestField.Id, RequestField.Subject)
                .SelectNotes(new NoteQuery().Select(NoteField.Id, NoteField.Text));
            ExecutionBuilder builder = new(query, 100);
            PagedResponse<Note> notes = new()
            {
                PageInfo = new PageInfo { EndCursor = "notes-100", HasNextPage = true }
            };
            notes.Data.Add(new Note { Id = "note-id" });
            PagedResponse<Request> requests = new()
            {
                PageInfo = new PageInfo { EndCursor = "requests-300", HasNextPage = true }
            };
            requests.Data.Add(new Request { Id = "request-id", NotesCollection = notes });

            string nested = BuildFollowUp(builder, requests.Data);
            Assert.Contains("node(id:\"request-id\")", nested);
            Assert.Contains("notes(first:100 after: \"notes-100\")", nested);
            Assert.DoesNotContain("after: \"requests-300\"", nested);

            notes.PageInfo.EndCursor = "notes-200";
            Assert.Contains("notes(first:100 after: \"notes-200\")", BuildFollowUp(builder, requests.Data));

            notes.PageInfo.HasNextPage = false;
            QueryPaginationState pagination = new();
            Assert.True(pagination.AdvanceRootPage(requests.PageInfo, true));
            string nextRequestPage = builder.GetGraphQLQuery(pagination.RootCursor);
            Assert.Contains("requests(first:100 after: \"requests-300\")", nextRequestPage);
            Assert.Contains("notes(first:100)", nextRequestPage);
            Assert.DoesNotContain("notes-200", nextRequestPage);
            Assert.Contains("subject", nextRequestPage);
            Assert.Contains("text", nextRequestPage);

            // The new request page starts its own note pagination from the beginning.
            notes.PageInfo = new PageInfo { EndCursor = "new-request-notes-100", HasNextPage = true };
            requests.PageInfo.EndCursor = "requests-400";
            Assert.Contains("after: \"new-request-notes-100\"", BuildFollowUp(builder, requests.Data));
            Assert.Equal("requests-300", pagination.RootCursor);
        }

        [Fact]
        public void Pagination_DistinguishesTeamsUnderMemberAndRequestedFor()
        {
            RequestQuery query = new RequestQuery().ItemsPerRequest(1)
                .SelectMember(new PersonQuery().Select(PersonField.Id)
                    .SelectTeams(new TeamQuery().ItemsPerRequest(1).Select(TeamField.Id)))
                .SelectRequestedFor(new PersonQuery().Select(PersonField.Id)
                    .SelectTeams(new TeamQuery().ItemsPerRequest(1).Select(TeamField.Id)));
            ExecutionBuilder builder = new(query, 100);
            PagedResponse<Team> memberTeams = new()
            {
                PageInfo = new PageInfo { EndCursor = "member-cursor", HasNextPage = true }
            };
            PagedResponse<Team> requestedForTeams = new()
            {
                PageInfo = new PageInfo { EndCursor = "requested-for-cursor", HasNextPage = true }
            };
            PagedResponse<Request> response = new()
            {
                PageInfo = new PageInfo { EndCursor = "root-cursor", HasNextPage = true }
            };
            response.Data.Add(new Request
            {
                Id = "request",
                Member = new Person { Id = "member", TeamsCollection = memberTeams },
                RequestedFor = new Person { Id = "requested-for", TeamsCollection = requestedForTeams }
            });

            string nextQuery = BuildFollowUp(builder, response.Data);
            Assert.Contains("page0:node(id:\"member\"){id ... on Person{teams(first:1 after: \"member-cursor\")", nextQuery);
            Assert.Contains("page1:node(id:\"requested-for\"){id ... on Person{teams(first:1 after: \"requested-for-cursor\")", nextQuery);
            Assert.DoesNotContain("after: \"root-cursor\"", nextQuery);
        }

        [Fact]
        public void Pagination_UsesTheCursorOnAPolymorphicConnection()
        {
            AgileBoardQuery query = new AgileBoardQuery().ItemsPerRequest(1)
                .SelectColumns(new AgileBoardColumnQuery().ItemsPerRequest(1)
                    .SelectItems(new ProblemQuery().ItemsPerRequest(1))
                    .SelectItems(new RequestQuery().ItemsPerRequest(1)));
            ExecutionBuilder builder = new(query, 100);

            PagedResponse<IAgileBoardItem> items = new()
            {
                PageInfo = new PageInfo { EndCursor = "items-cursor", HasNextPage = true }
            };
            items.Data.Add(new Request { Id = "request" });
            PagedResponse<AgileBoardColumn> columns = new();
            columns.Data.Add(new AgileBoardColumn { Id = "column", ItemsCollection = items });
            PagedResponse<AgileBoard> response = new();
            response.Data.Add(new AgileBoard { Id = "board", ColumnsCollection = columns });

            string nextQuery = BuildFollowUp(builder, response.Data);
            Assert.Contains("items(first:1 after: \"items-cursor\")", nextQuery);
            Assert.Contains("... on Request", nextQuery);
            Assert.Contains("... on Problem", nextQuery);
        }

        [Fact]
        public void Pagination_ResetsDescendantsInOnTypeBranchesAndPreservesAncestorCursor()
        {
            AgileBoardQuery query = new AgileBoardQuery()
                .ItemsPerRequest(1)
                .SelectColumns(new AgileBoardColumnQuery()
                    .ItemsPerRequest(1)
                    .SelectItems(new ProblemQuery()
                        .ItemsPerRequest(1)
                        .SelectRequests(new RequestQuery().Select(RequestField.Id))));
            ExecutionBuilder builder = new(query, 100);
            PagedResponse<AgileBoard> data = new()
            {
                PageInfo = new PageInfo { EndCursor = "boards-100", HasNextPage = true }
            };
            QueryPaginationState pagination = new();
            Assert.True(pagination.AdvanceRootPage(data.PageInfo, true));

            PagedResponse<Request> requests = new()
            {
                PageInfo = new PageInfo { EndCursor = "requests-100", HasNextPage = true }
            };
            requests.Data.Add(new Request { Id = "request-id" });
            PagedResponse<IAgileBoardItem> items = new();
            items.Data.Add(new Problem { Id = "problem-id", RequestsCollection = requests });
            PagedResponse<AgileBoardColumn> columns = new()
            {
                PageInfo = new PageInfo { EndCursor = "columns-100", HasNextPage = true }
            };
            columns.Data.Add(new AgileBoardColumn { Id = "column-id", ItemsCollection = items });
            data.Data.Add(new AgileBoard { Id = "board-id", ColumnsCollection = columns });
            data.PageInfo.EndCursor = "boards-200";

            List<PaginationConnectionState> requestsForPage = pagination.BeginRootPage(data.Data, builder.RootSelection, false);
            Queue<PaginationConnectionState> pending = new(requestsForPage);
            List<PaginationConnectionState> batch = new();
            string followUp = ExecutionBuilder.BuildNestedQuery(QueryPaginationState.TakeBatch(pending, batch));
            Assert.Contains("node(id:\"board-id\")", followUp);
            Assert.Contains("after: \"columns-100\"", followUp);
            Assert.Contains("node(id:\"problem-id\")", followUp);
            Assert.Contains("after: \"requests-100\"", followUp);
            Assert.DoesNotContain("after: \"boards-100\"", followUp);

            pagination.ClearRootPage();
            Assert.True(pagination.AdvanceRootPage(data.PageInfo, true));
            string nextRoot = builder.GetGraphQLQuery(pagination.RootCursor);
            Assert.Contains("after: \"boards-200\"", nextRoot);
            Assert.DoesNotContain("after: \"columns-100\"", nextRoot);
            Assert.DoesNotContain("after: \"requests-100\"", nextRoot);
        }

        [Fact]
        public void Pagination_UsesDistinctCursorsForCisOnTheSameRootPage()
        {
            ConfigurationItemQuery query = new ConfigurationItemQuery().SelectUsers(new PersonQuery().ItemsPerRequest(1));
            ExecutionBuilder builder = new(query, 100);
            ConfigurationItem[] cis =
            {
                new()
                {
                    Id = "ci-a",
                    UsersCollection = new() { PageInfo = new PageInfo { EndCursor = "users-a", HasNextPage = true } }
                },
                new()
                {
                    Id = "ci-b",
                    UsersCollection = new() { PageInfo = new PageInfo { EndCursor = "users-b", HasNextPage = true } }
                },
                new()
                {
                    Id = "ci-complete",
                    UsersCollection = new() { PageInfo = new PageInfo { EndCursor = "users-complete", HasNextPage = false } }
                }
            };

            string followUp = BuildFollowUp(builder, cis);

            Assert.Contains("page0:node(id:\"ci-a\"){id ... on ConfigurationItem{users(first:1 after: \"users-a\")", followUp);
            Assert.Contains("page1:node(id:\"ci-b\"){id ... on ConfigurationItem{users(first:1 after: \"users-b\")", followUp);
            Assert.DoesNotContain("ci-complete", followUp);
        }

        /// <summary>
        /// Builds the first batch of follow-ups for the supplied root items.
        /// </summary>
        /// <param name="builder">The builder for the original query.</param>
        /// <param name="items">The items from the root page.</param>
        /// <returns>The GraphQL query for the first batch.</returns>
        private static string BuildFollowUp(ExecutionBuilder builder, IEnumerable<IDataItem> items)
        {
            QueryPaginationState pagination = new();
            Queue<PaginationConnectionState> pending = new(pagination.BeginRootPage(items, builder.RootSelection, false));
            return ExecutionBuilder.BuildNestedQuery(QueryPaginationState.TakeBatch(pending, new List<PaginationConnectionState>()));
        }
    }
}
