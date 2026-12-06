using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The ci network interface duplex values.
    /// </summary>
    public enum CiNetworkInterfaceDuplex
    {
        /// <summary>
        /// Full.
        /// </summary>
        [XurrentEnum("full")]
        Full,

        /// <summary>
        /// Half.
        /// </summary>
        [XurrentEnum("half")]
        Half,

        /// <summary>
        /// Unknown.
        /// </summary>
        [XurrentEnum("unknown")]
        Unknown
    }
}
