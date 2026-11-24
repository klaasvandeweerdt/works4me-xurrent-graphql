using System.Threading.Tasks;
using Works4me.Xurrent.GraphQL.Tests.Extensions;
using Works4me.Xurrent.GraphQL.Tests.Shared;
using Xunit;

namespace Works4me.Xurrent.GraphQL.Tests.Functional
{
    public class TagQueryTest
    {
        private readonly XurrentClient _client = Client.Get();

        [Fact]
        public async Task Get()
        {
            ReadOnlyDataCollection<Tag> tags = await _client.GetAsync(new TagQuery()
                .View(TagView.All)
                .SelectAll(), TestContext.Current.CancellationToken);

            Assert.NotNull(tags);

            if (tags.Count > 0)
            {
                tags = await _client.GetAsync(new TagQuery().WithId(tags.GetRandomItem().Id), TestContext.Current.CancellationToken);
                Assert.NotNull(tags);
            }
        }
    }
}
