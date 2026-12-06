using System.Threading.Tasks;
using Works4me.Xurrent.GraphQL.Tests.Shared;
using Xunit;

namespace Works4me.Xurrent.GraphQL.Tests.Functional
{
    public class SelfServiceDesignTest
    {
        private readonly XurrentClient _client = Client.Get();

        [Fact]
        public async Task Get()
        {
            SelfServiceDesign? selfServiceDesign = await _client.GetAsync(new SelfServiceDesignQuery()
                .View(DefaultView.None)
                .SelectActiveVersion(new SelfServiceDesignVersionQuery()
                    .SelectAll())
                .SelectPreparedVersion(new SelfServiceDesignVersionQuery()
                    .SelectAll())
                .SelectTranslations(new TranslationQuery()
                    .SelectAll())
                .SelectAll(), TestContext.Current.CancellationToken);

            Assert.NotNull(selfServiceDesign);
            Assert.NotNull(selfServiceDesign.Id);
        }
    }
}
