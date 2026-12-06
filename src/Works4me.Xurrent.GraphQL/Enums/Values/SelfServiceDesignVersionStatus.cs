using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The self service design version status values.
    /// </summary>
    public enum SelfServiceDesignVersionStatus
    {
        /// <summary>
        /// Active.
        /// </summary>
        [XurrentEnum("active")]
        Active,

        /// <summary>
        /// Archived.
        /// </summary>
        [XurrentEnum("archived")]
        Archived,

        /// <summary>
        /// Being prepared.
        /// </summary>
        [XurrentEnum("being_prepared")]
        BeingPrepared
    }
}
