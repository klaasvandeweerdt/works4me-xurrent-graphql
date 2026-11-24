namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Deletes a time entry.
    /// </summary>
    internal sealed class TimeEntryDeleteMutation : Mutation<TimeEntryDeleteMutationInput>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TimeEntryDeleteMutation"/> class.
        /// </summary>
        /// <param name="data">The input data for the success mutation.</param>
        internal TimeEntryDeleteMutation(TimeEntryDeleteMutationInput data)
            : base("timeEntryDelete", "TimeEntryDeleteMutationInput!", data, new TimeEntryDeleteMutationPayloadQuery())
        {
        }
    }
}
