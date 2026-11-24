using System;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="ProductCategory"/> query class.
    /// </summary>
    public class ProductCategoryQuery : Query<ProductCategory, ProductCategoryQuery, ProductCategoryView, ProductCategoryField, ProductCategoryFilterField, ProductCategoryOrderField>
    {
        /// <summary>
        /// Initialize a new <see cref="ProductCategoryQuery"/> instance.
        /// </summary>
        public ProductCategoryQuery() : base("productCategories", true)
        {
        }

        /// <summary>
        /// The account this record belongs to.
        /// </summary>
        /// <param name="query">The account query.</param>
        /// <returns>The same <see cref="ProductCategoryQuery"/>, updated to include the "Account" sub-query.</returns>
        public ProductCategoryQuery SelectAccount(AccountQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("account", query, false);
        }

        /// <summary>
        /// UI extension that the products in this category get for their configuration items. When it changes, the products that use it change with it.
        /// </summary>
        /// <param name="query">The ci ui extension query.</param>
        /// <returns>The same <see cref="ProductCategoryQuery"/>, updated to include the "CiUiExtension" sub-query.</returns>
        public ProductCategoryQuery SelectCiUiExtension(UiExtensionQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("ciUiExtension", query, false);
        }

        /// <summary>
        /// Products in this category.
        /// </summary>
        /// <param name="query">The products query.</param>
        /// <returns>The same <see cref="ProductCategoryQuery"/>, updated to include the "Products" sub-query.</returns>
        public ProductCategoryQuery SelectProducts(ProductQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("products", query, true);
        }

        /// <summary>
        /// Request template used to create a request straight away when a lifecycle review is flagged for the end-of-support date. Empty when the review waits in the Lifecycle Reviews queue.
        /// </summary>
        /// <param name="query">The review end of support template query.</param>
        /// <returns>The same <see cref="ProductCategoryQuery"/>, updated to include the "ReviewEndOfSupportTemplate" sub-query.</returns>
        public ProductCategoryQuery SelectReviewEndOfSupportTemplate(RequestTemplateQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("reviewEndOfSupportTemplate", query, false);
        }

        /// <summary>
        /// Request template used to create a request straight away when a lifecycle review is flagged for the in-use-since date. Empty when the review waits in the Lifecycle Reviews queue.
        /// </summary>
        /// <param name="query">The review in use since template query.</param>
        /// <returns>The same <see cref="ProductCategoryQuery"/>, updated to include the "ReviewInUseSinceTemplate" sub-query.</returns>
        public ProductCategoryQuery SelectReviewInUseSinceTemplate(RequestTemplateQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("reviewInUseSinceTemplate", query, false);
        }

        /// <summary>
        /// Request template used to create a request straight away when a lifecycle review is flagged for the last-seen date. Empty when the review waits in the Lifecycle Reviews queue.
        /// </summary>
        /// <param name="query">The review last seen template query.</param>
        /// <returns>The same <see cref="ProductCategoryQuery"/>, updated to include the "ReviewLastSeenTemplate" sub-query.</returns>
        public ProductCategoryQuery SelectReviewLastSeenTemplate(RequestTemplateQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("reviewLastSeenTemplate", query, false);
        }

        /// <summary>
        /// Request template used to create a request straight away when a lifecycle review is flagged for the license-expiry date. Empty when the review waits in the Lifecycle Reviews queue.
        /// </summary>
        /// <param name="query">The review license expiry template query.</param>
        /// <returns>The same <see cref="ProductCategoryQuery"/>, updated to include the "ReviewLicenseExpiryTemplate" sub-query.</returns>
        public ProductCategoryQuery SelectReviewLicenseExpiryTemplate(RequestTemplateQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("reviewLicenseExpiryTemplate", query, false);
        }

        /// <summary>
        /// Request template used to create a request straight away when a lifecycle review is flagged for the warranty-expiry date. Empty when the review waits in the Lifecycle Reviews queue.
        /// </summary>
        /// <param name="query">The review warranty expiry template query.</param>
        /// <returns>The same <see cref="ProductCategoryQuery"/>, updated to include the "ReviewWarrantyExpiryTemplate" sub-query.</returns>
        public ProductCategoryQuery SelectReviewWarrantyExpiryTemplate(RequestTemplateQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("reviewWarrantyExpiryTemplate", query, false);
        }

        /// <summary>
        /// Translations associated with this object.
        /// </summary>
        /// <param name="query">The translations query.</param>
        /// <returns>The same <see cref="ProductCategoryQuery"/>, updated to include the "Translations" sub-query.</returns>
        public ProductCategoryQuery SelectTranslations(TranslationQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("translations", query, true);
        }

        /// <summary>
        /// UI extension that is linked to the product category.
        /// </summary>
        /// <param name="query">The ui extension query.</param>
        /// <returns>The same <see cref="ProductCategoryQuery"/>, updated to include the "UiExtension" sub-query.</returns>
        public ProductCategoryQuery SelectUiExtension(UiExtensionQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("uiExtension", query, false);
        }

        /// <summary>
        /// Adds a free-form search filter to this <see cref="ProductCategoryQuery"/>.
        /// </summary>
        /// <param name="value">The filter value.</param>
        /// <returns>The same <see cref="ProductCategoryQuery">ProductCategoryQuery</see>, updated to include the "Search" sub-query.</returns>
        public ProductCategoryQuery Search(string value)
        {
            return AddQueryFilter(value);
        }
    }
}
