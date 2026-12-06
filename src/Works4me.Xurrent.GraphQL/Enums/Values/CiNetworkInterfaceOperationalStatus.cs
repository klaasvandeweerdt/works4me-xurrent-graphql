using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The ci network interface operational status values.
    /// </summary>
    public enum CiNetworkInterfaceOperationalStatus
    {
        /// <summary>
        /// Dormant.
        /// </summary>
        [XurrentEnum("dormant")]
        Dormant,

        /// <summary>
        /// Down.
        /// </summary>
        [XurrentEnum("down")]
        Down,

        /// <summary>
        /// Lower layer down.
        /// </summary>
        [XurrentEnum("lower_layer_down")]
        LowerLayerDown,

        /// <summary>
        /// Not present.
        /// </summary>
        [XurrentEnum("not_present")]
        NotPresent,

        /// <summary>
        /// Testing.
        /// </summary>
        [XurrentEnum("testing")]
        Testing,

        /// <summary>
        /// Unknown.
        /// </summary>
        [XurrentEnum("unknown")]
        Unknown,

        /// <summary>
        /// Up.
        /// </summary>
        [XurrentEnum("up")]
        Up
    }
}
