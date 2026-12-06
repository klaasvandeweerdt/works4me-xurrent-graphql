using System;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="ConfigurationItemNetworkInterfaceCategory"/> query class.
    /// </summary>
    public class ConfigurationItemNetworkInterfaceCategoryQuery : Query<ConfigurationItemNetworkInterfaceCategory, ConfigurationItemNetworkInterfaceCategoryQuery, DefaultView, ConfigurationItemNetworkInterfaceCategoryField, CiNetworkInterfaceCategoryFilterField, DefaultOrderField>
    {
        /// <summary>
        /// Initialize a new <see cref="ConfigurationItemNetworkInterfaceCategoryQuery"/> instance.
        /// </summary>
        public ConfigurationItemNetworkInterfaceCategoryQuery() : base("ciNetworkInterfaceCategories", true)
        {
        }

        /// <summary>
        /// The account this record belongs to.
        /// </summary>
        /// <param name="query">The account query.</param>
        /// <returns>The same <see cref="ConfigurationItemNetworkInterfaceCategoryQuery"/>, updated to include the "Account" sub-query.</returns>
        public ConfigurationItemNetworkInterfaceCategoryQuery SelectAccount(AccountQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("account", query, false);
        }
    }
}
