using System;
using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent an <see href="https://developer.xurrent.com/graphql/object/accountdesignupdateinput/">AccountDesignUpdateInput</see> in Xurrent.
    /// </summary>
    public sealed class AccountDesignUpdateInput : PropertyChangeSet
    {
        private string? _clientMutationId;
        private Uri? _pictureUri;
        private string? _colorPaletteId;
        private string? _description;
        private Uri? _faviconUri;
        private Uri? _logoUri;
        private string? _signInBackgroundColor;
        private string? _signInButtonColor;
        private string? _signInButtonTextColor;
        private string? _signInFooterTextColor;
        private string? _title;
        private Uri? _websiteUrl;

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
        /// The hyperlink to the image file for the record. This may be a <a href="https://developer.mozilla.org/en-US/docs/Web/URI/Reference/Schemes/data">'data URL'</a>, allowing the image to be supplied directly without requiring a separate upload first.
        /// </summary>
        [XurrentField("pictureUri")]
        public Uri? PictureUri
        {
            get => _pictureUri;
            set => _pictureUri = Set("pictureUri", value);
        }

        /// <summary>
        /// Identifier of the color palette that the reports and dashboards of the account use, unless a dashboard selects a color palette of its own.
        /// </summary>
        [XurrentField("colorPaletteId")]
        public string? ColorPaletteId
        {
            get => _colorPaletteId;
            set => _colorPaletteId = Set("colorPaletteId", value);
        }

        /// <summary>
        /// The description that is displayed when this account can be selected for a new request.
        /// </summary>
        [XurrentField("description")]
        public string? Description
        {
            get => _description;
            set => _description = Set("description", value);
        }

        /// <summary>
        /// The hyperlink to the image file for the favicon of the account. This may be a <a href="https://developer.mozilla.org/en-US/docs/Web/URI/Reference/Schemes/data">'data URL'</a>.
        /// </summary>
        [XurrentField("faviconUri")]
        public Uri? FaviconUri
        {
            get => _faviconUri;
            set => _faviconUri = Set("faviconUri", value);
        }

        /// <summary>
        /// The hyperlink to the image file for the logo of the account. This may be a <a href="https://developer.mozilla.org/en-US/docs/Web/URI/Reference/Schemes/data">'data URL'</a>.
        /// </summary>
        [XurrentField("logoUri")]
        public Uri? LogoUri
        {
            get => _logoUri;
            set => _logoUri = Set("logoUri", value);
        }

        /// <summary>
        /// Background color of the sign-in page, as a hex color such as <c>#7800d3</c>. Applied only on domains the account owns.
        /// </summary>
        [XurrentField("signInBackgroundColor")]
        public string? SignInBackgroundColor
        {
            get => _signInBackgroundColor;
            set => _signInBackgroundColor = Set("signInBackgroundColor", value);
        }

        /// <summary>
        /// Button color of the sign-in page, as a hex color. Applied only on domains the account owns.
        /// </summary>
        [XurrentField("signInButtonColor")]
        public string? SignInButtonColor
        {
            get => _signInButtonColor;
            set => _signInButtonColor = Set("signInButtonColor", value);
        }

        /// <summary>
        /// Button text color of the sign-in page, as a hex color. Applied only on domains the account owns.
        /// </summary>
        [XurrentField("signInButtonTextColor")]
        public string? SignInButtonTextColor
        {
            get => _signInButtonTextColor;
            set => _signInButtonTextColor = Set("signInButtonTextColor", value);
        }

        /// <summary>
        /// Footer text color of the sign-in page, as a hex color. Applied only on domains the account owns.
        /// </summary>
        [XurrentField("signInFooterTextColor")]
        public string? SignInFooterTextColor
        {
            get => _signInFooterTextColor;
            set => _signInFooterTextColor = Set("signInFooterTextColor", value);
        }

        /// <summary>
        /// The title that is displayed when this account can be selected for a new request.
        /// </summary>
        [XurrentField("title")]
        public string? Title
        {
            get => _title;
            set => _title = Set("title", value);
        }

        /// <summary>
        /// The link target of the logo on the sign-in page.
        /// </summary>
        [XurrentField("websiteUrl")]
        public Uri? WebsiteUrl
        {
            get => _websiteUrl;
            set => _websiteUrl = Set("websiteUrl", value);
        }
    }
}
