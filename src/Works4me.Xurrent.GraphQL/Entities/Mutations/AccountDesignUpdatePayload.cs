using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent an <see href="https://developer.xurrent.com/graphql/object/accountdesignupdatepayload/">AccountDesignUpdatePayload</see> in Xurrent.
    /// </summary>
    public sealed class AccountDesignUpdatePayload : MutationResultBase
    {
        /// <summary>
        /// Record after mutation.
        /// </summary>
        [XurrentField("accountDesign")]
        public AccountDesign? AccountDesign { get; internal set; }
    }
}
