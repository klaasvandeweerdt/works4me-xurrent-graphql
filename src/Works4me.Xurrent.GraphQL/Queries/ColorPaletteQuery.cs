using System;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="ColorPalette"/> query class.
    /// </summary>
    public class ColorPaletteQuery : Query<ColorPalette, ColorPaletteQuery, DefaultView, ColorPaletteField, ColorPaletteFilterField, DefaultOrderField>
    {
        /// <summary>
        /// Initialize a new <see cref="ColorPaletteQuery"/> instance.
        /// </summary>
        public ColorPaletteQuery() : base("colorPalettes", true)
        {
        }

        /// <summary>
        /// The account this record belongs to.
        /// </summary>
        /// <param name="query">The account query.</param>
        /// <returns>The same <see cref="ColorPaletteQuery"/>, updated to include the "Account" sub-query.</returns>
        public ColorPaletteQuery SelectAccount(AccountQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("account", query, false);
        }

        /// <summary>
        /// Basic colors of the color palette, which the charts use in this order.
        /// </summary>
        /// <param name="query">The basic colors query.</param>
        /// <returns>The same <see cref="ColorPaletteQuery"/>, updated to include the "BasicColors" sub-query.</returns>
        public ColorPaletteQuery SelectBasicColors(PaletteColorQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("basicColors", query, true);
        }

        /// <summary>
        /// Special colors of the color palette, such as the colors of target states, impact levels and heatmaps.
        /// </summary>
        /// <param name="query">The special colors query.</param>
        /// <returns>The same <see cref="ColorPaletteQuery"/>, updated to include the "SpecialColors" sub-query.</returns>
        public ColorPaletteQuery SelectSpecialColors(PaletteColorQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("specialColors", query, true);
        }
    }
}
