using System.Threading.Tasks;
using Works4me.Xurrent.GraphQL.Tests.Extensions;
using Works4me.Xurrent.GraphQL.Tests.Shared;
using Xunit;

namespace Works4me.Xurrent.GraphQL.Tests.Functional
{
    public class ColorPaletteTest
    {
        private readonly XurrentClient _client = Client.Get();

        [Fact]
        public async Task Get()
        {
            ReadOnlyDataCollection<ColorPalette> colorPalettes = await _client.GetAsync(new ColorPaletteQuery()
                .View(DefaultView.None)
                .SelectBasicColors(new PaletteColorQuery()
                    .SelectAll())
                .SelectBasicColors(new PaletteColorQuery()
                    .SelectAll())
                .SelectAll(), TestContext.Current.CancellationToken);

            Assert.NotNull(colorPalettes);

            if (colorPalettes.Count > 0)
            {
                colorPalettes = await _client.GetAsync(new ColorPaletteQuery().WithId(colorPalettes.GetRandomItem().Id), TestContext.Current.CancellationToken);
                Assert.NotNull(colorPalettes);
            }
        }
    }
}
