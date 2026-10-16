using System;
using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="ConfigurationItem">ConfigurationItem</see> fields.
    /// </summary>
    public enum ConfigurationItemField
    {
        /// <summary>
        /// The account field.
        /// </summary>
        [XurrentEnum("account")]
        Account,

        /// <summary>
        /// The alternate names field.
        /// </summary>
        [XurrentEnum("alternateNames")]
        AlternateNames,

        /// <summary>
        /// The asset id field.
        /// </summary>
        [XurrentEnum("assetID")]
        AssetID,

        /// <summary>
        /// The created at field.
        /// </summary>
        [XurrentEnum("createdAt")]
        CreatedAt,

        /// <summary>
        /// The custom fields field.
        /// </summary>
        [XurrentEnum("customFields")]
        CustomFields,

        /// <summary>
        /// The end of support date field.
        /// </summary>
        [XurrentEnum("endOfSupportDate")]
        EndOfSupportDate,

        /// <summary>
        /// The financial owner field.
        /// </summary>
        [XurrentEnum("financialOwner")]
        FinancialOwner,

        /// <summary>
        /// The id field.
        /// </summary>
        [XurrentEnum("id")]
        Id,

        /// <summary>
        /// The in use since field.
        /// </summary>
        [XurrentEnum("inUseSince")]
        InUseSince,

        /// <summary>
        /// The label field.
        /// </summary>
        [XurrentEnum("label")]
        Label,

        /// <summary>
        /// The last seen at field.
        /// </summary>
        [XurrentEnum("lastSeenAt")]
        LastSeenAt,

        /// <summary>
        /// The license expiry date field.
        /// </summary>
        [XurrentEnum("licenseExpiryDate")]
        LicenseExpiryDate,

        /// <summary>
        /// The license type field.
        /// </summary>
        [XurrentEnum("licenseType")]
        LicenseType,

        /// <summary>
        /// The life cycle state field.
        /// </summary>
        [XurrentEnum("lifeCycleState")]
        LifeCycleState,

        /// <summary>
        /// The location field.
        /// </summary>
        [XurrentEnum("location")]
        Location,

        /// <summary>
        /// The location hint field.
        /// </summary>
        [XurrentEnum("locationHint")]
        LocationHint,

        /// <summary>
        /// The name field.
        /// </summary>
        [XurrentEnum("name")]
        Name,

        /// <summary>
        /// The nr of cores field.
        /// </summary>
        [XurrentEnum("nrOfCores")]
        NrOfCores,

        /// <summary>
        /// The nr of licenses field.
        /// </summary>
        [XurrentEnum("nrOfLicenses")]
        NrOfLicenses,

        /// <summary>
        /// The nr of processors field.
        /// </summary>
        [XurrentEnum("nrOfProcessors")]
        NrOfProcessors,

        /// <summary>
        /// The operating system field.
        /// </summary>
        [XurrentEnum("operatingSystem")]
        OperatingSystem,

        /// <summary>
        /// The picture uri field.
        /// </summary>
        [XurrentEnum("pictureUri")]
        PictureUri,

        /// <summary>
        /// The product field.
        /// </summary>
        [XurrentEnum("product")]
        Product,

        /// <summary>
        /// The ram amount field.
        /// </summary>
        [XurrentEnum("ramAmount")]
        [Obsolete("Use `ramBytes` instead.")]
        RamAmount,

        /// <summary>
        /// The ram bytes field.
        /// </summary>
        [XurrentEnum("ramBytes")]
        RamBytes,

        /// <summary>
        /// The recurrence field.
        /// </summary>
        [XurrentEnum("recurrence")]
        Recurrence,

        /// <summary>
        /// The remarks field.
        /// </summary>
        [XurrentEnum("remarks")]
        Remarks,

        /// <summary>
        /// The rule set field.
        /// </summary>
        [XurrentEnum("ruleSet")]
        RuleSet,

        /// <summary>
        /// The serial nr field.
        /// </summary>
        [XurrentEnum("serialNr")]
        SerialNr,

        /// <summary>
        /// The service field.
        /// </summary>
        [XurrentEnum("service")]
        Service,

        /// <summary>
        /// The site field.
        /// </summary>
        [XurrentEnum("site")]
        Site,

        /// <summary>
        /// The site license field.
        /// </summary>
        [XurrentEnum("siteLicense")]
        SiteLicense,

        /// <summary>
        /// The source field.
        /// </summary>
        [XurrentEnum("source")]
        Source,

        /// <summary>
        /// The source id field.
        /// </summary>
        [XurrentEnum("sourceID")]
        SourceID,

        /// <summary>
        /// The status field.
        /// </summary>
        [XurrentEnum("status")]
        Status,

        /// <summary>
        /// The supplier field.
        /// </summary>
        [XurrentEnum("supplier")]
        Supplier,

        /// <summary>
        /// The support account field.
        /// </summary>
        [XurrentEnum("supportAccount")]
        SupportAccount,

        /// <summary>
        /// The support team field.
        /// </summary>
        [XurrentEnum("supportTeam")]
        SupportTeam,

        /// <summary>
        /// The system id field.
        /// </summary>
        [XurrentEnum("systemID")]
        SystemID,

        /// <summary>
        /// The temporary license field.
        /// </summary>
        [XurrentEnum("temporaryLicense")]
        TemporaryLicense,

        /// <summary>
        /// The updated at field.
        /// </summary>
        [XurrentEnum("updatedAt")]
        UpdatedAt,

        /// <summary>
        /// The warranty expiry date field.
        /// </summary>
        [XurrentEnum("warrantyExpiryDate")]
        WarrantyExpiryDate,

        /// <summary>
        /// The workflow manager field.
        /// </summary>
        [XurrentEnum("workflowManager")]
        WorkflowManager,

        /// <summary>
        /// The workflow template field.
        /// </summary>
        [XurrentEnum("workflowTemplate")]
        WorkflowTemplate
    }
}
