using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="PaletteColor">PaletteColor</see> fields.
    /// </summary>
    public enum PaletteColorField
    {
        /// <summary>
        /// The color field.
        /// </summary>
        [XurrentEnum("color")]
        Color,

        /// <summary>
        /// The dark mode color field.
        /// </summary>
        [XurrentEnum("darkModeColor")]
        DarkModeColor,

        /// <summary>
        /// The id field.
        /// </summary>
        [XurrentEnum("id")]
        Id,

        /// <summary>
        /// The type field.
        /// </summary>
        [XurrentEnum("type")]
        Type
    }
}
