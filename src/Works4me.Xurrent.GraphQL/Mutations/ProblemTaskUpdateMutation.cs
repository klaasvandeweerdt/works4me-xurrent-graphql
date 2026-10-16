namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Updates an existing problem task.
    /// </summary>
    internal sealed class ProblemTaskUpdateMutation : Mutation<ProblemTaskUpdateInput>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProblemTaskUpdateMutation"/> class.
        /// </summary>
        /// <param name="data">The input data for the problem task mutation.</param>
        /// <param name="query">The query specifying which fields to return in the response.</param>
        internal ProblemTaskUpdateMutation(ProblemTaskUpdateInput data, ProblemTaskQuery? query)
            : base("problemTaskUpdate", "ProblemTaskUpdateInput!", data, query is null ? new ProblemTaskUpdatePayloadQuery() : new ProblemTaskUpdatePayloadQuery().Select(UpdateQuery(query, "problemTask")))
        {
        }
    }
}
