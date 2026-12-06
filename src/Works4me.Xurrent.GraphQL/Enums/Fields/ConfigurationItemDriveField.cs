using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="ConfigurationItemDrive">ConfigurationItemDrive</see> fields.
    /// </summary>
    public enum ConfigurationItemDriveField
    {
        /// <summary>
        /// The bus type field.
        /// </summary>
        [XurrentEnum("busType")]
        BusType,

        /// <summary>
        /// The capacity bytes field.
        /// </summary>
        [XurrentEnum("capacityBytes")]
        CapacityBytes,

        /// <summary>
        /// The ci field.
        /// </summary>
        [XurrentEnum("ci")]
        Ci,

        /// <summary>
        /// The device name field.
        /// </summary>
        [XurrentEnum("deviceName")]
        DeviceName,

        /// <summary>
        /// The discovered at field.
        /// </summary>
        [XurrentEnum("discoveredAt")]
        DiscoveredAt,

        /// <summary>
        /// The firmware version field.
        /// </summary>
        [XurrentEnum("firmwareVersion")]
        FirmwareVersion,

        /// <summary>
        /// The health status field.
        /// </summary>
        [XurrentEnum("healthStatus")]
        HealthStatus,

        /// <summary>
        /// The id field.
        /// </summary>
        [XurrentEnum("id")]
        Id,

        /// <summary>
        /// The last seen at field.
        /// </summary>
        [XurrentEnum("lastSeenAt")]
        LastSeenAt,

        /// <summary>
        /// The life cycle state field.
        /// </summary>
        [XurrentEnum("lifeCycleState")]
        LifeCycleState,

        /// <summary>
        /// The media type field.
        /// </summary>
        [XurrentEnum("mediaType")]
        MediaType,

        /// <summary>
        /// The model field.
        /// </summary>
        [XurrentEnum("model")]
        Model,

        /// <summary>
        /// The serial number field.
        /// </summary>
        [XurrentEnum("serialNumber")]
        SerialNumber,

        /// <summary>
        /// The source field.
        /// </summary>
        [XurrentEnum("source")]
        Source,

        /// <summary>
        /// The source id field.
        /// </summary>
        [XurrentEnum("sourceID")]
        SourceID,

        /// <summary>
        /// The spindle speed field.
        /// </summary>
        [XurrentEnum("spindleSpeed")]
        SpindleSpeed,

        /// <summary>
        /// The vendor field.
        /// </summary>
        [XurrentEnum("vendor")]
        Vendor,

        /// <summary>
        /// The wwn field.
        /// </summary>
        [XurrentEnum("wwn")]
        Wwn
    }
}
