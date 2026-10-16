using System;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="TeamInvolvement"/> query class.
    /// </summary>
    public class TeamInvolvementQuery : Query<TeamInvolvement, TeamInvolvementQuery, TeamInvolvementView, TeamInvolvementField, TeamInvolvementFilterField, TeamInvolvementOrderField>
    {
        /// <summary>
        /// Initialize a new <see cref="TeamInvolvementQuery"/> instance.
        /// </summary>
        public TeamInvolvementQuery() : base("teamInvolvements", true)
        {
        }

        /// <summary>
        /// The account under which the team involvement is filed, which is the account on whose behalf the team handled the request.
        /// </summary>
        /// <param name="query">The account query.</param>
        /// <returns>The same <see cref="TeamInvolvementQuery"/>, updated to include the "Account" sub-query.</returns>
        public TeamInvolvementQuery SelectAccount(AccountQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("account", query, false);
        }

        /// <summary>
        /// The member of the team to whom the request was assigned while the team held it.
        /// </summary>
        /// <param name="query">The member query.</param>
        /// <returns>The same <see cref="TeamInvolvementQuery"/>, updated to include the "Member" sub-query.</returns>
        public TeamInvolvementQuery SelectMember(PersonQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("member", query, false);
        }

        /// <summary>
        /// The team that held the request before this team.
        /// </summary>
        /// <param name="query">The previous team query.</param>
        /// <returns>The same <see cref="TeamInvolvementQuery"/>, updated to include the "PreviousTeam" sub-query.</returns>
        public TeamInvolvementQuery SelectPreviousTeam(TeamQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("previousTeam", query, false);
        }

        /// <summary>
        /// The request the team held.
        /// </summary>
        /// <param name="query">The request query.</param>
        /// <returns>The same <see cref="TeamInvolvementQuery"/>, updated to include the "Request" sub-query.</returns>
        public TeamInvolvementQuery SelectRequest(RequestQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("request", query, false);
        }

        /// <summary>
        /// The team that held the request.
        /// </summary>
        /// <param name="query">The team query.</param>
        /// <returns>The same <see cref="TeamInvolvementQuery"/>, updated to include the "Team" sub-query.</returns>
        public TeamInvolvementQuery SelectTeam(TeamQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("team", query, false);
        }

        /// <summary>
        /// Adds a free-form search filter to this <see cref="TeamInvolvementQuery"/>.
        /// </summary>
        /// <param name="value">The filter value.</param>
        /// <returns>The same <see cref="TeamInvolvementQuery">TeamInvolvementQuery</see>, updated to include the "Search" sub-query.</returns>
        public TeamInvolvementQuery Search(string value)
        {
            return AddQueryFilter(value);
        }
    }
}
