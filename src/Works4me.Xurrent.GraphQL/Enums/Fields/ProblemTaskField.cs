using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="ProblemTask">ProblemTask</see> fields.
    /// </summary>
    public enum ProblemTaskField
    {
        /// <summary>
        /// The account field.
        /// </summary>
        [XurrentEnum("account")]
        Account,

        /// <summary>
        /// The close note field.
        /// </summary>
        [XurrentEnum("closeNote")]
        CloseNote,

        /// <summary>
        /// The closed at field.
        /// </summary>
        [XurrentEnum("closedAt")]
        ClosedAt,

        /// <summary>
        /// The closed by field.
        /// </summary>
        [XurrentEnum("closedBy")]
        ClosedBy,

        /// <summary>
        /// The created at field.
        /// </summary>
        [XurrentEnum("createdAt")]
        CreatedAt,

        /// <summary>
        /// The created by field.
        /// </summary>
        [XurrentEnum("createdBy")]
        CreatedBy,

        /// <summary>
        /// The desired completion at field.
        /// </summary>
        [XurrentEnum("desiredCompletionAt")]
        DesiredCompletionAt,

        /// <summary>
        /// The id field.
        /// </summary>
        [XurrentEnum("id")]
        Id,

        /// <summary>
        /// The instructions field.
        /// </summary>
        [XurrentEnum("instructions")]
        Instructions,

        /// <summary>
        /// The life cycle state field.
        /// </summary>
        [XurrentEnum("lifeCycleState")]
        LifeCycleState,

        /// <summary>
        /// The manager field.
        /// </summary>
        [XurrentEnum("manager")]
        Manager,

        /// <summary>
        /// The member field.
        /// </summary>
        [XurrentEnum("member")]
        Member,

        /// <summary>
        /// The position field.
        /// </summary>
        [XurrentEnum("position")]
        Position,

        /// <summary>
        /// The priority field.
        /// </summary>
        [XurrentEnum("priority")]
        Priority,

        /// <summary>
        /// The problem field.
        /// </summary>
        [XurrentEnum("problem")]
        Problem,

        /// <summary>
        /// The problem task id field.
        /// </summary>
        [XurrentEnum("problemTaskId")]
        ProblemTaskId,

        /// <summary>
        /// The problem task type field.
        /// </summary>
        [XurrentEnum("problemTaskType")]
        ProblemTaskType,

        /// <summary>
        /// The request field.
        /// </summary>
        [XurrentEnum("request")]
        Request,

        /// <summary>
        /// The risk field.
        /// </summary>
        [XurrentEnum("risk")]
        Risk,

        /// <summary>
        /// The status field.
        /// </summary>
        [XurrentEnum("status")]
        Status,

        /// <summary>
        /// The subject field.
        /// </summary>
        [XurrentEnum("subject")]
        Subject,

        /// <summary>
        /// The team field.
        /// </summary>
        [XurrentEnum("team")]
        Team,

        /// <summary>
        /// The updated at field.
        /// </summary>
        [XurrentEnum("updatedAt")]
        UpdatedAt
    }
}
