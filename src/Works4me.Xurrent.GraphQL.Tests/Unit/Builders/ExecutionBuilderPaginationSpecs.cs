using Works4me.Xurrent.GraphQL.Builders;
using Xunit;

namespace Works4me.Xurrent.GraphQL.Tests.Unit.Builders
{
    public class ExecutionBuilderPaginationSpecs
    {
        [Fact]
        public void UpdateCursors_ResetsNotesWhenAdvancingRequestPage()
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

            Assert.Equal(1, builder.UpdateCursors("requests", requests));
            Assert.Contains("notes(first:100 after: \"notes-100\")", builder.GetGraphQLQuery());
            Assert.DoesNotContain("after: \"requests-300\"", builder.GetGraphQLQuery());

            notes.PageInfo.EndCursor = "notes-200";
            Assert.Equal(1, builder.UpdateCursors("requests", requests));
            Assert.Contains("notes(first:100 after: \"notes-200\")", builder.GetGraphQLQuery());

            notes.PageInfo.HasNextPage = false;
            Assert.Equal(0, builder.UpdateCursors("requests", requests));
            string nextRequestPage = builder.GetGraphQLQuery();
            Assert.Contains("requests(first:100 after: \"requests-300\")", nextRequestPage);
            Assert.Contains("notes(first:100)", nextRequestPage);
            Assert.DoesNotContain("notes-200", nextRequestPage);
            Assert.Contains("subject", nextRequestPage);
            Assert.Contains("text", nextRequestPage);

            // The new request page starts its own note pagination from the beginning.
            notes.PageInfo = new PageInfo { EndCursor = "new-request-notes-100", HasNextPage = true };
            requests.PageInfo.EndCursor = "requests-400";
            Assert.Equal(1, builder.UpdateCursors("requests", requests));
            Assert.Contains("after: \"new-request-notes-100\"", builder.GetGraphQLQuery());
            Assert.Contains("after: \"requests-300\"", builder.GetGraphQLQuery());
        }

        [Fact]
        public void UpdateCursors_ResetsDescendantsInOnTypeBranchesAndPreservesAncestorCursor()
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
            Assert.Equal(0, builder.UpdateCursors("agileBoards", data));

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

            Assert.Equal(3, builder.UpdateCursors("agileBoards", data));
            Assert.Contains("after: \"requests-100\"", builder.GetGraphQLQuery());
            requests.PageInfo.HasNextPage = false;
            Assert.Equal(1, builder.UpdateCursors("agileBoards", data));
            Assert.DoesNotContain("after: \"requests-100\"", builder.GetGraphQLQuery());
            Assert.Contains("after: \"columns-100\"", builder.GetGraphQLQuery());
            Assert.Contains("after: \"boards-100\"", builder.GetGraphQLQuery());

            columns.PageInfo.HasNextPage = false;
            Assert.Equal(0, builder.UpdateCursors("agileBoards", data));
            Assert.Contains("after: \"boards-200\"", builder.GetGraphQLQuery());
            Assert.DoesNotContain("after: \"columns-100\"", builder.GetGraphQLQuery());
        }
    }
}
