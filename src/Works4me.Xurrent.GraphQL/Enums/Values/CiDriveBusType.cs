using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The ci drive bus type values.
    /// </summary>
    public enum CiDriveBusType
    {
        /// <summary>
        /// Fibre channel.
        /// </summary>
        [XurrentEnum("fc")]
        Fc,

        /// <summary>
        /// Ide.
        /// </summary>
        [XurrentEnum("ide")]
        Ide,

        /// <summary>
        /// Nv me.
        /// </summary>
        [XurrentEnum("nvme")]
        Nvme,

        /// <summary>
        /// Sas.
        /// </summary>
        [XurrentEnum("sas")]
        Sas,

        /// <summary>
        /// Sata.
        /// </summary>
        [XurrentEnum("sata")]
        Sata,

        /// <summary>
        /// Scsi.
        /// </summary>
        [XurrentEnum("scsi")]
        Scsi,

        /// <summary>
        /// Usb.
        /// </summary>
        [XurrentEnum("usb")]
        Usb
    }
}
