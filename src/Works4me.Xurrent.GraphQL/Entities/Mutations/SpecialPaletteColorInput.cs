using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/specialpalettecolorinput/">SpecialPaletteColorInput</see> in Xurrent.
    /// </summary>
    public sealed class SpecialPaletteColorInput : PropertyChangeSet
    {
        private PaletteColorType _type;
        private string? _color;
        private string? _darkModeColor;

        /// <summary>
        /// The type of the special color. Any type except <c>basic</c>, which is the type of the basic colors.
        /// </summary>
        [XurrentField("type")]
        public PaletteColorType Type
        {
            get => _type;
            set => _type = Set("type", value);
        }

        /// <summary>
        /// The color in light mode, as a hex color such as <c>#33cc33</c>.
        /// </summary>
        [XurrentField("color")]
        public string? Color
        {
            get => _color;
            set => _color = Set("color", value);
        }

        /// <summary>
        /// The color in dark mode, as a hex color. An empty value makes dark mode use the light mode color.
        /// </summary>
        [XurrentField("darkModeColor")]
        public string? DarkModeColor
        {
            get => _darkModeColor;
            set => _darkModeColor = Set("darkModeColor", value);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialPaletteColorInput"/> class without providing the required values.
        /// </summary>
        public SpecialPaletteColorInput()
        {
            _type = default;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialPaletteColorInput"/> class.
        /// </summary>
        public SpecialPaletteColorInput(PaletteColorType type)
        {
            _type = Set("type", type);
        }
    }
}
