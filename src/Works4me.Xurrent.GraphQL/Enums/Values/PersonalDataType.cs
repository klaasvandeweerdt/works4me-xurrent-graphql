using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The personal data type values.
    /// </summary>
    public enum PersonalDataType
    {
        /// <summary>
        /// Bank account number iban.
        /// </summary>
        [XurrentEnum("iban")]
        Iban,

        /// <summary>
        /// National id number.
        /// </summary>
        [XurrentEnum("national_id")]
        NationalId,

        /// <summary>
        /// Payment card number.
        /// </summary>
        [XurrentEnum("payment_card")]
        PaymentCard
    }
}
