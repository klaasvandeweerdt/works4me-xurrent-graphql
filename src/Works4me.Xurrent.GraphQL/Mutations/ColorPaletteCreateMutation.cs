namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Creates a new color palette.
    /// </summary>
    internal sealed class ColorPaletteCreateMutation : Mutation<ColorPaletteCreateInput>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ColorPaletteCreateMutation"/> class.
        /// </summary>
        /// <param name="data">The input data for the color palette mutation.</param>
        /// <param name="query">The query specifying which fields to return in the response.</param>
        internal ColorPaletteCreateMutation(ColorPaletteCreateInput data, ColorPaletteQuery? query)
            : base("colorPaletteCreate", "ColorPaletteCreateInput!", data, query is null ? new ColorPaletteCreatePayloadQuery() : new ColorPaletteCreatePayloadQuery().Select(UpdateQuery(query, "colorPalette")))
        {
        }
    }
}
