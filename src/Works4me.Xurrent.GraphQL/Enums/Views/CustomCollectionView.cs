using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Views on CustomCollections.
    /// </summary>
    public enum CustomCollectionView
    {
        /// <summary>
        /// All CustomCollections of the account, and of its directory account when you have the Auditor, Account Administrator or Account Designer role in the account. Enabled and disabled. A reference can repeat across the two accounts, so identify records by id. For data synchronization.
        /// </summary>
        [XurrentEnum("all_for_data_sync")]
        AllForDataSync,

        /// <summary>
        /// All CustomCollections which account equals the value supplied via the <c>x-xurrent-account</c> header.
        /// </summary>
        [XurrentEnum("current_account")]
        CurrentAccount
    }
}
