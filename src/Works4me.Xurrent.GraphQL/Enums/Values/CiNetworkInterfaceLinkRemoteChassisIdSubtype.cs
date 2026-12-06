using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The ci network interface link remote chassis id subtype values.
    /// </summary>
    public enum CiNetworkInterfaceLinkRemoteChassisIdSubtype
    {
        /// <summary>
        /// Chassis component.
        /// </summary>
        [XurrentEnum("chassis_component")]
        ChassisComponent,

        /// <summary>
        /// Interface alias.
        /// </summary>
        [XurrentEnum("interface_alias")]
        InterfaceAlias,

        /// <summary>
        /// Interface name.
        /// </summary>
        [XurrentEnum("interface_name")]
        InterfaceName,

        /// <summary>
        /// Local.
        /// </summary>
        [XurrentEnum("local")]
        Local,

        /// <summary>
        /// Mac address.
        /// </summary>
        [XurrentEnum("mac_address")]
        MacAddress,

        /// <summary>
        /// Network address.
        /// </summary>
        [XurrentEnum("network_address")]
        NetworkAddress,

        /// <summary>
        /// Port component.
        /// </summary>
        [XurrentEnum("port_component")]
        PortComponent
    }
}
