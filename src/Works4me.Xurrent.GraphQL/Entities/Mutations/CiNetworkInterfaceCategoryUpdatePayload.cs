using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/cinetworkinterfacecategoryupdatepayload/">CiNetworkInterfaceCategoryUpdatePayload</see> in Xurrent.
    /// </summary>
    public sealed class CiNetworkInterfaceCategoryUpdatePayload : MutationResultBase
    {
        /// <summary>
        /// Record after mutation.
        /// </summary>
        [XurrentField("ciNetworkInterfaceCategory")]
        public ConfigurationItemNetworkInterfaceCategory? CiNetworkInterfaceCategory { get; internal set; }
    }
}
