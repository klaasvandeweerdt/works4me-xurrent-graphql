using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The ci drive media type values.
    /// </summary>
    public enum CiDriveMediaType
    {
        /// <summary>
        /// Hdd.
        /// </summary>
        [XurrentEnum("hdd")]
        Hdd,

        /// <summary>
        /// Nv me.
        /// </summary>
        [XurrentEnum("nvme")]
        Nvme,

        /// <summary>
        /// Ssd.
        /// </summary>
        [XurrentEnum("ssd")]
        Ssd,

        /// <summary>
        /// Unknown.
        /// </summary>
        [XurrentEnum("unknown")]
        Unknown
    }
}
