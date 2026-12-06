using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="PaletteColor"/> query class.
    /// </summary>
    public class PaletteColorQuery : Query<PaletteColor, PaletteColorQuery, DefaultView, PaletteColorField, DefaultFilterField, DefaultOrderField>
    {
        /// <summary>
        /// Initialize a new <see cref="PaletteColorQuery"/> instance.
        /// </summary>
        public PaletteColorQuery() : base(string.Empty, true)
        {
        }
    }
}
