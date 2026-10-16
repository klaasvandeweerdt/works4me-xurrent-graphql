using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="TeamInvolvement">TeamInvolvement</see> fields.
    /// </summary>
    public enum TeamInvolvementField
    {
        /// <summary>
        /// The account field.
        /// </summary>
        [XurrentEnum("account")]
        Account,

        /// <summary>
        /// The created at field.
        /// </summary>
        [XurrentEnum("createdAt")]
        CreatedAt,

        /// <summary>
        /// The duration field.
        /// </summary>
        [XurrentEnum("duration")]
        Duration,

        /// <summary>
        /// The ended at field.
        /// </summary>
        [XurrentEnum("endedAt")]
        EndedAt,

        /// <summary>
        /// The handoff field.
        /// </summary>
        [XurrentEnum("handoff")]
        Handoff,

        /// <summary>
        /// The id field.
        /// </summary>
        [XurrentEnum("id")]
        Id,

        /// <summary>
        /// The interval state field.
        /// </summary>
        [XurrentEnum("intervalState")]
        IntervalState,

        /// <summary>
        /// The member field.
        /// </summary>
        [XurrentEnum("member")]
        Member,

        /// <summary>
        /// The previous team field.
        /// </summary>
        [XurrentEnum("previousTeam")]
        PreviousTeam,

        /// <summary>
        /// The request field.
        /// </summary>
        [XurrentEnum("request")]
        Request,

        /// <summary>
        /// The started at field.
        /// </summary>
        [XurrentEnum("startedAt")]
        StartedAt,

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
