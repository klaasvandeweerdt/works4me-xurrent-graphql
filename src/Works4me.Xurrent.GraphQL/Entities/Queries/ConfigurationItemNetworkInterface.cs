using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using Works4me.Xurrent.GraphQL.Attributes;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/configurationitemnetworkinterface/">ConfigurationItemNetworkInterface</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    [XurrentEntity("ConfigurationItemNetworkInterface")]
    public sealed class ConfigurationItemNetworkInterface : IDataItem, IHasLifeCycleState, INode
    {
        /// <summary>
        /// Administrative status of the interface (1=up, 2=down, 3=testing).
        /// </summary>
        [XurrentField("adminStatus")]
        public CiNetworkInterfaceAdminStatus? AdminStatus { get; internal set; }

        /// <summary>
        /// The configuration item that hosts this interface.
        /// </summary>
        [XurrentField("ci")]
        public ConfigurationItem? Ci { get; internal set; }

        /// <summary>
        /// The full description of the interface (ifDescr / ifAlias).
        /// </summary>
        [XurrentField("description")]
        public string? Description { get; internal set; }

        /// <summary>
        /// The date and time the interface was first discovered.
        /// </summary>
        [XurrentField("discoveredAt")]
        public DateTime? DiscoveredAt { get; internal set; }

        /// <summary>
        /// The driver name.
        /// </summary>
        [XurrentField("driver")]
        public string? Driver { get; internal set; }

        /// <summary>
        /// The driver version.
        /// </summary>
        [XurrentField("driverVersion")]
        public string? DriverVersion { get; internal set; }

        /// <summary>
        /// Duplex mode of the link (full, half or unknown).
        /// </summary>
        [XurrentField("duplex")]
        public CiNetworkInterfaceDuplex? Duplex { get; internal set; }

        /// <summary>
        /// The NIC firmware version.
        /// </summary>
        [XurrentField("firmwareVersion")]
        public string? FirmwareVersion { get; internal set; }

        /// <summary>
        /// Unique identifier of the object.
        /// </summary>
        [XurrentField("id", IsDefaultQueryProperty = true)]
        public string Id { get; internal set; } = string.Empty;

        /// <summary>
        /// The SNMP IF-MIB ifIndex of the interface, stable across rescans of the same CI.
        /// </summary>
        [XurrentField("ifIndex")]
        public BigInteger? IfIndex { get; internal set; }

        /// <summary>
        /// The raw IANA ifType number identifying the kind of interface as reported by the source.
        /// </summary>
        [XurrentField("ifType")]
        public BigInteger? IfType { get; internal set; }

        [XurrentField("inboundLinks")]
        internal PagedResponse<ConfigurationItemNetworkInterfaceLink>? InboundLinksCollection { get; set; }
        /// <summary>
        /// Links where this interface is the remote endpoint.
        /// </summary>
        public ReadOnlyDataCollection<ConfigurationItemNetworkInterfaceLink>? InboundLinks { get => InboundLinksCollection?.Data is null ? null : new ReadOnlyDataCollection<ConfigurationItemNetworkInterfaceLink>(InboundLinksCollection.Data); }

        /// <summary>
        /// The category classifying the kind of interface (Ethernet, loopback, etc.).
        /// </summary>
        [XurrentField("interfaceCategory")]
        public ConfigurationItemNetworkInterfaceCategory? InterfaceCategory { get; internal set; }

        /// <summary>
        /// Normalized interface class across discovery sources (physical, virtual, loopback, bridge, bond, vlan or tunnel).
        /// </summary>
        [XurrentField("kind")]
        public CiNetworkInterfaceKind? Kind { get; internal set; }

        /// <summary>
        /// The date and time the interface was last reported by a discovery scan.
        /// </summary>
        [XurrentField("lastSeenAt")]
        public DateTime? LastSeenAt { get; internal set; }

        /// <summary>
        /// Current state of the record.
        /// </summary>
        [XurrentField("lifeCycleState")]
        public LifeCycleState? LifeCycleState { get; internal set; }

        /// <summary>
        /// The burned-in hardware MAC address (differs from the primary MAC on bonds/aliases).
        /// </summary>
        [XurrentField("macPermanent")]
        public string? MacPermanent { get; internal set; }

        /// <summary>
        /// The NIC product/model name.
        /// </summary>
        [XurrentField("model")]
        public string? Model { get; internal set; }

        /// <summary>
        /// Maximum transmission unit in bytes.
        /// </summary>
        [XurrentField("mtu")]
        public long? Mtu { get; internal set; }

        /// <summary>
        /// The short name of the interface (ifName).
        /// </summary>
        [XurrentField("name", IsDefaultQueryProperty = true)]
        public string? Name { get; internal set; }

        /// <summary>
        /// Operational status of the interface (1=up, 2=down, 3=testing, 4=unknown, 5=dormant, 6=notPresent, 7=lowerLayerDown).
        /// </summary>
        [XurrentField("operationalStatus")]
        public CiNetworkInterfaceOperationalStatus? OperationalStatus { get; internal set; }

        [XurrentField("outboundLinks")]
        internal PagedResponse<ConfigurationItemNetworkInterfaceLink>? OutboundLinksCollection { get; set; }
        /// <summary>
        /// Links where this interface is the local endpoint.
        /// </summary>
        public ReadOnlyDataCollection<ConfigurationItemNetworkInterfaceLink>? OutboundLinks { get => OutboundLinksCollection?.Data is null ? null : new ReadOnlyDataCollection<ConfigurationItemNetworkInterfaceLink>(OutboundLinksCollection.Data); }

        /// <summary>
        /// Network prefix (CIDR) for the primary IP address; combined with the IP to derive the subnet.
        /// </summary>
        [XurrentField("prefixLength")]
        public long? PrefixLength { get; internal set; }

        /// <summary>
        /// The primary IP address of the interface.
        /// </summary>
        [XurrentField("primaryIp")]
        public string? PrimaryIp { get; internal set; }

        /// <summary>
        /// The current MAC address of the interface.
        /// </summary>
        [XurrentField("primaryMac")]
        public string? PrimaryMac { get; internal set; }

        /// <summary>
        /// Identifier of the discovery source that reported this interface.
        /// </summary>
        [XurrentField("source")]
        public string? Source { get; internal set; }

        /// <summary>
        /// External identifier for this interface as known to the discovery source.
        /// </summary>
        [XurrentField("sourceID")]
        public string? SourceID { get; internal set; }

        /// <summary>
        /// Reported link speed in bits per second.
        /// </summary>
        [XurrentField("speedBps")]
        public BigInteger? SpeedBps { get; internal set; }

        /// <summary>
        /// The NIC manufacturer.
        /// </summary>
        [XurrentField("vendor")]
        public string? Vendor { get; internal set; }

        /// <summary>
        /// VLAN IDs the interface is a member of.
        /// </summary>
        [XurrentField("vlanMembership")]
        public IReadOnlyList<long>? VlanMembership { get; internal set; }

        /// <summary>
        /// <br>Returns a key used internally for merging paged or partial data responses within a <see cref="DataCollection{T}"/>.</br>
        /// <br>This key is not guaranteed to be unique outside the context of merging and should not be relied upon as a business identifier.</br>
        /// </summary>
        string IDataItem.GetMergeKey()
        {
            return Id;
        }

        /// <summary>
        /// <br>Merges connection data from the specified <paramref name="data"/> item into the current item.</br>
        /// <br>This method is intended for consolidating partial or paged results received from multiple responses.</br>
        /// </summary>
        /// <param name="data">The <see cref="IDataItem"/> instance whose connection data should be merged into the current item.</param>
        void IDataItem.MergeConnectionData(IDataItem data)
        {
            if (data is ConfigurationItemNetworkInterface configurationItemNetworkInterface)
            {
                InboundLinksCollection?.Data?.AddRange(configurationItemNetworkInterface.InboundLinks);
                OutboundLinksCollection?.Data?.AddRange(configurationItemNetworkInterface.OutboundLinks);
            }
        }

        /// <summary>
        /// <br>Returns an enumerable collection of <see cref="ExecutionPageInfo"/> objects describing the pagination state for this item and its children at the specified depth.</br>
        /// <br>This is used to track paging information when working with nested or related data collections.</br>
        /// </summary>
        /// <param name="depth">The maximum recursion depth for retrieving page information.</param>
        IEnumerable<ExecutionPageInfo> IDataItem.GetPageInfo(int depth)
        {
            if (InboundLinksCollection is not null)
                foreach (ExecutionPageInfo pageInfo in InboundLinksCollection.GetPageInfo("inboundLinks", depth))
                    yield return pageInfo;

            if (OutboundLinksCollection is not null)
                foreach (ExecutionPageInfo pageInfo in OutboundLinksCollection.GetPageInfo("outboundLinks", depth))
                    yield return pageInfo;
        }
    }
}
