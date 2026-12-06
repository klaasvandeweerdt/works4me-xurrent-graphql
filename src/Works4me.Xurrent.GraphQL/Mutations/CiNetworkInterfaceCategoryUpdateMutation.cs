namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Updates an existing CI network interface category.
    /// </summary>
    internal sealed class CiNetworkInterfaceCategoryUpdateMutation : Mutation<CiNetworkInterfaceCategoryUpdateInput>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CiNetworkInterfaceCategoryUpdateMutation"/> class.
        /// </summary>
        /// <param name="data">The input data for the ci network interface category mutation.</param>
        /// <param name="query">The query specifying which fields to return in the response.</param>
        internal CiNetworkInterfaceCategoryUpdateMutation(CiNetworkInterfaceCategoryUpdateInput data, ConfigurationItemNetworkInterfaceCategoryQuery? query)
            : base("ciNetworkInterfaceCategoryUpdate", "CiNetworkInterfaceCategoryUpdateInput!", data, query is null ? new CiNetworkInterfaceCategoryUpdatePayloadQuery() : new CiNetworkInterfaceCategoryUpdatePayloadQuery().Select(UpdateQuery(query, "ciNetworkInterfaceCategory")))
        {
        }
    }
}
