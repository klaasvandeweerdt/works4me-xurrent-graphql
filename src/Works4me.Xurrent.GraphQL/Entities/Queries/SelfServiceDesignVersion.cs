using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Works4me.Xurrent.GraphQL.Attributes;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/selfservicedesignversion/">SelfServiceDesignVersion</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    [XurrentEntity("SelfServiceDesignVersion")]
    public sealed class SelfServiceDesignVersion : IDataItem
    {
        /// <summary>
        /// The accent color in dark mode.
        /// </summary>
        [XurrentField("accentColorDark")]
        public string? AccentColorDark { get; internal set; }

        /// <summary>
        /// The accent color in light mode.
        /// </summary>
        [XurrentField("accentColorLight")]
        public string? AccentColorLight { get; internal set; }

        /// <summary>
        /// The accessibility color in dark mode.
        /// </summary>
        [XurrentField("accessibilityColorDark")]
        public string? AccessibilityColorDark { get; internal set; }

        /// <summary>
        /// The accessibility color in light mode.
        /// </summary>
        [XurrentField("accessibilityColorLight")]
        public string? AccessibilityColorLight { get; internal set; }

        /// <summary>
        /// The date and time at which this version was activated.
        /// </summary>
        [XurrentField("activatedAt")]
        public DateTime? ActivatedAt { get; internal set; }

        /// <summary>
        /// The person who activated this version.
        /// </summary>
        [XurrentField("activatedBy")]
        public Person? ActivatedBy { get; internal set; }

        /// <summary>
        /// The background color in dark mode.
        /// </summary>
        [XurrentField("backgroundDark")]
        public string? BackgroundDark { get; internal set; }

        /// <summary>
        /// The background color in light mode.
        /// </summary>
        [XurrentField("backgroundLight")]
        public string? BackgroundLight { get; internal set; }

        /// <summary>
        /// The button color in dark mode.
        /// </summary>
        [XurrentField("buttonColorDark")]
        public string? ButtonColorDark { get; internal set; }

        /// <summary>
        /// The button color in light mode.
        /// </summary>
        [XurrentField("buttonColorLight")]
        public string? ButtonColorLight { get; internal set; }

        /// <summary>
        /// The button text color in dark mode.
        /// </summary>
        [XurrentField("buttonTextColorDark")]
        public string? ButtonTextColorDark { get; internal set; }

        /// <summary>
        /// The button text color in light mode.
        /// </summary>
        [XurrentField("buttonTextColorLight")]
        public string? ButtonTextColorLight { get; internal set; }

        /// <summary>
        /// The date and time at which this version was created.
        /// </summary>
        [XurrentField("createdAt")]
        public DateTime? CreatedAt { get; internal set; }

        /// <summary>
        /// The CSS stylesheet.
        /// </summary>
        [XurrentField("css")]
        public string? Css { get; internal set; }

        /// <summary>
        /// The font family.
        /// </summary>
        [XurrentField("font")]
        public string? Font { get; internal set; }

        /// <summary>
        /// The CSS that loads the fonts, such as <c>@font-face</c> rules.
        /// </summary>
        [XurrentField("fonts")]
        public string? Fonts { get; internal set; }

        /// <summary>
        /// The HTML, a Liquid template.
        /// </summary>
        [XurrentField("html")]
        public string? Html { get; internal set; }

        /// <summary>
        /// The identifier of the version. It tells the versions apart, but the <c>node</c> query cannot look it up. Empty for the default version of a design that has no versions yet.
        /// </summary>
        [XurrentField("id", IsDefaultQueryProperty = true)]
        public string Id { get; internal set; } = string.Empty;

        /// <summary>
        /// Whether Self Service shows the support chat.
        /// </summary>
        [XurrentField("showSupportChat")]
        public bool? ShowSupportChat { get; internal set; }

        /// <summary>
        /// Indicates the location in the life-cycle.
        /// </summary>
        [XurrentField("status")]
        public SelfServiceDesignVersionStatus? Status { get; internal set; }

        /// <summary>
        /// Whether the support chat shows the custom disclaimer instead of the default disclaimer.
        /// </summary>
        [XurrentField("supportChatDisclaimerCustom")]
        public bool? SupportChatDisclaimerCustom { get; internal set; }

        /// <summary>
        /// The custom disclaimer of the support chat.
        /// </summary>
        [XurrentField("supportChatDisclaimerMessage")]
        public string? SupportChatDisclaimerMessage { get; internal set; }

        /// <summary>
        /// Whether the support chat shows a disclaimer below its message field.
        /// </summary>
        [XurrentField("supportChatShowDisclaimer")]
        public bool? SupportChatShowDisclaimer { get; internal set; }

        /// <summary>
        /// The title of the support chat.
        /// </summary>
        [XurrentField("supportChatTitle")]
        public string? SupportChatTitle { get; internal set; }

        /// <summary>
        /// The welcome message of the support chat.
        /// </summary>
        [XurrentField("supportChatWelcomeMessage")]
        public string? SupportChatWelcomeMessage { get; internal set; }

        /// <summary>
        /// The date and time of the last update of this version.
        /// </summary>
        [XurrentField("updatedAt")]
        public DateTime? UpdatedAt { get; internal set; }

        /// <summary>
        /// The version number (1..) of this version.
        /// </summary>
        [XurrentField("versionNr")]
        public long? VersionNr { get; internal set; }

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
        }

        /// <summary>
        /// <br>Returns an enumerable collection of <see cref="ExecutionPageInfo"/> objects describing the pagination state for this item and its children at the specified depth.</br>
        /// <br>This is used to track paging information when working with nested or related data collections.</br>
        /// </summary>
        /// <param name="depth">The maximum recursion depth for retrieving page information.</param>
        IEnumerable<ExecutionPageInfo> IDataItem.GetPageInfo(int depth)
        {
            return Enumerable.Empty<ExecutionPageInfo>();
        }
    }
}
