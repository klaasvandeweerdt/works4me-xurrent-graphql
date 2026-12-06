using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The ci drive health status values.
    /// </summary>
    public enum CiDriveHealthStatus
    {
        /// <summary>
        /// Failed.
        /// </summary>
        [XurrentEnum("failed")]
        Failed,

        /// <summary>
        /// Healthy.
        /// </summary>
        [XurrentEnum("healthy")]
        Healthy,

        /// <summary>
        /// Unknown.
        /// </summary>
        [XurrentEnum("unknown")]
        Unknown,

        /// <summary>
        /// Warning.
        /// </summary>
        [XurrentEnum("warning")]
        Warning
    }
}
