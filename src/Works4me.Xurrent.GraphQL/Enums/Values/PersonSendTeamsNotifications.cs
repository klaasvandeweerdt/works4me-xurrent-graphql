using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The person send teams notifications values.
    /// </summary>
    public enum PersonSendTeamsNotifications
    {
        /// <summary>
        /// Always.
        /// </summary>
        [XurrentEnum("always")]
        Always,

        /// <summary>
        /// Never.
        /// </summary>
        [XurrentEnum("never")]
        Never
    }
}
