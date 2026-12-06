namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Updates an existing color palette.
    /// </summary>
    internal sealed class ColorPaletteUpdateMutation : Mutation<ColorPaletteUpdateInput>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ColorPaletteUpdateMutation"/> class.
        /// </summary>
        /// <param name="data">The input data for the color palette mutation.</param>
        /// <param name="query">The query specifying which fields to return in the response.</param>
        internal ColorPaletteUpdateMutation(ColorPaletteUpdateInput data, ColorPaletteQuery? query)
            : base("colorPaletteUpdate", "ColorPaletteUpdateInput!", data, query is null ? new ColorPaletteUpdatePayloadQuery() : new ColorPaletteUpdatePayloadQuery().Select(UpdateQuery(query, "colorPalette")))
        {
        }
    }
}
