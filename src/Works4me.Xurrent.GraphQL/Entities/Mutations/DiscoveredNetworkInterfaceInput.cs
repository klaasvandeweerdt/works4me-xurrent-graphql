using System;
using System.Collections.ObjectModel;
using System.Numerics;
using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/discoverednetworkinterfaceinput/">DiscoveredNetworkInterfaceInput</see> in Xurrent.
    /// </summary>
    public sealed class DiscoveredNetworkInterfaceInput : PropertyChangeSet
    {
        private BigInteger _ifIndex;
        private string? _name;
        private string? _description;
        private string? _interfaceCategory;
        private string? _primaryIp;
        private long? _prefixLength;
        private string? _primaryMac;
        private string? _macPermanent;
        private string? _vendor;
        private string? _model;
        private string? _driver;
        private string? _driverVersion;
        private string? _firmwareVersion;
        private BigInteger? _speedBps;
        private long? _mtu;
        private CiNetworkInterfaceDuplex? _duplex;
        private BigInteger? _ifType;
        private CiNetworkInterfaceKind? _kind;
        private CiNetworkInterfaceAdminStatus? _adminStatus;
        private CiNetworkInterfaceOperationalStatus? _operationalStatus;
        private Collection<long>? _vlanMembership;
        private DateTime? _discoveredAt;
        private DateTime? _lastSeenAt;
        private string? _source;
        private string? _sourceID;

        /// <summary>
        /// SNMP IF-MIB ifIndex of the interface, stable across rescans of the same CI.
        /// </summary>
        [XurrentField("ifIndex")]
        public BigInteger IfIndex
        {
            get => _ifIndex;
            set => _ifIndex = Set("ifIndex", value);
        }

        /// <summary>
        /// Short name of the interface (ifName).
        /// </summary>
        [XurrentField("name")]
        public string? Name
        {
            get => _name;
            set => _name = Set("name", value);
        }

        /// <summary>
        /// Full description of the interface (ifDescr / ifAlias).
        /// </summary>
        [XurrentField("description")]
        public string? Description
        {
            get => _description;
            set => _description = Set("description", value);
        }

        /// <summary>
        /// Reference of the interface category (e.g. 'ethernet_csmacd', 'software_loopback'). Resolved against the account's CiNetworkInterfaceCategory catalog; unknown references are rejected.
        /// </summary>
        [XurrentField("interfaceCategory")]
        public string? InterfaceCategory
        {
            get => _interfaceCategory;
            set => _interfaceCategory = Set("interfaceCategory", value);
        }

        /// <summary>
        /// Primary IP address of the interface.
        /// </summary>
        [XurrentField("primaryIp")]
        public string? PrimaryIp
        {
            get => _primaryIp;
            set => _primaryIp = Set("primaryIp", value);
        }

        /// <summary>
        /// Network prefix (CIDR) for the primary IP address.
        /// </summary>
        [XurrentField("prefixLength")]
        public long? PrefixLength
        {
            get => _prefixLength;
            set => _prefixLength = Set("prefixLength", value);
        }

        /// <summary>
        /// Current MAC address of the interface.
        /// </summary>
        [XurrentField("primaryMac")]
        public string? PrimaryMac
        {
            get => _primaryMac;
            set => _primaryMac = Set("primaryMac", value);
        }

        /// <summary>
        /// Burned-in hardware MAC address.
        /// </summary>
        [XurrentField("macPermanent")]
        public string? MacPermanent
        {
            get => _macPermanent;
            set => _macPermanent = Set("macPermanent", value);
        }

        /// <summary>
        /// NIC manufacturer.
        /// </summary>
        [XurrentField("vendor")]
        public string? Vendor
        {
            get => _vendor;
            set => _vendor = Set("vendor", value);
        }

        /// <summary>
        /// NIC product/model name.
        /// </summary>
        [XurrentField("model")]
        public string? Model
        {
            get => _model;
            set => _model = Set("model", value);
        }

        /// <summary>
        /// Driver name.
        /// </summary>
        [XurrentField("driver")]
        public string? Driver
        {
            get => _driver;
            set => _driver = Set("driver", value);
        }

        /// <summary>
        /// Driver version.
        /// </summary>
        [XurrentField("driverVersion")]
        public string? DriverVersion
        {
            get => _driverVersion;
            set => _driverVersion = Set("driverVersion", value);
        }

        /// <summary>
        /// NIC firmware version.
        /// </summary>
        [XurrentField("firmwareVersion")]
        public string? FirmwareVersion
        {
            get => _firmwareVersion;
            set => _firmwareVersion = Set("firmwareVersion", value);
        }

        /// <summary>
        /// Reported link speed in bits per second.
        /// </summary>
        [XurrentField("speedBps")]
        public BigInteger? SpeedBps
        {
            get => _speedBps;
            set => _speedBps = Set("speedBps", value);
        }

        /// <summary>
        /// Maximum transmission unit in bytes.
        /// </summary>
        [XurrentField("mtu")]
        public long? Mtu
        {
            get => _mtu;
            set => _mtu = Set("mtu", value);
        }

        /// <summary>
        /// Duplex mode of the link.
        /// </summary>
        [XurrentField("duplex")]
        public CiNetworkInterfaceDuplex? Duplex
        {
            get => _duplex;
            set => _duplex = Set("duplex", value);
        }

        /// <summary>
        /// Raw IANA ifType number as reported by the source (IF-MIB ifType).
        /// </summary>
        [XurrentField("ifType")]
        public BigInteger? IfType
        {
            get => _ifType;
            set => _ifType = Set("ifType", value);
        }

        /// <summary>
        /// Normalized interface class across discovery sources.
        /// </summary>
        [XurrentField("kind")]
        public CiNetworkInterfaceKind? Kind
        {
            get => _kind;
            set => _kind = Set("kind", value);
        }

        /// <summary>
        /// Administrative status of the interface.
        /// </summary>
        [XurrentField("adminStatus")]
        public CiNetworkInterfaceAdminStatus? AdminStatus
        {
            get => _adminStatus;
            set => _adminStatus = Set("adminStatus", value);
        }

        /// <summary>
        /// Operational status of the interface.
        /// </summary>
        [XurrentField("operationalStatus")]
        public CiNetworkInterfaceOperationalStatus? OperationalStatus
        {
            get => _operationalStatus;
            set => _operationalStatus = Set("operationalStatus", value);
        }

        /// <summary>
        /// VLAN IDs the interface is a member of.
        /// </summary>
        [XurrentField("vlanMembership")]
        public Collection<long>? VlanMembership
        {
            get => _vlanMembership;
            set => _vlanMembership = Set("vlanMembership", value);
        }

        /// <summary>
        /// The date and time the interface was first discovered.
        /// </summary>
        [XurrentField("discoveredAt")]
        public DateTime? DiscoveredAt
        {
            get => _discoveredAt;
            set => _discoveredAt = Set("discoveredAt", value);
        }

        /// <summary>
        /// The date and time the interface was last reported by a discovery scan.
        /// </summary>
        [XurrentField("lastSeenAt")]
        public DateTime? LastSeenAt
        {
            get => _lastSeenAt;
            set => _lastSeenAt = Set("lastSeenAt", value);
        }

        /// <summary>
        /// Identifier of the discovery source reporting this interface.
        /// </summary>
        [XurrentField("source")]
        public string? Source
        {
            get => _source;
            set => _source = Set("source", value);
        }

        /// <summary>
        /// External identifier for this interface as known to the discovery source.
        /// </summary>
        [XurrentField("sourceID")]
        public string? SourceID
        {
            get => _sourceID;
            set => _sourceID = Set("sourceID", value);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiscoveredNetworkInterfaceInput"/> class without providing the required values.
        /// </summary>
        public DiscoveredNetworkInterfaceInput()
        {
            _ifIndex = default;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiscoveredNetworkInterfaceInput"/> class.
        /// </summary>
        public DiscoveredNetworkInterfaceInput(BigInteger ifIndex)
        {
            _ifIndex = Set("ifIndex", ifIndex);
        }
    }
}
