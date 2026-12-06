using System.Collections.ObjectModel;
using System.Diagnostics;
using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/colorpaletteupdateinput/">ColorPaletteUpdateInput</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    public sealed class ColorPaletteUpdateInput : PropertyChangeSet
    {
        private string? _clientMutationId;
        private string? _source;
        private string? _sourceID;
        private bool? _disabled;
        private string? _name;
        private Collection<SpecialPaletteColorInput>? _specialColors;
        private Collection<PaletteColorInput>? _newBasicColors;
        private string _id;
        private Collection<string>? _basicColorsToDelete;

        /// <summary>
        /// A unique identifier for the client performing the mutation.
        /// </summary>
        [XurrentField("clientMutationId")]
        public string? ClientMutationId
        {
            get => _clientMutationId;
            set => _clientMutationId = Set("clientMutationId", value);
        }

        /// <summary>
        /// An identifier for the client application submitting the resource or the name of an external system.
        /// </summary>
        [XurrentField("source")]
        public string? Source
        {
            get => _source;
            set => _source = Set("source", value);
        }

        /// <summary>
        /// The unique identifier of the resource in an external system.
        /// </summary>
        [XurrentField("sourceID")]
        public string? SourceID
        {
            get => _sourceID;
            set => _sourceID = Set("sourceID", value);
        }

        /// <summary>
        /// Whether the color palette may no longer be selected.
        /// </summary>
        [XurrentField("disabled")]
        public bool? Disabled
        {
            get => _disabled;
            set => _disabled = Set("disabled", value);
        }

        /// <summary>
        /// The name of the color palette.
        /// </summary>
        [XurrentField("name")]
        public string? Name
        {
            get => _name;
            set => _name = Set("name", value);
        }

        /// <summary>
        /// Special colors of the color palette, identified by their type. A color palette that is created without some special colors gets the default colors for those types.
        /// </summary>
        [XurrentField("specialColors")]
        public Collection<SpecialPaletteColorInput>? SpecialColors
        {
            get => _specialColors;
            set => _specialColors = Set("specialColors", value);
        }

        /// <summary>
        /// Basic colors of the color palette, which the charts use in this order. A color palette has at most 25 basic colors. When a color palette is created without basic colors, it gets the default basic colors.
        /// </summary>
        [XurrentField("newBasicColors")]
        public Collection<PaletteColorInput>? NewBasicColors
        {
            get => _newBasicColors;
            set => _newBasicColors = Set("newBasicColors", value);
        }

        /// <summary>
        /// The node ID of the record to update.
        /// </summary>
        [XurrentField("id")]
        public string Id
        {
            get => _id;
            set => _id = Set("id", value);
        }

        /// <summary>
        /// Identifiers of basic colors to remove from the color palette.
        /// </summary>
        [XurrentField("basicColorsToDelete")]
        public Collection<string>? BasicColorsToDelete
        {
            get => _basicColorsToDelete;
            set => _basicColorsToDelete = Set("basicColorsToDelete", value);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ColorPaletteUpdateInput"/> class without providing the required values.
        /// </summary>
        public ColorPaletteUpdateInput()
        {
            _id = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ColorPaletteUpdateInput"/> class.
        /// </summary>
        public ColorPaletteUpdateInput(string id)
        {
            _id = Set("id", id);
        }
    }
}
