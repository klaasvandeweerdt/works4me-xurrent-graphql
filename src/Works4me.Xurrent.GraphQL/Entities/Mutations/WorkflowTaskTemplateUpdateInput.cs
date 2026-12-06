using System.Collections.ObjectModel;
using System.Diagnostics;
using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/tasktemplateupdateinput/">WorkflowTaskTemplateUpdateInput</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    public sealed class WorkflowTaskTemplateUpdateInput : PropertyChangeSet
    {
        private string? _clientMutationId;
        private string? _source;
        private string? _sourceID;
        private string? _uiExtensionId;
        private bool? _assignToWorkflowManager;
        private bool? _assignToRequester;
        private bool? _assignToRequesterBusinessUnitManager;
        private bool? _assignToRequesterManager;
        private bool? _assignToServiceOwner;
        private bool? _autoAssign;
        private bool? _cabApproval;
        private bool? _cabReview;
        private TaskCategory? _category;
        private bool? _copyNotesToWorkflow;
        private bool? _copyNotesToRequest;
        private bool? _disabled;
        private string? _effortClassId;
        private TaskImpact? _impact;
        private string? _instructions;
        private string? _memberId;
        private string? _note;
        private string? _pdfDesignId;
        private long? _plannedDuration;
        private long? _plannedEffort;
        private long? _plannedEffortWorkflowManager;
        private long? _plannedEffortRequester;
        private long? _plannedEffortRequesterBusinessUnitManager;
        private long? _plannedEffortRequesterManager;
        private long? _plannedEffortServiceOwner;
        private bool? _providerNotAccountable;
        private long? _requiredApprovals;
        private string? _subject;
        private string? _supplierId;
        private string? _requestTemplateId;
        private string? _requestServiceInstanceId;
        private string? _teamId;
        private bool? _urgent;
        private bool? _workHoursAre24x7;
        private Collection<TaskTemplateApprovalInput>? _newApprovals;
        private Collection<string>? _configurationItemIds;
        private Collection<string>? _serviceInstanceIds;
        private string _id;
        private Collection<string>? _approvalsToDelete;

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
        /// An identifier for the client application submitting the resource or the name of an external system.
        /// </summary>
        [XurrentField("source")]
        public string? Source
        {
            get => _source;
            set => _source = Set("source", value);
        }

        /// <summary>
        /// The unique identifier of the resource in an external system.
        /// </summary>
        [XurrentField("sourceID")]
        public string? SourceID
        {
            get => _sourceID;
            set => _sourceID = Set("sourceID", value);
        }

        /// <summary>
        /// UI extension that is to be applied to the record.
        /// </summary>
        [XurrentField("uiExtensionId")]
        public string? UiExtensionId
        {
            get => _uiExtensionId;
            set => _uiExtensionId = Set("uiExtensionId", value);
        }

        /// <summary>
        /// Whether a new task that is being created based on the template is to be assigned to the person who is selected in the Manager field of the workflow to which the task belongs.
        /// </summary>
        [XurrentField("assignToWorkflowManager")]
        public bool? AssignToWorkflowManager
        {
            get => _assignToWorkflowManager;
            set => _assignToWorkflowManager = Set("assignToWorkflowManager", value);
        }

        /// <summary>
        /// Whether a new task that is being created based on the template is to be assigned to the person who is selected in the Requested for field of the request for which the workflow is being generated.
        /// </summary>
        [XurrentField("assignToRequester")]
        public bool? AssignToRequester
        {
            get => _assignToRequester;
            set => _assignToRequester = Set("assignToRequester", value);
        }

        /// <summary>
        /// Whether a new task that is being created based on the template is to be assigned to the person who is selected in the Manager field of the business unit to which the organization belongs that is linked to the person who is selected in the Requested for field of the request for which the workflow is being generated.
        /// </summary>
        [XurrentField("assignToRequesterBusinessUnitManager")]
        public bool? AssignToRequesterBusinessUnitManager
        {
            get => _assignToRequesterBusinessUnitManager;
            set => _assignToRequesterBusinessUnitManager = Set("assignToRequesterBusinessUnitManager", value);
        }

        /// <summary>
        /// Whether the manager of the requester of the first related request is to be selected in the Approver field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("assignToRequesterManager")]
        public bool? AssignToRequesterManager
        {
            get => _assignToRequesterManager;
            set => _assignToRequesterManager = Set("assignToRequesterManager", value);
        }

        /// <summary>
        /// Whether a new task that is being created based on the template is to be assigned to the person who is selected in the Service owner field of the service that is linked to the workflow that the new task is a part of.
        /// </summary>
        [XurrentField("assignToServiceOwner")]
        public bool? AssignToServiceOwner
        {
            get => _assignToServiceOwner;
            set => _assignToServiceOwner = Set("assignToServiceOwner", value);
        }

        /// <summary>
        /// Whether a new task that is being created based on the template is to be assigned to an available member of the team that is selected in the Team field. Can only be set on an implementation task template that has a team selected and no member.
        /// </summary>
        [XurrentField("autoAssign")]
        public bool? AutoAssign
        {
            get => _autoAssign;
            set => _autoAssign = Set("autoAssign", value);
        }

        /// <summary>
        /// Whether an open task that is created based on the template means that its workflow waits for a decision of the change advisory board. Can only be set on an approval task template, and only by an account administrator.
        /// </summary>
        [XurrentField("cabApproval")]
        public bool? CabApproval
        {
            get => _cabApproval;
            set => _cabApproval = Set("cabApproval", value);
        }

        /// <summary>
        /// Whether an open task that is created based on the template brings its emergency workflow to the change advisory board for review once the workflow is implemented. Can only be set on a risk and impact task template, and only by an account administrator.
        /// </summary>
        [XurrentField("cabReview")]
        public bool? CabReview
        {
            get => _cabReview;
            set => _cabReview = Set("cabReview", value);
        }

        /// <summary>
        /// The category that needs to be selected in the Category field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("category")]
        public TaskCategory? Category
        {
            get => _category;
            set => _category = Set("category", value);
        }

        /// <summary>
        /// Whether the Copy note to workflow box of tasks that were created based on the template needs to be checked by default. (The Copy notes to workflow checkbox is called "Copy notes to workflow by default" when the task template is in Edit mode.).
        /// </summary>
        [XurrentField("copyNotesToWorkflow")]
        public bool? CopyNotesToWorkflow
        {
            get => _copyNotesToWorkflow;
            set => _copyNotesToWorkflow = Set("copyNotesToWorkflow", value);
        }

        /// <summary>
        /// Whether the Copy note to request box of tasks that were created based on the template needs to be checked by default. (The Copy notes to request checkbox is called "Copy notes to request by default" when the task template is in Edit mode.).
        /// </summary>
        [XurrentField("copyNotesToRequest")]
        public bool? CopyNotesToRequest
        {
            get => _copyNotesToRequest;
            set => _copyNotesToRequest = Set("copyNotesToRequest", value);
        }

        /// <summary>
        /// Whether the task template may not be used to help register new tasks.
        /// </summary>
        [XurrentField("disabled")]
        public bool? Disabled
        {
            get => _disabled;
            set => _disabled = Set("disabled", value);
        }

        /// <summary>
        /// Identifier of the effort class that is selected by default, when someone registers time on a task created based on the template.
        /// </summary>
        [XurrentField("effortClassId")]
        public string? EffortClassId
        {
            get => _effortClassId;
            set => _effortClassId = Set("effortClassId", value);
        }

        /// <summary>
        /// The impact level that needs to be selected in the Impact field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("impact")]
        public TaskImpact? Impact
        {
            get => _impact;
            set => _impact = Set("impact", value);
        }

        /// <summary>
        /// The information that needs to be copied to the Instructions field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("instructions")]
        public string? Instructions
        {
            get => _instructions;
            set => _instructions = Set("instructions", value);
        }

        /// <summary>
        /// Identifier of the person who should be selected in the Member field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("memberId")]
        public string? MemberId
        {
            get => _memberId;
            set => _memberId = Set("memberId", value);
        }

        /// <summary>
        /// The information that needs to be copied to the Note field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("note")]
        public string? Note
        {
            get => _note;
            set => _note = Set("note", value);
        }

        /// <summary>
        /// Identifier of the PDF design that needs to be copied to the PDF design field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("pdfDesignId")]
        public string? PdfDesignId
        {
            get => _pdfDesignId;
            set => _pdfDesignId = Set("pdfDesignId", value);
        }

        /// <summary>
        /// The number of minutes that should be entered in the Planned duration field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("plannedDuration")]
        public long? PlannedDuration
        {
            get => _plannedDuration;
            set => _plannedDuration = Set("plannedDuration", value);
        }

        /// <summary>
        /// The number of minutes the member is expected to spend working on a task that was created based on the template.
        /// </summary>
        [XurrentField("plannedEffort")]
        public long? PlannedEffort
        {
            get => _plannedEffort;
            set => _plannedEffort = Set("plannedEffort", value);
        }

        /// <summary>
        /// The number of minutes the workflow manager is expected to spend working on a task that was created based on the template.
        /// </summary>
        [XurrentField("plannedEffortWorkflowManager")]
        public long? PlannedEffortWorkflowManager
        {
            get => _plannedEffortWorkflowManager;
            set => _plannedEffortWorkflowManager = Set("plannedEffortWorkflowManager", value);
        }

        /// <summary>
        /// The number of minutes the person, who is selected in the Requested for field of the first related request, is expected to spend working on a task that was created based on the template.
        /// </summary>
        [XurrentField("plannedEffortRequester")]
        public long? PlannedEffortRequester
        {
            get => _plannedEffortRequester;
            set => _plannedEffortRequester = Set("plannedEffortRequester", value);
        }

        /// <summary>
        /// The number of minutes the business unit manager of the requester of the first related request is expected to spend working on a task that was created based on the template.
        /// </summary>
        [XurrentField("plannedEffortRequesterBusinessUnitManager")]
        public long? PlannedEffortRequesterBusinessUnitManager
        {
            get => _plannedEffortRequesterBusinessUnitManager;
            set => _plannedEffortRequesterBusinessUnitManager = Set("plannedEffortRequesterBusinessUnitManager", value);
        }

        /// <summary>
        /// The number of minutes the manager of the requester of the first related request is expected to spend working on a task that was created based on the template.
        /// </summary>
        [XurrentField("plannedEffortRequesterManager")]
        public long? PlannedEffortRequesterManager
        {
            get => _plannedEffortRequesterManager;
            set => _plannedEffortRequesterManager = Set("plannedEffortRequesterManager", value);
        }

        /// <summary>
        /// The number of minutes the owner of the service of the related to the workflow is expected to spend working on a task that was created based on the template.
        /// </summary>
        [XurrentField("plannedEffortServiceOwner")]
        public long? PlannedEffortServiceOwner
        {
            get => _plannedEffortServiceOwner;
            set => _plannedEffortServiceOwner = Set("plannedEffortServiceOwner", value);
        }

        /// <summary>
        /// Default: <c>false</c> - Whether the provider indicates not to be accountable for the affected SLAs linked to the requests that are linked to the workflow of a task that was created based on the template.
        /// </summary>
        [XurrentField("providerNotAccountable")]
        public bool? ProviderNotAccountable
        {
            get => _providerNotAccountable;
            set => _providerNotAccountable = Set("providerNotAccountable", value);
        }

        /// <summary>
        /// The number that needs to be specified in the Required approvals field of a new approval task when it is being created based on the template.
        /// </summary>
        [XurrentField("requiredApprovals")]
        public long? RequiredApprovals
        {
            get => _requiredApprovals;
            set => _requiredApprovals = Set("requiredApprovals", value);
        }

        /// <summary>
        /// A short description that needs to be copied to the Subject field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("subject")]
        public string? Subject
        {
            get => _subject;
            set => _subject = Set("subject", value);
        }

        /// <summary>
        /// Identifier of the supplier organization that should be selected in the Supplier field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("supplierId")]
        public string? SupplierId
        {
            get => _supplierId;
            set => _supplierId = Set("supplierId", value);
        }

        /// <summary>
        /// Identifier of the request template that should be selected in the Request template field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("requestTemplateId")]
        public string? RequestTemplateId
        {
            get => _requestTemplateId;
            set => _requestTemplateId = Set("requestTemplateId", value);
        }

        /// <summary>
        /// Identifier of the service instance that should be selected in the Request service instance field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("requestServiceInstanceId")]
        public string? RequestServiceInstanceId
        {
            get => _requestServiceInstanceId;
            set => _requestServiceInstanceId = Set("requestServiceInstanceId", value);
        }

        /// <summary>
        /// Identifier of the team that should be selected in the Team field of a new task when it is being created based on the template.
        /// </summary>
        [XurrentField("teamId")]
        public string? TeamId
        {
            get => _teamId;
            set => _teamId = Set("teamId", value);
        }

        /// <summary>
        /// Whether a new task that is created based on the template is to be marked as urgent.
        /// </summary>
        [XurrentField("urgent")]
        public bool? Urgent
        {
            get => _urgent;
            set => _urgent = Set("urgent", value);
        }

        /// <summary>
        /// Whether the completion target of tasks created based on the template are calculated using a 24x7 calendar rather than normal business hours.
        /// </summary>
        [XurrentField("workHoursAre24x7")]
        public bool? WorkHoursAre24x7
        {
            get => _workHoursAre24x7;
            set => _workHoursAre24x7 = Set("workHoursAre24x7", value);
        }

        /// <summary>
        /// Approvals of the task template.
        /// </summary>
        [XurrentField("newApprovals")]
        public Collection<TaskTemplateApprovalInput>? NewApprovals
        {
            get => _newApprovals;
            set => _newApprovals = Set("newApprovals", value);
        }

        /// <summary>
        /// Identifiers of the configuration items of the task template.
        /// </summary>
        [XurrentField("configurationItemIds")]
        public Collection<string>? ConfigurationItemIds
        {
            get => _configurationItemIds;
            set => _configurationItemIds = Set("configurationItemIds", value);
        }

        /// <summary>
        /// Identifiers of the service instances of the task template.
        /// </summary>
        [XurrentField("serviceInstanceIds")]
        public Collection<string>? ServiceInstanceIds
        {
            get => _serviceInstanceIds;
            set => _serviceInstanceIds = Set("serviceInstanceIds", value);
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
        /// Identifiers of approvals to delete.
        /// </summary>
        [XurrentField("approvalsToDelete")]
        public Collection<string>? ApprovalsToDelete
        {
            get => _approvalsToDelete;
            set => _approvalsToDelete = Set("approvalsToDelete", value);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowTaskTemplateUpdateInput"/> class without providing the required values.
        /// </summary>
        public WorkflowTaskTemplateUpdateInput()
        {
            _id = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowTaskTemplateUpdateInput"/> class.
        /// </summary>
        public WorkflowTaskTemplateUpdateInput(string id)
        {
            _id = Set("id", id);
        }
    }
}
