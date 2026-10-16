using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Filter to determine which TeamInvolvement records are returned.
    /// </summary>
    public enum TeamInvolvementFilterField
    {
        /// <summary>
        /// Filter on Account.
        /// </summary>
        [XurrentEnum("account")]
        Account,

        /// <summary>
        /// Created in supplied range.
        /// </summary>
        [XurrentEnum("createdAt")]
        CreatedAt,

        /// <summary>
        /// Ended at in supplied range.
        /// </summary>
        [XurrentEnum("endedAt")]
        EndedAt,

        /// <summary>
        /// Filter on node ID.
        /// </summary>
        [XurrentEnum("id")]
        Id,

        /// <summary>
        /// Period in supplied range.
        /// </summary>
        [XurrentEnum("involvedDuring")]
        InvolvedDuring,

        /// <summary>
        /// Filter on Member.
        /// </summary>
        [XurrentEnum("member")]
        Member,

        /// <summary>
        /// Filter on From team.
        /// </summary>
        [XurrentEnum("previousTeam")]
        PreviousTeam,

        /// <summary>
        /// Filter on Request.
        /// </summary>
        [XurrentEnum("request")]
        Request,

        /// <summary>
        /// Period in supplied range.
        /// </summary>
        [XurrentEnum("startedAt")]
        StartedAt,

        /// <summary>
        /// Filter on Team.
        /// </summary>
        [XurrentEnum("team")]
        Team,

        /// <summary>
        /// Updated in supplied range.
        /// </summary>
        [XurrentEnum("updatedAt")]
        UpdatedAt
    }
}
