namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Updates the Prepared Version of the Self Service design of the current account, and activates it when <c>activate</c> is <c>true</c>. The first update creates the design.
    /// </summary>
    internal sealed class SelfServiceDesignUpdateMutation : Mutation<SelfServiceDesignUpdateInput>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SelfServiceDesignUpdateMutation"/> class.
        /// </summary>
        /// <param name="data">The input data for the self service design mutation.</param>
        /// <param name="query">The query specifying which fields to return in the response.</param>
        internal SelfServiceDesignUpdateMutation(SelfServiceDesignUpdateInput data, SelfServiceDesignQuery? query)
            : base("selfServiceDesignUpdate", "SelfServiceDesignUpdateInput!", data, query is null ? new SelfServiceDesignUpdatePayloadQuery() : new SelfServiceDesignUpdatePayloadQuery().Select(UpdateQuery(query, "selfServiceDesign")))
        {
        }
    }
}
