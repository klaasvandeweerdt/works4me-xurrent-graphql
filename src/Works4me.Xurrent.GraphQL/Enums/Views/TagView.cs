using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Views on Tags.
    /// </summary>
    public enum TagView
    {
        /// <summary>
        /// Tags.
        /// </summary>
        [XurrentEnum("all")]
        All,

        /// <summary>
        /// All Tags which account equals the value supplied via the <c>x-xurrent-account</c> header.
        /// </summary>
        [XurrentEnum("current_account")]
        CurrentAccount
    }
}
