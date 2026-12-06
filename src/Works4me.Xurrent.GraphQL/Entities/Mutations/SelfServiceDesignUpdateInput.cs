using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/selfservicedesignupdateinput/">SelfServiceDesignUpdateInput</see> in Xurrent.
    /// </summary>
    public sealed class SelfServiceDesignUpdateInput : PropertyChangeSet
    {
        private string? _clientMutationId;
        private bool? _activate;
        private string? _html;
        private string? _css;
        private string? _fonts;
        private string? _font;
        private string? _backgroundLight;
        private string? _backgroundDark;
        private string? _buttonColorLight;
        private string? _buttonColorDark;
        private string? _buttonTextColorLight;
        private string? _buttonTextColorDark;
        private string? _accentColorLight;
        private string? _accentColorDark;
        private string? _accessibilityColorLight;
        private string? _accessibilityColorDark;
        private bool? _showSupportChat;
        private string? _supportChatTitle;
        private string? _supportChatWelcomeMessage;
        private bool? _supportChatShowDisclaimer;
        private bool? _supportChatDisclaimerCustom;
        private string? _supportChatDisclaimerMessage;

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
        /// Set to <c>true</c> to promote the Prepared Version to the Active Version. If there was an Active Version, it will be Archived.
        /// </summary>
        [XurrentField("activate")]
        public bool? Activate
        {
            get => _activate;
            set => _activate = Set("activate", value);
        }

        /// <summary>
        /// Sets the HTML of the Prepared Version. This is a Liquid template that must contain the <c>&lt;self-service-header&gt;</c> and <c>&lt;self-service-homepage&gt;</c> top-level elements.
        /// </summary>
        [XurrentField("html")]
        public string? Html
        {
            get => _html;
            set => _html = Set("html", value);
        }

        /// <summary>
        /// Sets the CSS stylesheet of the Prepared Version.
        /// </summary>
        [XurrentField("css")]
        public string? Css
        {
            get => _css;
            set => _css = Set("css", value);
        }

        /// <summary>
        /// Sets the CSS that loads the fonts of the Prepared Version, such as <c>@font-face</c> rules.
        /// </summary>
        [XurrentField("fonts")]
        public string? Fonts
        {
            get => _fonts;
            set => _fonts = Set("fonts", value);
        }

        /// <summary>
        /// Sets the font family of the Prepared Version.
        /// </summary>
        [XurrentField("font")]
        public string? Font
        {
            get => _font;
            set => _font = Set("font", value);
        }

        /// <summary>
        /// Sets the background color in light mode of the Prepared Version.
        /// </summary>
        [XurrentField("backgroundLight")]
        public string? BackgroundLight
        {
            get => _backgroundLight;
            set => _backgroundLight = Set("backgroundLight", value);
        }

        /// <summary>
        /// Sets the background color in dark mode of the Prepared Version.
        /// </summary>
        [XurrentField("backgroundDark")]
        public string? BackgroundDark
        {
            get => _backgroundDark;
            set => _backgroundDark = Set("backgroundDark", value);
        }

        /// <summary>
        /// Sets the button color in light mode of the Prepared Version.
        /// </summary>
        [XurrentField("buttonColorLight")]
        public string? ButtonColorLight
        {
            get => _buttonColorLight;
            set => _buttonColorLight = Set("buttonColorLight", value);
        }

        /// <summary>
        /// Sets the button color in dark mode of the Prepared Version.
        /// </summary>
        [XurrentField("buttonColorDark")]
        public string? ButtonColorDark
        {
            get => _buttonColorDark;
            set => _buttonColorDark = Set("buttonColorDark", value);
        }

        /// <summary>
        /// Sets the button text color in light mode of the Prepared Version.
        /// </summary>
        [XurrentField("buttonTextColorLight")]
        public string? ButtonTextColorLight
        {
            get => _buttonTextColorLight;
            set => _buttonTextColorLight = Set("buttonTextColorLight", value);
        }

        /// <summary>
        /// Sets the button text color in dark mode of the Prepared Version.
        /// </summary>
        [XurrentField("buttonTextColorDark")]
        public string? ButtonTextColorDark
        {
            get => _buttonTextColorDark;
            set => _buttonTextColorDark = Set("buttonTextColorDark", value);
        }

        /// <summary>
        /// Sets the accent color in light mode of the Prepared Version.
        /// </summary>
        [XurrentField("accentColorLight")]
        public string? AccentColorLight
        {
            get => _accentColorLight;
            set => _accentColorLight = Set("accentColorLight", value);
        }

        /// <summary>
        /// Sets the accent color in dark mode of the Prepared Version.
        /// </summary>
        [XurrentField("accentColorDark")]
        public string? AccentColorDark
        {
            get => _accentColorDark;
            set => _accentColorDark = Set("accentColorDark", value);
        }

        /// <summary>
        /// Sets the accessibility color in light mode of the Prepared Version.
        /// </summary>
        [XurrentField("accessibilityColorLight")]
        public string? AccessibilityColorLight
        {
            get => _accessibilityColorLight;
            set => _accessibilityColorLight = Set("accessibilityColorLight", value);
        }

        /// <summary>
        /// Sets the accessibility color in dark mode of the Prepared Version.
        /// </summary>
        [XurrentField("accessibilityColorDark")]
        public string? AccessibilityColorDark
        {
            get => _accessibilityColorDark;
            set => _accessibilityColorDark = Set("accessibilityColorDark", value);
        }

        /// <summary>
        /// Sets whether the Prepared Version shows the support chat.
        /// </summary>
        [XurrentField("showSupportChat")]
        public bool? ShowSupportChat
        {
            get => _showSupportChat;
            set => _showSupportChat = Set("showSupportChat", value);
        }

        /// <summary>
        /// Sets the title of the support chat of the Prepared Version.
        /// </summary>
        [XurrentField("supportChatTitle")]
        public string? SupportChatTitle
        {
            get => _supportChatTitle;
            set => _supportChatTitle = Set("supportChatTitle", value);
        }

        /// <summary>
        /// Sets the welcome message of the support chat of the Prepared Version. <c>{{first_name}}</c> is replaced by the first name of the person who opens the chat, and <c>{{last_name}}</c> by their last name.
        /// </summary>
        [XurrentField("supportChatWelcomeMessage")]
        public string? SupportChatWelcomeMessage
        {
            get => _supportChatWelcomeMessage;
            set => _supportChatWelcomeMessage = Set("supportChatWelcomeMessage", value);
        }

        /// <summary>
        /// Sets whether the support chat of the Prepared Version shows a disclaimer below its message field.
        /// </summary>
        [XurrentField("supportChatShowDisclaimer")]
        public bool? SupportChatShowDisclaimer
        {
            get => _supportChatShowDisclaimer;
            set => _supportChatShowDisclaimer = Set("supportChatShowDisclaimer", value);
        }

        /// <summary>
        /// Set to <c>true</c> to show <c>supportChatDisclaimerMessage</c> as the disclaimer, instead of the default disclaimer.
        /// </summary>
        [XurrentField("supportChatDisclaimerCustom")]
        public bool? SupportChatDisclaimerCustom
        {
            get => _supportChatDisclaimerCustom;
            set => _supportChatDisclaimerCustom = Set("supportChatDisclaimerCustom", value);
        }

        /// <summary>
        /// Sets the custom disclaimer of the support chat of the Prepared Version, at most 180 characters. It is required when both <c>supportChatShowDisclaimer</c> and <c>supportChatDisclaimerCustom</c> are <c>true</c>.
        /// </summary>
        [XurrentField("supportChatDisclaimerMessage")]
        public string? SupportChatDisclaimerMessage
        {
            get => _supportChatDisclaimerMessage;
            set => _supportChatDisclaimerMessage = Set("supportChatDisclaimerMessage", value);
        }
    }
}
