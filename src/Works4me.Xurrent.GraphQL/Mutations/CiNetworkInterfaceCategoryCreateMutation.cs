namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Creates a new CI network interface category.
    /// </summary>
    internal sealed class CiNetworkInterfaceCategoryCreateMutation : Mutation<CiNetworkInterfaceCategoryCreateInput>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CiNetworkInterfaceCategoryCreateMutation"/> class.
        /// </summary>
        /// <param name="data">The input data for the ci network interface category mutation.</param>
        /// <param name="query">The query specifying which fields to return in the response.</param>
        internal CiNetworkInterfaceCategoryCreateMutation(CiNetworkInterfaceCategoryCreateInput data, ConfigurationItemNetworkInterfaceCategoryQuery? query)
            : base("ciNetworkInterfaceCategoryCreate", "CiNetworkInterfaceCategoryCreateInput!", data, query is null ? new CiNetworkInterfaceCategoryCreatePayloadQuery() : new CiNetworkInterfaceCategoryCreatePayloadQuery().Select(UpdateQuery(query, "ciNetworkInterfaceCategory")))
        {
        }
    }
}
