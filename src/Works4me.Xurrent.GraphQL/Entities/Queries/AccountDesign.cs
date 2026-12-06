using System;
using System.Collections.Generic;
using System.Diagnostics;
using Works4me.Xurrent.GraphQL.Attributes;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Represent an <see href="https://developer.xurrent.com/graphql/object/accountdesign/">AccountDesign</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    [XurrentEntity("AccountDesign")]
    public sealed class AccountDesign : IDataItem, IHasTranslations, INode, IRecord
    {
        /// <summary>
        /// The account this record belongs to.
        /// </summary>
        [XurrentField("account")]
        public Account? Account { get; internal set; }

        /// <summary>
        /// The color palette that the reports and dashboards of the account use, unless a dashboard selects a color palette of its own.
        /// </summary>
        [XurrentField("colorPalette")]
        public ColorPalette? ColorPalette { get; internal set; }

        /// <summary>
        /// The date and time at which the record was created.
        /// </summary>
        [XurrentField("createdAt")]
        public DateTime? CreatedAt { get; internal set; }

        /// <summary>
        /// The description that is displayed when this account can be selected for a new request.
        /// </summary>
        [XurrentField("description")]
        public string? Description { get; internal set; }

        /// <summary>
        /// The hyperlink to the image file for the favicon of the account.
        /// </summary>
        [XurrentField("faviconUri")]
        public Uri? FaviconUri { get; internal set; }

        /// <summary>
        /// Unique identifier of the record.
        /// </summary>
        [XurrentField("id", IsDefaultQueryProperty = true)]
        public string Id { get; internal set; } = string.Empty;

        /// <summary>
        /// The hyperlink to the image file for the logo of the account.
        /// </summary>
        [XurrentField("logoUri")]
        public Uri? LogoUri { get; internal set; }

        /// <summary>
        /// The hyperlink to the image file for the picture that is displayed when this account can be selected for a new request.
        /// </summary>
        [XurrentField("pictureUri")]
        public Uri? PictureUri { get; internal set; }

        /// <summary>
        /// Background color of the sign-in page. Applied only on domains the account owns.
        /// </summary>
        [XurrentField("signInBackgroundColor")]
        public string? SignInBackgroundColor { get; internal set; }

        /// <summary>
        /// Button color of the sign-in page. Applied only on domains the account owns.
        /// </summary>
        [XurrentField("signInButtonColor")]
        public string? SignInButtonColor { get; internal set; }

        /// <summary>
        /// Button text color of the sign-in page. Applied only on domains the account owns.
        /// </summary>
        [XurrentField("signInButtonTextColor")]
        public string? SignInButtonTextColor { get; internal set; }

        /// <summary>
        /// Footer text color of the sign-in page. Applied only on domains the account owns.
        /// </summary>
        [XurrentField("signInFooterTextColor")]
        public string? SignInFooterTextColor { get; internal set; }

        /// <summary>
        /// The title that is displayed when this account can be selected for a new request.
        /// </summary>
        [XurrentField("title")]
        public string? Title { get; internal set; }

        [XurrentField("translations")]
        internal PagedResponse<Translation>? TranslationsCollection { get; set; }
        /// <summary>
        /// Translations associated with this object.
        /// </summary>
        public ReadOnlyDataCollection<Translation>? Translations { get => TranslationsCollection?.Data is null ? null : new ReadOnlyDataCollection<Translation>(TranslationsCollection.Data); }

        /// <summary>
        /// The date and time of the last update of the record. If the record has no updates it contains the <c>createdAt</c> value.
        /// </summary>
        [XurrentField("updatedAt")]
        public DateTime? UpdatedAt { get; internal set; }

        /// <summary>
        /// The link target of the logo on the sign-in page.
        /// </summary>
        [XurrentField("websiteUrl")]
        public Uri? WebsiteUrl { get; internal set; }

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
            if (data is AccountDesign accountDesign)
            {
                TranslationsCollection?.Data?.AddRange(accountDesign.Translations);
            }
        }

        /// <summary>
        /// <br>Returns an enumerable collection of <see cref="ExecutionPageInfo"/> objects describing the pagination state for this item and its children at the specified depth.</br>
        /// <br>This is used to track paging information when working with nested or related data collections.</br>
        /// </summary>
        /// <param name="depth">The maximum recursion depth for retrieving page information.</param>
        IEnumerable<ExecutionPageInfo> IDataItem.GetPageInfo(int depth)
        {
            if (TranslationsCollection is not null)
                foreach (ExecutionPageInfo pageInfo in TranslationsCollection.GetPageInfo("translations", depth))
                    yield return pageInfo;
        }
    }
}
