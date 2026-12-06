using System;
using System.Numerics;
using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/discoverednetworkinterfacelinkinput/">DiscoveredNetworkInterfaceLinkInput</see> in Xurrent.
    /// </summary>
    public sealed class DiscoveredNetworkInterfaceLinkInput : PropertyChangeSet
    {
        private BigInteger _localIfIndex;
        private string? _remoteCiSourceId;
        private BigInteger? _remoteIfIndex;
        private string? _remoteChassisId;
        private CiNetworkInterfaceLinkRemoteChassisIdSubtype? _remoteChassisIdSubtype;
        private string? _remotePortId;
        private string? _remotePortIdSubtype;
        private string? _remotePortDescription;
        private string? _remoteSystemName;
        private string? _remoteSystemDescription;
        private string? _remoteMgmtAddress;
        private string? _remoteCapabilities;
        private string _discoveryProtocol;
        private long? _portVlanId;
        private BigInteger? _linkSpeedBps;
        private DateTime? _discoveredAt;
        private DateTime? _lastSeenAt;

        /// <summary>
        /// ifIndex of the local interface on the parent CI being discovered.
        /// </summary>
        [XurrentField("localIfIndex")]
        public BigInteger LocalIfIndex
        {
            get => _localIfIndex;
            set => _localIfIndex = Set("localIfIndex", value);
        }

        /// <summary>
        /// sourceID of the peer Ci as known to the discovery source. May refer to a Ci in another account. Omit when the neighbor is not (yet) discovered as a Ci; the raw remote_* fields are stored for later resolution.
        /// </summary>
        [XurrentField("remoteCiSourceId")]
        public string? RemoteCiSourceId
        {
            get => _remoteCiSourceId;
            set => _remoteCiSourceId = Set("remoteCiSourceId", value);
        }

        /// <summary>
        /// ifIndex of the peer interface on the remote Ci.
        /// </summary>
        [XurrentField("remoteIfIndex")]
        public BigInteger? RemoteIfIndex
        {
            get => _remoteIfIndex;
            set => _remoteIfIndex = Set("remoteIfIndex", value);
        }

        /// <summary>
        /// Neighbor chassis identifier as reported by the discovery protocol.
        /// </summary>
        [XurrentField("remoteChassisId")]
        public string? RemoteChassisId
        {
            get => _remoteChassisId;
            set => _remoteChassisId = Set("remoteChassisId", value);
        }

        /// <summary>
        /// Type of the neighbor chassis identifier.
        /// </summary>
        [XurrentField("remoteChassisIdSubtype")]
        public CiNetworkInterfaceLinkRemoteChassisIdSubtype? RemoteChassisIdSubtype
        {
            get => _remoteChassisIdSubtype;
            set => _remoteChassisIdSubtype = Set("remoteChassisIdSubtype", value);
        }

        /// <summary>
        /// Neighbor port identifier.
        /// </summary>
        [XurrentField("remotePortId")]
        public string? RemotePortId
        {
            get => _remotePortId;
            set => _remotePortId = Set("remotePortId", value);
        }

        /// <summary>
        /// Type of the neighbor port identifier.
        /// </summary>
        [XurrentField("remotePortIdSubtype")]
        public string? RemotePortIdSubtype
        {
            get => _remotePortIdSubtype;
            set => _remotePortIdSubtype = Set("remotePortIdSubtype", value);
        }

        /// <summary>
        /// Neighbor port description.
        /// </summary>
        [XurrentField("remotePortDescription")]
        public string? RemotePortDescription
        {
            get => _remotePortDescription;
            set => _remotePortDescription = Set("remotePortDescription", value);
        }

        /// <summary>
        /// Neighbor system name.
        /// </summary>
        [XurrentField("remoteSystemName")]
        public string? RemoteSystemName
        {
            get => _remoteSystemName;
            set => _remoteSystemName = Set("remoteSystemName", value);
        }

        /// <summary>
        /// Neighbor OS/platform string.
        /// </summary>
        [XurrentField("remoteSystemDescription")]
        public string? RemoteSystemDescription
        {
            get => _remoteSystemDescription;
            set => _remoteSystemDescription = Set("remoteSystemDescription", value);
        }

        /// <summary>
        /// Neighbor management IP; the key to resolving the remote side to a Ci.
        /// </summary>
        [XurrentField("remoteMgmtAddress")]
        public string? RemoteMgmtAddress
        {
            get => _remoteMgmtAddress;
            set => _remoteMgmtAddress = Set("remoteMgmtAddress", value);
        }

        /// <summary>
        /// Neighbor capabilities, newline separated: bridge / router / telephone / wlan-ap / ...
        /// </summary>
        [XurrentField("remoteCapabilities")]
        public string? RemoteCapabilities
        {
            get => _remoteCapabilities;
            set => _remoteCapabilities = Set("remoteCapabilities", value);
        }

        /// <summary>
        /// Discovery protocol that found the link: 'lldp', 'cdp', 'edp', 'fdp' or 'lldp-med'.
        /// </summary>
        [XurrentField("discoveryProtocol")]
        public string DiscoveryProtocol
        {
            get => _discoveryProtocol;
            set => _discoveryProtocol = Set("discoveryProtocol", value);
        }

        /// <summary>
        /// VLAN of the adjacency.
        /// </summary>
        [XurrentField("portVlanId")]
        public long? PortVlanId
        {
            get => _portVlanId;
            set => _portVlanId = Set("portVlanId", value);
        }

        /// <summary>
        /// Negotiated link speed in bits per second.
        /// </summary>
        [XurrentField("linkSpeedBps")]
        public BigInteger? LinkSpeedBps
        {
            get => _linkSpeedBps;
            set => _linkSpeedBps = Set("linkSpeedBps", value);
        }

        /// <summary>
        /// The date and time the link was first discovered.
        /// </summary>
        [XurrentField("discoveredAt")]
        public DateTime? DiscoveredAt
        {
            get => _discoveredAt;
            set => _discoveredAt = Set("discoveredAt", value);
        }

        /// <summary>
        /// The date and time the link was last reported.
        /// </summary>
        [XurrentField("lastSeenAt")]
        public DateTime? LastSeenAt
        {
            get => _lastSeenAt;
            set => _lastSeenAt = Set("lastSeenAt", value);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiscoveredNetworkInterfaceLinkInput"/> class without providing the required values.
        /// </summary>
        public DiscoveredNetworkInterfaceLinkInput()
        {
            _localIfIndex = default;
            _discoveryProtocol = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiscoveredNetworkInterfaceLinkInput"/> class.
        /// </summary>
        public DiscoveredNetworkInterfaceLinkInput(BigInteger localIfIndex, string discoveryProtocol)
        {
            _localIfIndex = Set("localIfIndex", localIfIndex);
            _discoveryProtocol = Set("discoveryProtocol", discoveryProtocol);
        }
    }
}
