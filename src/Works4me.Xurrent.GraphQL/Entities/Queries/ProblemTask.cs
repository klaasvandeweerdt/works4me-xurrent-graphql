using System;
using System.Collections.Generic;
using System.Diagnostics;
using Works4me.Xurrent.GraphQL.Attributes;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/problemtask/">ProblemTask</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    [XurrentEntity("ProblemTask")]
    public sealed class ProblemTask : IDataItem, IHasLifeCycleState, IHasNotes, INode, IRecord
    {
        /// <summary>
        /// The account this record belongs to.
        /// </summary>
        [XurrentField("account")]
        public Account? Account { get; internal set; }

        /// <summary>
        /// The reason why the problem task was completed or canceled.
        /// </summary>
        [XurrentField("closeNote")]
        public string? CloseNote { get; internal set; }

        /// <summary>
        /// Automatically set to the date and time at which the problem task is saved with the status "Completed" or "Canceled".
        /// </summary>
        [XurrentField("closedAt")]
        public DateTime? ClosedAt { get; internal set; }

        /// <summary>
        /// The person who completed or canceled the problem task.
        /// </summary>
        [XurrentField("closedBy")]
        public Person? ClosedBy { get; internal set; }

        /// <summary>
        /// The date and time at which the record was created.
        /// </summary>
        [XurrentField("createdAt")]
        public DateTime? CreatedAt { get; internal set; }

        /// <summary>
        /// The person who created the problem task.
        /// </summary>
        [XurrentField("createdBy")]
        public Person? CreatedBy { get; internal set; }

        /// <summary>
        /// The date and time at which the problem task is expected to be completed.
        /// </summary>
        [XurrentField("desiredCompletionAt")]
        public DateTime? DesiredCompletionAt { get; internal set; }

        /// <summary>
        /// Unique identifier of the record.
        /// </summary>
        [XurrentField("id", IsDefaultQueryProperty = true)]
        public string Id { get; internal set; } = string.Empty;

        /// <summary>
        /// Used to provide instructions for the person to whom the problem task will be assigned.
        /// </summary>
        [XurrentField("instructions")]
        public string? Instructions { get; internal set; }

        [XurrentField("instructionsAttachments")]
        internal PagedResponse<Attachment>? InstructionsAttachmentsCollection { get; set; }
        /// <summary>
        /// Inline images linked to the Instructions field.
        /// </summary>
        public ReadOnlyDataCollection<Attachment>? InstructionsAttachments { get => InstructionsAttachmentsCollection?.Data is null ? null : new ReadOnlyDataCollection<Attachment>(InstructionsAttachmentsCollection.Data); }

        /// <summary>
        /// Current state of the record.
        /// </summary>
        [XurrentField("lifeCycleState")]
        public LifeCycleState? LifeCycleState { get; internal set; }

        /// <summary>
        /// The manager of the problem to which the problem task belongs.
        /// </summary>
        [XurrentField("manager")]
        public Person? Manager { get; internal set; }

        /// <summary>
        /// The person to whom the problem task is to be assigned.
        /// </summary>
        [XurrentField("member")]
        public Person? Member { get; internal set; }

        [XurrentField("notes")]
        internal PagedResponse<Note>? NotesCollection { get; set; }
        /// <summary>
        /// Notes of the record.
        /// </summary>
        public ReadOnlyDataCollection<Note>? Notes { get => NotesCollection?.Data is null ? null : new ReadOnlyDataCollection<Note>(NotesCollection.Data); }

        /// <summary>
        /// The position of the problem task within the list of tasks of the problem. Writing a position moves the task and renumbers the other tasks.
        /// </summary>
        [XurrentField("position")]
        public long? Position { get; internal set; }

        /// <summary>
        /// Used to indicate how important it is that the problem task is completed.
        /// </summary>
        [XurrentField("priority")]
        public ProblemTaskPriority? Priority { get; internal set; }

        /// <summary>
        /// The problem to which the problem task belongs.
        /// </summary>
        [XurrentField("problem")]
        public Problem? Problem { get; internal set; }

        /// <summary>
        /// The record ID as displayed in the UI.
        /// </summary>
        [XurrentField("problemTaskId")]
        public string? ProblemTaskId { get; internal set; }

        /// <summary>
        /// The reference of the problem task type that indicates the kind of work the problem task covers.
        /// </summary>
        [XurrentField("problemTaskType")]
        public string? ProblemTaskType { get; internal set; }

        /// <summary>
        /// Used to link the problem task to a request.
        /// </summary>
        [XurrentField("request")]
        public Request? Request { get; internal set; }

        /// <summary>
        /// Used to link the problem task to a risk. Available only for accounts in which risk management is enabled.
        /// </summary>
        [XurrentField("risk")]
        public Risk? Risk { get; internal set; }

        /// <summary>
        /// The current status of the problem task.
        /// </summary>
        [XurrentField("status")]
        public ProblemTaskStatus? Status { get; internal set; }

        /// <summary>
        /// A short description of the work that the problem task covers.
        /// </summary>
        [XurrentField("subject", IsDefaultQueryProperty = true)]
        public string? Subject { get; internal set; }

        /// <summary>
        /// The team to which the problem task is to be assigned.
        /// </summary>
        [XurrentField("team")]
        public Team? Team { get; internal set; }

        /// <summary>
        /// The date and time of the last update of the record. If the record has no updates it contains the <c>createdAt</c> value.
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
            if (data is ProblemTask problemTask)
            {
                InstructionsAttachmentsCollection?.Data?.AddRange(problemTask.InstructionsAttachments);
                NotesCollection?.Data?.AddRange(problemTask.Notes);
            }
        }

        /// <summary>
        /// <br>Returns an enumerable collection of <see cref="ExecutionPageInfo"/> objects describing the pagination state for this item and its children at the specified depth.</br>
        /// <br>This is used to track paging information when working with nested or related data collections.</br>
        /// </summary>
        /// <param name="depth">The maximum recursion depth for retrieving page information.</param>
        IEnumerable<ExecutionPageInfo> IDataItem.GetPageInfo(int depth)
        {
            if (InstructionsAttachmentsCollection is not null)
                foreach (ExecutionPageInfo pageInfo in InstructionsAttachmentsCollection.GetPageInfo("instructionsAttachments", depth))
                    yield return pageInfo;

            if (NotesCollection is not null)
                foreach (ExecutionPageInfo pageInfo in NotesCollection.GetPageInfo("notes", depth))
                    yield return pageInfo;
        }
    }
}
