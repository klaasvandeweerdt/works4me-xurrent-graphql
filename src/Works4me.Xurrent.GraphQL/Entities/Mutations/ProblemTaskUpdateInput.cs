using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/problemtaskupdateinput/">ProblemTaskUpdateInput</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    public sealed class ProblemTaskUpdateInput : PropertyChangeSet
    {
        private string? _clientMutationId;
        private string? _closeNote;
        private DateTime? _desiredCompletionAt;
        private string? _instructions;
        private Collection<AttachmentInput>? _instructionsAttachments;
        private string? _memberId;
        private string? _note;
        private long? _position;
        private ProblemTaskPriority? _priority;
        private string? _problemId;
        private string? _problemTaskType;
        private string? _requestId;
        private string? _riskId;
        private ProblemTaskStatus? _status;
        private string? _subject;
        private string? _teamId;
        private string _id;

        /// <summary>
        /// A unique identifier for the client performing the mutation.
        /// </summary>
        [XurrentField("clientMutationId")]
        public string? ClientMutationId
        {
            get => _clientMutationId;
            set => _clientMutationId = Set("clientMutationId", value);
        }

        /// <summary>
        /// The reason why the problem task was completed or canceled. Required when the status is <c>completed</c> or <c>canceled</c>.
        /// </summary>
        [XurrentField("closeNote")]
        public string? CloseNote
        {
            get => _closeNote;
            set => _closeNote = Set("closeNote", value);
        }

        /// <summary>
        /// The date and time at which the problem task is expected to be completed.
        /// </summary>
        [XurrentField("desiredCompletionAt")]
        public DateTime? DesiredCompletionAt
        {
            get => _desiredCompletionAt;
            set => _desiredCompletionAt = Set("desiredCompletionAt", value);
        }

        /// <summary>
        /// Used to provide instructions for the person to whom the problem task will be assigned.
        /// </summary>
        [XurrentField("instructions")]
        public string? Instructions
        {
            get => _instructions;
            set => _instructions = Set("instructions", value);
        }

        /// <summary>
        /// The attachments used in the instructions field.
        /// </summary>
        [XurrentField("instructionsAttachments")]
        public Collection<AttachmentInput>? InstructionsAttachments
        {
            get => _instructionsAttachments;
            set => _instructionsAttachments = Set("instructionsAttachments", value);
        }

        /// <summary>
        /// Identifier of the person to whom the problem task is to be assigned. Required unless the status is <c>assigned</c>.
        /// </summary>
        [XurrentField("memberId")]
        public string? MemberId
        {
            get => _memberId;
            set => _memberId = Set("memberId", value);
        }

        /// <summary>
        /// Used to record progress, findings and other information about the work on the problem task.
        /// </summary>
        [XurrentField("note")]
        public string? Note
        {
            get => _note;
            set => _note = Set("note", value);
        }

        /// <summary>
        /// The position of the problem task within the list of tasks of the problem. Writing a position moves the task and renumbers the other tasks.
        /// </summary>
        [XurrentField("position")]
        public long? Position
        {
            get => _position;
            set => _position = Set("position", value);
        }

        /// <summary>
        /// Used to indicate how important it is that the problem task is completed. Defaults to <c>medium</c>.
        /// </summary>
        [XurrentField("priority")]
        public ProblemTaskPriority? Priority
        {
            get => _priority;
            set => _priority = Set("priority", value);
        }

        /// <summary>
        /// Identifier of the problem to which the problem task belongs.
        /// </summary>
        [XurrentField("problemId")]
        public string? ProblemId
        {
            get => _problemId;
            set => _problemId = Set("problemId", value);
        }

        /// <summary>
        /// The reference of the problem task type that indicates the kind of work the problem task covers. Defaults to the account default.
        /// </summary>
        [XurrentField("problemTaskType")]
        public string? ProblemTaskType
        {
            get => _problemTaskType;
            set => _problemTaskType = Set("problemTaskType", value);
        }

        /// <summary>
        /// Identifier of the request to link the problem task to.
        /// </summary>
        [XurrentField("requestId")]
        public string? RequestId
        {
            get => _requestId;
            set => _requestId = Set("requestId", value);
        }

        /// <summary>
        /// Identifier of the risk to link the problem task to. Accepted only for accounts in which risk management is enabled.
        /// </summary>
        [XurrentField("riskId")]
        public string? RiskId
        {
            get => _riskId;
            set => _riskId = Set("riskId", value);
        }

        /// <summary>
        /// The current status of the problem task. Defaults to <c>assigned</c>.
        /// </summary>
        [XurrentField("status")]
        public ProblemTaskStatus? Status
        {
            get => _status;
            set => _status = Set("status", value);
        }

        /// <summary>
        /// A short description of the work that the problem task covers.
        /// </summary>
        [XurrentField("subject")]
        public string? Subject
        {
            get => _subject;
            set => _subject = Set("subject", value);
        }

        /// <summary>
        /// Identifier of the team to which the problem task is to be assigned. Defaults to the team of the problem.
        /// </summary>
        [XurrentField("teamId")]
        public string? TeamId
        {
            get => _teamId;
            set => _teamId = Set("teamId", value);
        }

        /// <summary>
        /// The node ID of the record to update.
        /// </summary>
        [XurrentField("id")]
        public string Id
        {
            get => _id;
            set => _id = Set("id", value);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProblemTaskUpdateInput"/> class without providing the required values.
        /// </summary>
        public ProblemTaskUpdateInput()
        {
            _id = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProblemTaskUpdateInput"/> class.
        /// </summary>
        public ProblemTaskUpdateInput(string id)
        {
            _id = Set("id", id);
        }
    }
}
