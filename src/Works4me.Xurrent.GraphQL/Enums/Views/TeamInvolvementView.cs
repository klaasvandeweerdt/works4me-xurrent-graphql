using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Views on TeamInvolvements.
    /// </summary>
    public enum TeamInvolvementView
    {
        /// <summary>
        /// Team Involvements.
        /// </summary>
        [XurrentEnum("all")]
        All,

        /// <summary>
        /// All TeamInvolvements which account equals the value supplied via the <c>x-xurrent-account</c> header.
        /// </summary>
        [XurrentEnum("current_account")]
        CurrentAccount,

        /// <summary>
        /// Handoffs.
        /// </summary>
        [XurrentEnum("handoffs")]
        Handoffs
    }
}
