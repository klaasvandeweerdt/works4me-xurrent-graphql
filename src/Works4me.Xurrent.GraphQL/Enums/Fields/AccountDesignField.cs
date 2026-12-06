using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="AccountDesign">AccountDesign</see> fields.
    /// </summary>
    public enum AccountDesignField
    {
        /// <summary>
        /// The account field.
        /// </summary>
        [XurrentEnum("account")]
        Account,

        /// <summary>
        /// The color palette field.
        /// </summary>
        [XurrentEnum("colorPalette")]
        ColorPalette,

        /// <summary>
        /// The created at field.
        /// </summary>
        [XurrentEnum("createdAt")]
        CreatedAt,

        /// <summary>
        /// The description field.
        /// </summary>
        [XurrentEnum("description")]
        Description,

        /// <summary>
        /// The favicon uri field.
        /// </summary>
        [XurrentEnum("faviconUri")]
        FaviconUri,

        /// <summary>
        /// The id field.
        /// </summary>
        [XurrentEnum("id")]
        Id,

        /// <summary>
        /// The logo uri field.
        /// </summary>
        [XurrentEnum("logoUri")]
        LogoUri,

        /// <summary>
        /// The picture uri field.
        /// </summary>
        [XurrentEnum("pictureUri")]
        PictureUri,

        /// <summary>
        /// The sign in background color field.
        /// </summary>
        [XurrentEnum("signInBackgroundColor")]
        SignInBackgroundColor,

        /// <summary>
        /// The sign in button color field.
        /// </summary>
        [XurrentEnum("signInButtonColor")]
        SignInButtonColor,

        /// <summary>
        /// The sign in button text color field.
        /// </summary>
        [XurrentEnum("signInButtonTextColor")]
        SignInButtonTextColor,

        /// <summary>
        /// The sign in footer text color field.
        /// </summary>
        [XurrentEnum("signInFooterTextColor")]
        SignInFooterTextColor,

        /// <summary>
        /// The title field.
        /// </summary>
        [XurrentEnum("title")]
        Title,

        /// <summary>
        /// The updated at field.
        /// </summary>
        [XurrentEnum("updatedAt")]
        UpdatedAt,

        /// <summary>
        /// The website url field.
        /// </summary>
        [XurrentEnum("websiteUrl")]
        WebsiteUrl
    }
}
