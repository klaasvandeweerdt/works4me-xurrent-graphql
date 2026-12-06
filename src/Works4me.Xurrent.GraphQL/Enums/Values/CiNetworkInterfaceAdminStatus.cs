using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The ci network interface admin status values.
    /// </summary>
    public enum CiNetworkInterfaceAdminStatus
    {
        /// <summary>
        /// Down.
        /// </summary>
        [XurrentEnum("down")]
        Down,

        /// <summary>
        /// Testing.
        /// </summary>
        [XurrentEnum("testing")]
        Testing,

        /// <summary>
        /// Up.
        /// </summary>
        [XurrentEnum("up")]
        Up
    }
}
