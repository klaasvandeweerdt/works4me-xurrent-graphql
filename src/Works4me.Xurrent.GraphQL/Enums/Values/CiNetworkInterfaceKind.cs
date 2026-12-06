using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The ci network interface kind values.
    /// </summary>
    public enum CiNetworkInterfaceKind
    {
        /// <summary>
        /// Bond.
        /// </summary>
        [XurrentEnum("bond")]
        Bond,

        /// <summary>
        /// Bridge.
        /// </summary>
        [XurrentEnum("bridge")]
        Bridge,

        /// <summary>
        /// Loopback.
        /// </summary>
        [XurrentEnum("loopback")]
        Loopback,

        /// <summary>
        /// Physical.
        /// </summary>
        [XurrentEnum("physical")]
        Physical,

        /// <summary>
        /// Tunnel.
        /// </summary>
        [XurrentEnum("tunnel")]
        Tunnel,

        /// <summary>
        /// Virtual.
        /// </summary>
        [XurrentEnum("virtual")]
        Virtual,

        /// <summary>
        /// Vlan.
        /// </summary>
        [XurrentEnum("vlan")]
        Vlan
    }
}
