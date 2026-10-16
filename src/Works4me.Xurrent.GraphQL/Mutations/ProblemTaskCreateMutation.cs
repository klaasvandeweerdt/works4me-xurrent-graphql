namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Creates a new problem task.
    /// </summary>
    internal sealed class ProblemTaskCreateMutation : Mutation<ProblemTaskCreateInput>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProblemTaskCreateMutation"/> class.
        /// </summary>
        /// <param name="data">The input data for the problem task mutation.</param>
        /// <param name="query">The query specifying which fields to return in the response.</param>
        internal ProblemTaskCreateMutation(ProblemTaskCreateInput data, ProblemTaskQuery? query)
            : base("problemTaskCreate", "ProblemTaskCreateInput!", data, query is null ? new ProblemTaskCreatePayloadQuery() : new ProblemTaskCreatePayloadQuery().Select(UpdateQuery(query, "problemTask")))
        {
        }
    }
}
