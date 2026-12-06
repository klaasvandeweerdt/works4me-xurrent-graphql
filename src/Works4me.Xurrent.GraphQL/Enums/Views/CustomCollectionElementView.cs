using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Views on CustomCollectionElements.
    /// </summary>
    public enum CustomCollectionElementView
    {
        /// <summary>
        /// Custom Collection Elements.
        /// </summary>
        [XurrentEnum("all")]
        All,

        /// <summary>
        /// All CustomCollectionElements of the account, and of its directory account when you have the Auditor, Account Administrator or Account Designer role in the account. Enabled and disabled. A reference can repeat across the two accounts, so identify records by id. The search index can lag the database, so start each incremental sync a safety margin before the previous high-water mark and remove duplicates by id. For data synchronization.
        /// </summary>
        [XurrentEnum("all_for_data_sync")]
        AllForDataSync,

        /// <summary>
        /// All CustomCollectionElements which account equals the value supplied via the <c>x-xurrent-account</c> header.
        /// </summary>
        [XurrentEnum("current_account")]
        CurrentAccount
    }
}
