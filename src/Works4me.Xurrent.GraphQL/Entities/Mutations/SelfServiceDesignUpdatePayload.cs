using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/selfservicedesignupdatepayload/">SelfServiceDesignUpdatePayload</see> in Xurrent.
    /// </summary>
    public sealed class SelfServiceDesignUpdatePayload : MutationResultBase
    {
        /// <summary>
        /// Record after mutation.
        /// </summary>
        [XurrentField("selfServiceDesign")]
        public SelfServiceDesign? SelfServiceDesign { get; internal set; }
    }
}
