using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The team involvement interval state values.
    /// </summary>
    public enum TeamInvolvementIntervalState
    {
        /// <summary>
        /// The team no longer holds the request.
        /// </summary>
        [XurrentEnum("closed")]
        Closed,

        /// <summary>
        /// The team still holds the request.
        /// </summary>
        [XurrentEnum("open")]
        Open
    }
}
