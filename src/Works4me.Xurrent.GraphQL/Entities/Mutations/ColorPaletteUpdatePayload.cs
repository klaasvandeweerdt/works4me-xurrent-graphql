using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/colorpaletteupdatepayload/">ColorPaletteUpdatePayload</see> in Xurrent.
    /// </summary>
    public sealed class ColorPaletteUpdatePayload : MutationResultBase
    {
        /// <summary>
        /// Record after mutation.
        /// </summary>
        [XurrentField("colorPalette")]
        public ColorPalette? ColorPalette { get; internal set; }
    }
}
