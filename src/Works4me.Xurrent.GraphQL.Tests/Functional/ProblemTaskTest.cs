using System.Threading.Tasks;
using Works4me.Xurrent.GraphQL.Tests.Extensions;
using Works4me.Xurrent.GraphQL.Tests.Shared;
using Xunit;

namespace Works4me.Xurrent.GraphQL.Tests.Functional
{
    public class ProblemTaskTest
    {
        private readonly XurrentClient _client = Client.Get();

        [Fact]
        public async Task Get()
        {
            ReadOnlyDataCollection<ProblemTask> problemTasks = await _client.GetAsync(new ProblemTaskQuery()
                .View(DefaultView.None)
                .SelectAll()
                .SelectInstructionsAttachments(new AttachmentQuery()
                    .SelectAll())
                .SelectAll(), TestContext.Current.CancellationToken);

            Assert.NotNull(problemTasks);

            if (problemTasks.Count > 0)
            {
                problemTasks = await _client.GetAsync(new ProblemTaskQuery().WithId(problemTasks.GetRandomItem().Id), TestContext.Current.CancellationToken);
                Assert.NotNull(problemTasks);
            }
        }
    }
}
