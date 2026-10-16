using System.Threading.Tasks;
using Works4me.Xurrent.GraphQL.Tests.Extensions;
using Works4me.Xurrent.GraphQL.Tests.Shared;
using Xunit;

namespace Works4me.Xurrent.GraphQL.Tests.Functional
{
    public class TeamInvolvementTest
    {
        private readonly XurrentClient _client = Client.Get();

        [Fact]
        public async Task Get()
        {
            ReadOnlyDataCollection<TeamInvolvement> teams = await _client.GetAsync(new TeamInvolvementQuery()
                .View(TeamInvolvementView.All)
                .SelectAll(), TestContext.Current.CancellationToken);

            Assert.NotNull(teams);

            if (teams.Count > 0)
            {
                teams = await _client.GetAsync(new TeamInvolvementQuery().WithId(teams.GetRandomItem().Id), TestContext.Current.CancellationToken);
                Assert.NotNull(teams);
            }
        }
    }
}
