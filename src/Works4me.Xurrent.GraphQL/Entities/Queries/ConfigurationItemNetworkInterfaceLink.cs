using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using Works4me.Xurrent.GraphQL.Attributes;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/configurationitemnetworkinterfacelink/">ConfigurationItemNetworkInterfaceLink</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    [XurrentEntity("ConfigurationItemNetworkInterfaceLink")]
    public sealed class ConfigurationItemNetworkInterfaceLink : IDataItem, INode
    {
        /// <summary>
        /// The configuration item hosting the local endpoint of the link.
        /// </summary>
        [XurrentField("ci")]
        public ConfigurationItem? Ci { get; internal set; }

        /// <summary>
        /// The date and time the link was first discovered.
        /// </summary>
        [XurrentField("discoveredAt")]
        public DateTime? DiscoveredAt { get; internal set; }

        /// <summary>
        /// Discovery protocol that reported the link, e.g. <c>lldp</c> or <c>cdp</c>.
        /// </summary>
        [XurrentField("discoveryProtocol")]
        public string? DiscoveryProtocol { get; internal set; }

        /// <summary>
        /// Unique identifier of the object.
        /// </summary>
        [XurrentField("id", IsDefaultQueryProperty = true)]
        public string Id { get; internal set; } = string.Empty;

        /// <summary>
        /// The date and time the link was last reported.
        /// </summary>
        [XurrentField("lastSeenAt")]
        public DateTime? LastSeenAt { get; internal set; }

        /// <summary>
        /// Negotiated link speed in bits per second.
        /// </summary>
        [XurrentField("linkSpeedBps")]
        public BigInteger? LinkSpeedBps { get; internal set; }

        /// <summary>
        /// The local endpoint of the link.
        /// </summary>
        [XurrentField("localInterface")]
        public ConfigurationItemNetworkInterface? LocalInterface { get; internal set; }

        /// <summary>
        /// VLAN of the adjacency.
        /// </summary>
        [XurrentField("portVlanId")]
        public long? PortVlanId { get; internal set; }

        /// <summary>
        /// Neighbor capabilities, newline separated: bridge / router / telephone / wlan-ap / ...
        /// </summary>
        [XurrentField("remoteCapabilities")]
        public string? RemoteCapabilities { get; internal set; }

        /// <summary>
        /// Neighbor chassis identifier as reported by the discovery protocol.
        /// </summary>
        [XurrentField("remoteChassisId")]
        public string? RemoteChassisId { get; internal set; }

        /// <summary>
        /// Type of the neighbor chassis identifier (MAC address, interface name, network address, ...).
        /// </summary>
        [XurrentField("remoteChassisIdSubtype")]
        public CiNetworkInterfaceLinkRemoteChassisIdSubtype? RemoteChassisIdSubtype { get; internal set; }

        /// <summary>
        /// The remote endpoint of the link. May be on a configuration item in another account, or absent while the neighbor has not been resolved to a known interface.
        /// </summary>
        [XurrentField("remoteInterface")]
        public ConfigurationItemNetworkInterface? RemoteInterface { get; internal set; }

        /// <summary>
        /// Neighbor management IP address; the key to resolving the remote side to a configuration item.
        /// </summary>
        [XurrentField("remoteMgmtAddress")]
        public string? RemoteMgmtAddress { get; internal set; }

        /// <summary>
        /// Neighbor port description.
        /// </summary>
        [XurrentField("remotePortDescription")]
        public string? RemotePortDescription { get; internal set; }

        /// <summary>
        /// Neighbor port identifier.
        /// </summary>
        [XurrentField("remotePortId")]
        public string? RemotePortId { get; internal set; }

        /// <summary>
        /// Type of the neighbor port identifier.
        /// </summary>
        [XurrentField("remotePortIdSubtype")]
        public string? RemotePortIdSubtype { get; internal set; }

        /// <summary>
        /// Neighbor OS/platform string.
        /// </summary>
        [XurrentField("remoteSystemDescription")]
        public string? RemoteSystemDescription { get; internal set; }

        /// <summary>
        /// Neighbor system name.
        /// </summary>
        [XurrentField("remoteSystemName")]
        public string? RemoteSystemName { get; internal set; }

        /// <summary>
        /// Identifier of the discovery source that reported the link.
        /// </summary>
        [XurrentField("source")]
        public string? Source { get; internal set; }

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
        }

        /// <summary>
        /// <br>Returns an enumerable collection of <see cref="ExecutionPageInfo"/> objects describing the pagination state for this item and its children at the specified depth.</br>
        /// <br>This is used to track paging information when working with nested or related data collections.</br>
        /// </summary>
        /// <param name="depth">The maximum recursion depth for retrieving page information.</param>
        IEnumerable<ExecutionPageInfo> IDataItem.GetPageInfo(int depth)
        {
            return Enumerable.Empty<ExecutionPageInfo>();
        }
    }
}
