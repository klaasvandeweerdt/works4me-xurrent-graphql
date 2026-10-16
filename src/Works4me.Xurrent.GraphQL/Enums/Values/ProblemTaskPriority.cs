using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The problem task priority values.
    /// </summary>
    public enum ProblemTaskPriority
    {
        /// <summary>
        /// High essential to the fix.
        /// </summary>
        [XurrentEnum("high")]
        High,

        /// <summary>
        /// Low optional.
        /// </summary>
        [XurrentEnum("low")]
        Low,

        /// <summary>
        /// Medium expected.
        /// </summary>
        [XurrentEnum("medium")]
        Medium
    }
}
