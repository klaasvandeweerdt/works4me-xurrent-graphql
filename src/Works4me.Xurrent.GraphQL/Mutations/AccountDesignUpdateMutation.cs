namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Updates the design of the current account. The first update creates it.
    /// </summary>
    internal sealed class AccountDesignUpdateMutation : Mutation<AccountDesignUpdateInput>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccountDesignUpdateMutation"/> class.
        /// </summary>
        /// <param name="data">The input data for the account design mutation.</param>
        /// <param name="query">The query specifying which fields to return in the response.</param>
        internal AccountDesignUpdateMutation(AccountDesignUpdateInput data, AccountDesignQuery? query)
            : base("accountDesignUpdate", "AccountDesignUpdateInput!", data, query is null ? new AccountDesignUpdatePayloadQuery() : new AccountDesignUpdatePayloadQuery().Select(UpdateQuery(query, "accountDesign")))
        {
        }
    }
}
