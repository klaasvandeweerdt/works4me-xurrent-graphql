using System;
using System.Diagnostics;
using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/productcategoryupdateinput/">ProductCategoryUpdateInput</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    public sealed class ProductCategoryUpdateInput : PropertyChangeSet
    {
        private string? _clientMutationId;
        private string? _source;
        private string? _sourceID;
        private Uri? _pictureUri;
        private string? _uiExtensionId;
        private string? _ciUiExtensionId;
        private bool? _disabled;
        private string? _group;
        private string? _name;
        private long? _reviewEndOfSupportDays;
        private string? _reviewEndOfSupportTemplateId;
        private long? _reviewInUseSinceDays;
        private string? _reviewInUseSinceTemplateId;
        private long? _reviewLastSeenDays;
        private string? _reviewLastSeenTemplateId;
        private long? _reviewLicenseExpiryDays;
        private string? _reviewLicenseExpiryTemplateId;
        private long? _reviewWarrantyExpiryDays;
        private string? _reviewWarrantyExpiryTemplateId;
        private ProductCategoryRuleSet? _ruleSet;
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
        /// The hyperlink to the image file for the record. This may be a <a href="https://developer.mozilla.org/en-US/docs/Web/URI/Reference/Schemes/data">'data URL'</a>, allowing the image to be supplied directly without requiring a separate upload first.
        /// </summary>
        [XurrentField("pictureUri")]
        public Uri? PictureUri
        {
            get => _pictureUri;
            set => _pictureUri = Set("pictureUri", value);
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
        /// Identifier of the UI extension that the products in this category get for their configuration items. When it changes, the products that use it change with it.
        /// </summary>
        [XurrentField("ciUiExtensionId")]
        public string? CiUiExtensionId
        {
            get => _ciUiExtensionId;
            set => _ciUiExtensionId = Set("ciUiExtensionId", value);
        }

        /// <summary>
        /// Whether the product category may not be related to any more products.
        /// </summary>
        [XurrentField("disabled")]
        public bool? Disabled
        {
            get => _disabled;
            set => _disabled = Set("disabled", value);
        }

        /// <summary>
        /// Used to include the product category in a group.
        /// </summary>
        [XurrentField("group")]
        public string? Group
        {
            get => _group;
            set => _group = Set("group", value);
        }

        /// <summary>
        /// The name of the product category.
        /// </summary>
        [XurrentField("name")]
        public string? Name
        {
            get => _name;
            set => _name = Set("name", value);
        }

        /// <summary>
        /// Number of days before the end of support date to flag a configuration item for review.
        /// </summary>
        [XurrentField("reviewEndOfSupportDays")]
        public long? ReviewEndOfSupportDays
        {
            get => _reviewEndOfSupportDays;
            set => _reviewEndOfSupportDays = Set("reviewEndOfSupportDays", value);
        }

        /// <summary>
        /// Identifier of the request template used to create a request straight away when a lifecycle review is flagged for the end-of-support date. Leave empty to have the review wait in the Lifecycle Reviews queue. The template must have the category Incident, RFC, RFI, Other or Case, or no category in an account that uses case management.
        /// </summary>
        [XurrentField("reviewEndOfSupportTemplateId")]
        public string? ReviewEndOfSupportTemplateId
        {
            get => _reviewEndOfSupportTemplateId;
            set => _reviewEndOfSupportTemplateId = Set("reviewEndOfSupportTemplateId", value);
        }

        /// <summary>
        /// Number of days since the in use since date to flag a configuration item for review.
        /// </summary>
        [XurrentField("reviewInUseSinceDays")]
        public long? ReviewInUseSinceDays
        {
            get => _reviewInUseSinceDays;
            set => _reviewInUseSinceDays = Set("reviewInUseSinceDays", value);
        }

        /// <summary>
        /// Identifier of the request template used to create a request straight away when a lifecycle review is flagged for the in-use-since date. Leave empty to have the review wait in the Lifecycle Reviews queue. The template must have the category Incident, RFC, RFI, Other or Case, or no category in an account that uses case management.
        /// </summary>
        [XurrentField("reviewInUseSinceTemplateId")]
        public string? ReviewInUseSinceTemplateId
        {
            get => _reviewInUseSinceTemplateId;
            set => _reviewInUseSinceTemplateId = Set("reviewInUseSinceTemplateId", value);
        }

        /// <summary>
        /// Number of days since last seen to flag a configuration item for review.
        /// </summary>
        [XurrentField("reviewLastSeenDays")]
        public long? ReviewLastSeenDays
        {
            get => _reviewLastSeenDays;
            set => _reviewLastSeenDays = Set("reviewLastSeenDays", value);
        }

        /// <summary>
        /// Identifier of the request template used to create a request straight away when a lifecycle review is flagged for the last-seen date. Leave empty to have the review wait in the Lifecycle Reviews queue. The template must have the category Incident, RFC, RFI, Other or Case, or no category in an account that uses case management.
        /// </summary>
        [XurrentField("reviewLastSeenTemplateId")]
        public string? ReviewLastSeenTemplateId
        {
            get => _reviewLastSeenTemplateId;
            set => _reviewLastSeenTemplateId = Set("reviewLastSeenTemplateId", value);
        }

        /// <summary>
        /// Number of days before license expiry to flag a configuration item for review.
        /// </summary>
        [XurrentField("reviewLicenseExpiryDays")]
        public long? ReviewLicenseExpiryDays
        {
            get => _reviewLicenseExpiryDays;
            set => _reviewLicenseExpiryDays = Set("reviewLicenseExpiryDays", value);
        }

        /// <summary>
        /// Identifier of the request template used to create a request straight away when a lifecycle review is flagged for the license-expiry date. Leave empty to have the review wait in the Lifecycle Reviews queue. The template must have the category Incident, RFC, RFI, Other or Case, or no category in an account that uses case management.
        /// </summary>
        [XurrentField("reviewLicenseExpiryTemplateId")]
        public string? ReviewLicenseExpiryTemplateId
        {
            get => _reviewLicenseExpiryTemplateId;
            set => _reviewLicenseExpiryTemplateId = Set("reviewLicenseExpiryTemplateId", value);
        }

        /// <summary>
        /// Number of days before warranty expiry to flag a configuration item for review.
        /// </summary>
        [XurrentField("reviewWarrantyExpiryDays")]
        public long? ReviewWarrantyExpiryDays
        {
            get => _reviewWarrantyExpiryDays;
            set => _reviewWarrantyExpiryDays = Set("reviewWarrantyExpiryDays", value);
        }

        /// <summary>
        /// Identifier of the request template used to create a request straight away when a lifecycle review is flagged for the warranty-expiry date. Leave empty to have the review wait in the Lifecycle Reviews queue. The template must have the category Incident, RFC, RFI, Other or Case, or no category in an account that uses case management.
        /// </summary>
        [XurrentField("reviewWarrantyExpiryTemplateId")]
        public string? ReviewWarrantyExpiryTemplateId
        {
            get => _reviewWarrantyExpiryTemplateId;
            set => _reviewWarrantyExpiryTemplateId = Set("reviewWarrantyExpiryTemplateId", value);
        }

        /// <summary>
        /// Used to select a set of rules that are to be applied to the products to which the product category is related, as well as the configuration items that are related to those products. The selected rule set dictates which fields are available for these product and configuration items.
        /// </summary>
        [XurrentField("ruleSet")]
        public ProductCategoryRuleSet? RuleSet
        {
            get => _ruleSet;
            set => _ruleSet = Set("ruleSet", value);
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
        /// Initializes a new instance of the <see cref="ProductCategoryUpdateInput"/> class without providing the required values.
        /// </summary>
        public ProductCategoryUpdateInput()
        {
            _id = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductCategoryUpdateInput"/> class.
        /// </summary>
        public ProductCategoryUpdateInput(string id)
        {
            _id = Set("id", id);
        }
    }
}
