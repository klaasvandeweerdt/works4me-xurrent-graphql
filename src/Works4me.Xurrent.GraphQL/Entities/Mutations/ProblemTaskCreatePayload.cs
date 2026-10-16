using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/problemtaskcreatepayload/">ProblemTaskCreatePayload</see> in Xurrent.
    /// </summary>
    public sealed class ProblemTaskCreatePayload : MutationResultBase
    {
        /// <summary>
        /// Record after mutation.
        /// </summary>
        [XurrentField("problemTask")]
        public ProblemTask? ProblemTask { get; internal set; }
    }
}
