using System;
using System.Numerics;
using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/discovereddriveinput/">DiscoveredDriveInput</see> in Xurrent.
    /// </summary>
    public sealed class DiscoveredDriveInput : PropertyChangeSet
    {
        private string _serialNumber;
        private string? _model;
        private string? _vendor;
        private string? _firmwareVersion;
        private string? _wwn;
        private BigInteger? _capacityBytes;
        private CiDriveMediaType? _mediaType;
        private CiDriveBusType? _busType;
        private long? _spindleSpeed;
        private string? _deviceName;
        private CiDriveHealthStatus? _healthStatus;
        private DateTime? _discoveredAt;
        private DateTime? _lastSeenAt;
        private string? _source;
        private string? _sourceID;

        /// <summary>
        /// Drive serial number; the strong identity key drives are reconciled by.
        /// </summary>
        [XurrentField("serialNumber")]
        public string SerialNumber
        {
            get => _serialNumber;
            set => _serialNumber = Set("serialNumber", value);
        }

        /// <summary>
        /// Drive model name.
        /// </summary>
        [XurrentField("model")]
        public string? Model
        {
            get => _model;
            set => _model = Set("model", value);
        }

        /// <summary>
        /// Drive manufacturer.
        /// </summary>
        [XurrentField("vendor")]
        public string? Vendor
        {
            get => _vendor;
            set => _vendor = Set("vendor", value);
        }

        /// <summary>
        /// Drive firmware revision.
        /// </summary>
        [XurrentField("firmwareVersion")]
        public string? FirmwareVersion
        {
            get => _firmwareVersion;
            set => _firmwareVersion = Set("firmwareVersion", value);
        }

        /// <summary>
        /// World Wide Name / unique device id (SAS / NVMe / SATA).
        /// </summary>
        [XurrentField("wwn")]
        public string? Wwn
        {
            get => _wwn;
            set => _wwn = Set("wwn", value);
        }

        /// <summary>
        /// Raw capacity in bytes.
        /// </summary>
        [XurrentField("capacityBytes")]
        public BigInteger? CapacityBytes
        {
            get => _capacityBytes;
            set => _capacityBytes = Set("capacityBytes", value);
        }

        /// <summary>
        /// Media type of the drive (HDD, SSD, NVMe or unknown).
        /// </summary>
        [XurrentField("mediaType")]
        public CiDriveMediaType? MediaType
        {
            get => _mediaType;
            set => _mediaType = Set("mediaType", value);
        }

        /// <summary>
        /// Bus the drive is attached through.
        /// </summary>
        [XurrentField("busType")]
        public CiDriveBusType? BusType
        {
            get => _busType;
            set => _busType = Set("busType", value);
        }

        /// <summary>
        /// Rotational speed in RPM (0 / null for SSD/NVMe).
        /// </summary>
        [XurrentField("spindleSpeed")]
        public long? SpindleSpeed
        {
            get => _spindleSpeed;
            set => _spindleSpeed = Set("spindleSpeed", value);
        }

        /// <summary>
        /// OS device path/identifier (e.g. /dev/sda, \\.\PHYSICALDRIVE0).
        /// </summary>
        [XurrentField("deviceName")]
        public string? DeviceName
        {
            get => _deviceName;
            set => _deviceName = Set("deviceName", value);
        }

        /// <summary>
        /// SMART overall-health summary.
        /// </summary>
        [XurrentField("healthStatus")]
        public CiDriveHealthStatus? HealthStatus
        {
            get => _healthStatus;
            set => _healthStatus = Set("healthStatus", value);
        }

        /// <summary>
        /// The date and time the drive was first discovered.
        /// </summary>
        [XurrentField("discoveredAt")]
        public DateTime? DiscoveredAt
        {
            get => _discoveredAt;
            set => _discoveredAt = Set("discoveredAt", value);
        }

        /// <summary>
        /// The date and time the drive was last reported by a discovery scan.
        /// </summary>
        [XurrentField("lastSeenAt")]
        public DateTime? LastSeenAt
        {
            get => _lastSeenAt;
            set => _lastSeenAt = Set("lastSeenAt", value);
        }

        /// <summary>
        /// Identifier of the discovery source reporting this drive.
        /// </summary>
        [XurrentField("source")]
        public string? Source
        {
            get => _source;
            set => _source = Set("source", value);
        }

        /// <summary>
        /// External identifier for this drive as known to the discovery source.
        /// </summary>
        [XurrentField("sourceID")]
        public string? SourceID
        {
            get => _sourceID;
            set => _sourceID = Set("sourceID", value);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiscoveredDriveInput"/> class without providing the required values.
        /// </summary>
        public DiscoveredDriveInput()
        {
            _serialNumber = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiscoveredDriveInput"/> class.
        /// </summary>
        public DiscoveredDriveInput(string serialNumber)
        {
            _serialNumber = Set("serialNumber", serialNumber);
        }
    }
}
