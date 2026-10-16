using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Attributes to filter problem tasks.
    /// </summary>
    public enum ProblemTaskFilterField
    {
        /// <summary>
        /// Created at in supplied range.
        /// </summary>
        [XurrentEnum("createdAt")]
        CreatedAt,

        /// <summary>
        /// IDs to select.
        /// </summary>
        [XurrentEnum("id")]
        Id,

        /// <summary>
        /// Filter on Member.
        /// </summary>
        [XurrentEnum("memberId")]
        MemberId,

        /// <summary>
        /// Filter on Problem.
        /// </summary>
        [XurrentEnum("problemId")]
        ProblemId,

        /// <summary>
        /// Filter on record ID as displayed in UI.
        /// </summary>
        [XurrentEnum("problemTaskId")]
        ProblemTaskId,

        /// <summary>
        /// Filter on Type.
        /// </summary>
        [XurrentEnum("problemTaskType")]
        ProblemTaskType,

        /// <summary>
        /// Filter on Status.
        /// </summary>
        [XurrentEnum("status")]
        Status,

        /// <summary>
        /// Filter on Team.
        /// </summary>
        [XurrentEnum("teamId")]
        TeamId,

        /// <summary>
        /// Updated at in supplied range.
        /// </summary>
        [XurrentEnum("updatedAt")]
        UpdatedAt
    }
}
