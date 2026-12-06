using System.Threading.Tasks;
using Works4me.Xurrent.GraphQL.Tests.Extensions;
using Works4me.Xurrent.GraphQL.Tests.Shared;
using Xunit;

namespace Works4me.Xurrent.GraphQL.Tests.Functional
{
    public class ConfigurationItemNetworkInterfaceCategoryTest
    {
        private readonly XurrentClient _client = Client.Get();

        [Fact]
        public async Task Get()
        {
            ReadOnlyDataCollection<ConfigurationItemNetworkInterfaceCategory> categories = await _client.GetAsync(new ConfigurationItemNetworkInterfaceCategoryQuery()
                .View(DefaultView.None)
                .SelectAll(), TestContext.Current.CancellationToken);

            Assert.NotNull(categories);

            if (categories.Count > 0)
            {
                categories = await _client.GetAsync(new ConfigurationItemNetworkInterfaceCategoryQuery().WithId(categories.GetRandomItem().Id), TestContext.Current.CancellationToken);
                Assert.NotNull(categories);
            }
        }
    }
}
