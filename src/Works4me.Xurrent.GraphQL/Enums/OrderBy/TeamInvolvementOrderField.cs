using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Fields TeamInvolvement can be ordered on.
    /// </summary>
    public enum TeamInvolvementOrderField
    {
        /// <summary>
        /// Order by <c>CreatedAt</c>.
        /// </summary>
        [XurrentEnum("createdAt")]
        CreatedAt,

        /// <summary>
        /// Order by <c>EndedAt</c>.
        /// </summary>
        [XurrentEnum("endedAt")]
        EndedAt,

        /// <summary>
        /// Order by <c>PreviousTeamName</c>.
        /// </summary>
        [XurrentEnum("previousTeamName")]
        PreviousTeamName,

        /// <summary>
        /// Order by <c>RequestId</c>.
        /// </summary>
        [XurrentEnum("requestId")]
        RequestId,

        /// <summary>
        /// Order by <c>StartedAt</c>.
        /// </summary>
        [XurrentEnum("startedAt")]
        StartedAt,

        /// <summary>
        /// Order by <c>TeamName</c>.
        /// </summary>
        [XurrentEnum("teamName")]
        TeamName,

        /// <summary>
        /// Order by <c>UpdatedAt</c>.
        /// </summary>
        [XurrentEnum("updatedAt")]
        UpdatedAt
    }
}
