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
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/configurationitemdrive/">ConfigurationItemDrive</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    [XurrentEntity("ConfigurationItemDrive")]
    public sealed class ConfigurationItemDrive : IDataItem, IHasLifeCycleState, INode
    {
        /// <summary>
        /// The bus the drive is attached through (SATA, SAS, NVMe, SCSI, USB, IDE or Fibre Channel).
        /// </summary>
        [XurrentField("busType")]
        public CiDriveBusType? BusType { get; internal set; }

        /// <summary>
        /// Raw capacity in bytes.
        /// </summary>
        [XurrentField("capacityBytes")]
        public BigInteger? CapacityBytes { get; internal set; }

        /// <summary>
        /// The configuration item that hosts this drive.
        /// </summary>
        [XurrentField("ci")]
        public ConfigurationItem? Ci { get; internal set; }

        /// <summary>
        /// OS device path/identifier (e.g. <c>/dev/sda</c>, <c>\\.\PHYSICALDRIVE0</c>).
        /// </summary>
        [XurrentField("deviceName")]
        public string? DeviceName { get; internal set; }

        /// <summary>
        /// The date and time the drive was first discovered.
        /// </summary>
        [XurrentField("discoveredAt")]
        public DateTime? DiscoveredAt { get; internal set; }

        /// <summary>
        /// The drive firmware revision.
        /// </summary>
        [XurrentField("firmwareVersion")]
        public string? FirmwareVersion { get; internal set; }

        /// <summary>
        /// SMART overall-health summary (healthy, warning, failed or unknown).
        /// </summary>
        [XurrentField("healthStatus")]
        public CiDriveHealthStatus? HealthStatus { get; internal set; }

        /// <summary>
        /// Unique identifier of the object.
        /// </summary>
        [XurrentField("id", IsDefaultQueryProperty = true)]
        public string Id { get; internal set; } = string.Empty;

        /// <summary>
        /// The date and time the drive was last reported by a discovery scan.
        /// </summary>
        [XurrentField("lastSeenAt")]
        public DateTime? LastSeenAt { get; internal set; }

        /// <summary>
        /// Current state of the record.
        /// </summary>
        [XurrentField("lifeCycleState")]
        public LifeCycleState? LifeCycleState { get; internal set; }

        /// <summary>
        /// The media type of the drive (HDD, SSD, NVMe or unknown).
        /// </summary>
        [XurrentField("mediaType")]
        public CiDriveMediaType? MediaType { get; internal set; }

        /// <summary>
        /// The drive model name.
        /// </summary>
        [XurrentField("model")]
        public string? Model { get; internal set; }

        /// <summary>
        /// The drive serial number; the strong identity key drives are reconciled by.
        /// </summary>
        [XurrentField("serialNumber")]
        public string? SerialNumber { get; internal set; }

        /// <summary>
        /// Identifier of the discovery source that reported this drive.
        /// </summary>
        [XurrentField("source")]
        public string? Source { get; internal set; }

        /// <summary>
        /// External identifier for this drive as known to the discovery source.
        /// </summary>
        [XurrentField("sourceID")]
        public string? SourceID { get; internal set; }

        /// <summary>
        /// Rotational speed in RPM (0 / null for SSD/NVMe).
        /// </summary>
        [XurrentField("spindleSpeed")]
        public long? SpindleSpeed { get; internal set; }

        /// <summary>
        /// The drive manufacturer.
        /// </summary>
        [XurrentField("vendor")]
        public string? Vendor { get; internal set; }

        /// <summary>
        /// World Wide Name / unique device id (SAS / NVMe / SATA).
        /// </summary>
        [XurrentField("wwn")]
        public string? Wwn { get; internal set; }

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
