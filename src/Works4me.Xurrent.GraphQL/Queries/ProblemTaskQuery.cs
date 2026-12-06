using System;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="ProblemTask"/> query class.
    /// </summary>
    public class ProblemTaskQuery : Query<ProblemTask, ProblemTaskQuery, DefaultView, ProblemTaskField, ProblemTaskFilterField, DefaultOrderField>
    {
        /// <summary>
        /// Initialize a new <see cref="ProblemTaskQuery"/> instance.
        /// </summary>
        public ProblemTaskQuery() : base("problemTasks", true)
        {
        }

        /// <summary>
        /// The account this record belongs to.
        /// </summary>
        /// <param name="query">The account query.</param>
        /// <returns>The same <see cref="ProblemTaskQuery"/>, updated to include the "Account" sub-query.</returns>
        public ProblemTaskQuery SelectAccount(AccountQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("account", query, false);
        }

        /// <summary>
        /// The person who completed or canceled the problem task.
        /// </summary>
        /// <param name="query">The closed by query.</param>
        /// <returns>The same <see cref="ProblemTaskQuery"/>, updated to include the "ClosedBy" sub-query.</returns>
        public ProblemTaskQuery SelectClosedBy(PersonQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("closedBy", query, false);
        }

        /// <summary>
        /// The person who created the problem task.
        /// </summary>
        /// <param name="query">The created by query.</param>
        /// <returns>The same <see cref="ProblemTaskQuery"/>, updated to include the "CreatedBy" sub-query.</returns>
        public ProblemTaskQuery SelectCreatedBy(PersonQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("createdBy", query, false);
        }

        /// <summary>
        /// Inline images linked to the Instructions field.
        /// </summary>
        /// <param name="query">The instructions attachments query.</param>
        /// <returns>The same <see cref="ProblemTaskQuery"/>, updated to include the "InstructionsAttachments" sub-query.</returns>
        public ProblemTaskQuery SelectInstructionsAttachments(AttachmentQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("instructionsAttachments", query, true);
        }

        /// <summary>
        /// The manager of the problem to which the problem task belongs.
        /// </summary>
        /// <param name="query">The manager query.</param>
        /// <returns>The same <see cref="ProblemTaskQuery"/>, updated to include the "Manager" sub-query.</returns>
        public ProblemTaskQuery SelectManager(PersonQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("manager", query, false);
        }

        /// <summary>
        /// The person to whom the problem task is to be assigned.
        /// </summary>
        /// <param name="query">The member query.</param>
        /// <returns>The same <see cref="ProblemTaskQuery"/>, updated to include the "Member" sub-query.</returns>
        public ProblemTaskQuery SelectMember(PersonQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("member", query, false);
        }

        /// <summary>
        /// Notes of the record.
        /// </summary>
        /// <param name="query">The notes query.</param>
        /// <returns>The same <see cref="ProblemTaskQuery"/>, updated to include the "Notes" sub-query.</returns>
        public ProblemTaskQuery SelectNotes(NoteQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("notes", query, true);
        }

        /// <summary>
        /// The problem to which the problem task belongs.
        /// </summary>
        /// <param name="query">The problem query.</param>
        /// <returns>The same <see cref="ProblemTaskQuery"/>, updated to include the "Problem" sub-query.</returns>
        public ProblemTaskQuery SelectProblem(ProblemQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("problem", query, false);
        }

        /// <summary>
        /// Used to link the problem task to a request.
        /// </summary>
        /// <param name="query">The request query.</param>
        /// <returns>The same <see cref="ProblemTaskQuery"/>, updated to include the "Request" sub-query.</returns>
        public ProblemTaskQuery SelectRequest(RequestQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("request", query, false);
        }

        /// <summary>
        /// Used to link the problem task to a risk. Available only for accounts in which risk management is enabled.
        /// </summary>
        /// <param name="query">The risk query.</param>
        /// <returns>The same <see cref="ProblemTaskQuery"/>, updated to include the "Risk" sub-query.</returns>
        public ProblemTaskQuery SelectRisk(RiskQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("risk", query, false);
        }

        /// <summary>
        /// The team to which the problem task is to be assigned.
        /// </summary>
        /// <param name="query">The team query.</param>
        /// <returns>The same <see cref="ProblemTaskQuery"/>, updated to include the "Team" sub-query.</returns>
        public ProblemTaskQuery SelectTeam(TeamQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("team", query, false);
        }
    }
}
