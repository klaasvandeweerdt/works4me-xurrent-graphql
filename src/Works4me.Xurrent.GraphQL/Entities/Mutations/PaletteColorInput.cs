using System.Diagnostics;
using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/palettecolorinput/">PaletteColorInput</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    public sealed class PaletteColorInput : PropertyChangeSet
    {
        private string? _id;
        private string? _color;
        private string? _darkModeColor;

        /// <summary>
        /// Identifier of the object to update using these values. For new objects it should be <c>null</c>.
        /// </summary>
        [XurrentField("id")]
        public string? Id
        {
            get => _id;
            set => _id = Set("id", value);
        }

        /// <summary>
        /// The color in light mode, as a hex color such as <c>#7cb5ec</c>.
        /// </summary>
        [XurrentField("color")]
        public string? Color
        {
            get => _color;
            set => _color = Set("color", value);
        }

        /// <summary>
        /// The color in dark mode, as a hex color. When empty, dark mode uses the light mode color.
        /// </summary>
        [XurrentField("darkModeColor")]
        public string? DarkModeColor
        {
            get => _darkModeColor;
            set => _darkModeColor = Set("darkModeColor", value);
        }
    }
}
