using System;
using System.Collections.Generic;
using System.Diagnostics;
using Works4me.Xurrent.GraphQL.Attributes;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/productcategory/">ProductCategory</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    [XurrentEntity("ProductCategory")]
    public sealed class ProductCategory : IDataItem, IHasTranslations, INode, IRecord
    {
        /// <summary>
        /// The account this record belongs to.
        /// </summary>
        [XurrentField("account")]
        public Account? Account { get; internal set; }

        /// <summary>
        /// UI extension that the products in this category get for their configuration items. When it changes, the products that use it change with it.
        /// </summary>
        [XurrentField("ciUiExtension")]
        public UiExtension? CiUiExtension { get; internal set; }

        /// <summary>
        /// The date and time at which the record was created.
        /// </summary>
        [XurrentField("createdAt")]
        public DateTime? CreatedAt { get; internal set; }

        /// <summary>
        /// Whether the product category may not be related to any more products.
        /// </summary>
        [XurrentField("disabled")]
        public bool? Disabled { get; internal set; }

        /// <summary>
        /// Used to include the product category in a group.
        /// </summary>
        [XurrentField("group")]
        public string? Group { get; internal set; }

        /// <summary>
        /// Unique identifier of the record.
        /// </summary>
        [XurrentField("id", IsDefaultQueryProperty = true)]
        public string Id { get; internal set; } = string.Empty;

        /// <summary>
        /// The name of the product category.
        /// </summary>
        [XurrentField("name", IsDefaultQueryProperty = true)]
        public string? Name { get; internal set; }

        /// <summary>
        /// The hyperlink to the image file for the record.
        /// </summary>
        [XurrentField("pictureUri")]
        public Uri? PictureUri { get; internal set; }

        [XurrentField("products")]
        internal PagedResponse<Product>? ProductsCollection { get; set; }
        /// <summary>
        /// Products in this category.
        /// </summary>
        public ReadOnlyDataCollection<Product>? Products { get => ProductsCollection?.Data is null ? null : new ReadOnlyDataCollection<Product>(ProductsCollection.Data); }

        /// <summary>
        /// Automatically set to the concatenation of the Group field value and the Name field value, separated by a forward slash, written in lower case characters and with all spaces replaced by an underscore character.
        /// </summary>
        [XurrentField("reference")]
        public string? Reference { get; internal set; }

        /// <summary>
        /// Number of days before a CI's end-of-support date after which a lifecycle review is flagged. Leave empty to disable this review.
        /// </summary>
        [XurrentField("reviewEndOfSupportDays")]
        public long? ReviewEndOfSupportDays { get; internal set; }

        /// <summary>
        /// Request template used to create a request straight away when a lifecycle review is flagged for the end-of-support date. Empty when the review waits in the Lifecycle Reviews queue.
        /// </summary>
        [XurrentField("reviewEndOfSupportTemplate")]
        public RequestTemplate? ReviewEndOfSupportTemplate { get; internal set; }

        /// <summary>
        /// Number of days after a CI's in-use-since date after which a lifecycle review is flagged. Leave empty to disable this review.
        /// </summary>
        [XurrentField("reviewInUseSinceDays")]
        public long? ReviewInUseSinceDays { get; internal set; }

        /// <summary>
        /// Request template used to create a request straight away when a lifecycle review is flagged for the in-use-since date. Empty when the review waits in the Lifecycle Reviews queue.
        /// </summary>
        [XurrentField("reviewInUseSinceTemplate")]
        public RequestTemplate? ReviewInUseSinceTemplate { get; internal set; }

        /// <summary>
        /// Number of days since a CI was last seen after which a lifecycle review is flagged. Leave empty to disable this review.
        /// </summary>
        [XurrentField("reviewLastSeenDays")]
        public long? ReviewLastSeenDays { get; internal set; }

        /// <summary>
        /// Request template used to create a request straight away when a lifecycle review is flagged for the last-seen date. Empty when the review waits in the Lifecycle Reviews queue.
        /// </summary>
        [XurrentField("reviewLastSeenTemplate")]
        public RequestTemplate? ReviewLastSeenTemplate { get; internal set; }

        /// <summary>
        /// Number of days before a CI's license-expiry date after which a lifecycle review is flagged. Leave empty to disable this review.
        /// </summary>
        [XurrentField("reviewLicenseExpiryDays")]
        public long? ReviewLicenseExpiryDays { get; internal set; }

        /// <summary>
        /// Request template used to create a request straight away when a lifecycle review is flagged for the license-expiry date. Empty when the review waits in the Lifecycle Reviews queue.
        /// </summary>
        [XurrentField("reviewLicenseExpiryTemplate")]
        public RequestTemplate? ReviewLicenseExpiryTemplate { get; internal set; }

        /// <summary>
        /// Number of days before a CI's warranty-expiry date after which a lifecycle review is flagged. Leave empty to disable this review.
        /// </summary>
        [XurrentField("reviewWarrantyExpiryDays")]
        public long? ReviewWarrantyExpiryDays { get; internal set; }

        /// <summary>
        /// Request template used to create a request straight away when a lifecycle review is flagged for the warranty-expiry date. Empty when the review waits in the Lifecycle Reviews queue.
        /// </summary>
        [XurrentField("reviewWarrantyExpiryTemplate")]
        public RequestTemplate? ReviewWarrantyExpiryTemplate { get; internal set; }

        /// <summary>
        /// Used to select a set of rules that are to be applied to the products to which the product category is related, as well as the configuration items that are related to those products. The selected rule set dictates which fields are available for these product and configuration items.
        /// </summary>
        [XurrentField("ruleSet")]
        public ProductCategoryRuleSet? RuleSet { get; internal set; }

        /// <summary>
        /// An identifier for the client application submitting the resource or the name of an external system.
        /// </summary>
        [XurrentField("source")]
        public string? Source { get; internal set; }

        /// <summary>
        /// The unique identifier of the resource in an external system.
        /// </summary>
        [XurrentField("sourceID")]
        public string? SourceID { get; internal set; }

        [XurrentField("translations")]
        internal PagedResponse<Translation>? TranslationsCollection { get; set; }
        /// <summary>
        /// Translations associated with this object.
        /// </summary>
        public ReadOnlyDataCollection<Translation>? Translations { get => TranslationsCollection?.Data is null ? null : new ReadOnlyDataCollection<Translation>(TranslationsCollection.Data); }

        /// <summary>
        /// UI extension that is linked to the product category.
        /// </summary>
        [XurrentField("uiExtension")]
        public UiExtension? UiExtension { get; internal set; }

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
            if (data is ProductCategory productCategory)
            {
                ProductsCollection?.Data?.AddRange(productCategory.Products);
                TranslationsCollection?.Data?.AddRange(productCategory.Translations);
            }
        }

        /// <summary>
        /// <br>Returns an enumerable collection of <see cref="ExecutionPageInfo"/> objects describing the pagination state for this item and its children at the specified depth.</br>
        /// <br>This is used to track paging information when working with nested or related data collections.</br>
        /// </summary>
        /// <param name="depth">The maximum recursion depth for retrieving page information.</param>
        IEnumerable<ExecutionPageInfo> IDataItem.GetPageInfo(int depth)
        {
            if (ProductsCollection is not null)
                foreach (ExecutionPageInfo pageInfo in ProductsCollection.GetPageInfo("products", depth))
                    yield return pageInfo;

            if (TranslationsCollection is not null)
                foreach (ExecutionPageInfo pageInfo in TranslationsCollection.GetPageInfo("translations", depth))
                    yield return pageInfo;
        }
    }
}
