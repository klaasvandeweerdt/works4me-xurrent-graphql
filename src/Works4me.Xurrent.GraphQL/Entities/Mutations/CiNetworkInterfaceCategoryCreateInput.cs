using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/cinetworkinterfacecategorycreateinput/">CiNetworkInterfaceCategoryCreateInput</see> in Xurrent.
    /// </summary>
    public sealed class CiNetworkInterfaceCategoryCreateInput : PropertyChangeSet
    {
        private string? _clientMutationId;
        private string? _source;
        private string? _sourceID;
        private bool? _disabled;
        private string _name;
        private string _reference;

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
        /// Whether the category may not be used to classify new network interfaces.
        /// </summary>
        [XurrentField("disabled")]
        public bool? Disabled
        {
            get => _disabled;
            set => _disabled = Set("disabled", value);
        }

        /// <summary>
        /// Human-readable display name of the category.
        /// </summary>
        [XurrentField("name")]
        public string Name
        {
            get => _name;
            set => _name = Set("name", value);
        }

        /// <summary>
        /// Stable identifier for the category, typically the IANA ifType reference (e.g. <c>ethernet_csmacd</c>). Immutable after creation.
        /// </summary>
        [XurrentField("reference")]
        public string Reference
        {
            get => _reference;
            set => _reference = Set("reference", value);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CiNetworkInterfaceCategoryCreateInput"/> class without providing the required values.
        /// </summary>
        public CiNetworkInterfaceCategoryCreateInput()
        {
            _name = string.Empty;
            _reference = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CiNetworkInterfaceCategoryCreateInput"/> class.
        /// </summary>
        public CiNetworkInterfaceCategoryCreateInput(string name, string reference)
        {
            _name = Set("name", name);
            _reference = Set("reference", reference);
        }
    }
}
