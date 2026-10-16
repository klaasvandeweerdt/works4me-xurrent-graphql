using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Works4me.Xurrent.GraphQL.Attributes;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/teaminvolvement/">TeamInvolvement</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    [XurrentEntity("TeamInvolvement")]
    public sealed class TeamInvolvement : IDataItem, INode
    {
        /// <summary>
        /// The account under which the team involvement is filed, which is the account on whose behalf the team handled the request.
        /// </summary>
        [XurrentField("account")]
        public Account? Account { get; internal set; }

        /// <summary>
        /// The date and time at which the team involvement was created.
        /// </summary>
        [XurrentField("createdAt")]
        public DateTime? CreatedAt { get; internal set; }

        /// <summary>
        /// The number of seconds the team held the request. Empty while the team still holds it.
        /// </summary>
        [XurrentField("duration")]
        public long? Duration { get; internal set; }

        /// <summary>
        /// The date and time at which the team stopped holding the request. Empty while the team still holds it.
        /// </summary>
        [XurrentField("endedAt")]
        public DateTime? EndedAt { get; internal set; }

        /// <summary>
        /// Whether the request was handed off to this team by another team. False for the first team that held the request, and when the team that held it before is this same team, for example after the request was reopened.
        /// </summary>
        [XurrentField("handoff")]
        public bool? Handoff { get; internal set; }

        /// <summary>
        /// Unique identifier of the object.
        /// </summary>
        [XurrentField("id", IsDefaultQueryProperty = true)]
        public string Id { get; internal set; } = string.Empty;

        /// <summary>
        /// Whether the team still holds the request (<c>open</c>) or no longer holds it (<c>closed</c>).
        /// </summary>
        [XurrentField("intervalState")]
        public TeamInvolvementIntervalState? IntervalState { get; internal set; }

        /// <summary>
        /// The member of the team to whom the request was assigned while the team held it.
        /// </summary>
        [XurrentField("member")]
        public Person? Member { get; internal set; }

        /// <summary>
        /// The team that held the request before this team.
        /// </summary>
        [XurrentField("previousTeam")]
        public Team? PreviousTeam { get; internal set; }

        /// <summary>
        /// The request the team held.
        /// </summary>
        [XurrentField("request")]
        public Request? Request { get; internal set; }

        /// <summary>
        /// The date and time at which the team started holding the request.
        /// </summary>
        [XurrentField("startedAt")]
        public DateTime? StartedAt { get; internal set; }

        /// <summary>
        /// The team that held the request.
        /// </summary>
        [XurrentField("team")]
        public Team? Team { get; internal set; }

        /// <summary>
        /// The date and time of the last update of the team involvement.
        /// </summary>
        [XurrentField("updatedAt")]
        public DateTime? UpdatedAt { get; internal set; }

        /// <summary>
        /// <br>Returns a key used internally for merging paged or partial data responses within a <see cref="DataCollection{T}"/>.</br>
        /// <br>This key is not guaranteed to be unique outside the context of merging and should not be relied upon as a business identifier.</br>
        /// </summary>
        string IDataItem.GetMergeKey()
        {
            return Id;
        }

        /// <summary>
        /// <br>Merges connection data from the specified <paramref name="data"/> item into the current item.</br>
        /// <br>This method is intended for consolidating partial or paged results received from multiple responses.</br>
        /// </summary>
        /// <param name="data">The <see cref="IDataItem"/> instance whose connection data should be merged into the current item.</param>
        void IDataItem.MergeConnectionData(IDataItem data)
        {
        }

        /// <summary>
        /// <br>Returns an enumerable collection of <see cref="ExecutionPageInfo"/> objects describing the pagination state for this item and its children at the specified depth.</br>
        /// <br>This is used to track paging information when working with nested or related data collections.</br>
        /// </summary>
        /// <param name="depth">The maximum recursion depth for retrieving page information.</param>
        IEnumerable<ExecutionPageInfo> IDataItem.GetPageInfo(int depth)
        {
            return Enumerable.Empty<ExecutionPageInfo>();
        }
    }
}
