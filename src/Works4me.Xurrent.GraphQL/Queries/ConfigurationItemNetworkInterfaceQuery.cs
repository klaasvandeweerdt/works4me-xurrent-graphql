using System;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="ConfigurationItemNetworkInterface"/> query class.
    /// </summary>
    public class ConfigurationItemNetworkInterfaceQuery : Query<ConfigurationItemNetworkInterface, ConfigurationItemNetworkInterfaceQuery, DefaultView, ConfigurationItemNetworkInterfaceField, DefaultFilterField, DefaultOrderField>
    {
        /// <summary>
        /// Initialize a new <see cref="ConfigurationItemNetworkInterfaceQuery"/> instance.
        /// </summary>
        public ConfigurationItemNetworkInterfaceQuery() : base(string.Empty, true)
        {
        }

        /// <summary>
        /// The configuration item that hosts this interface.
        /// </summary>
        /// <param name="query">The ci query.</param>
        /// <returns>The same <see cref="ConfigurationItemNetworkInterfaceQuery"/>, updated to include the "Ci" sub-query.</returns>
        public ConfigurationItemNetworkInterfaceQuery SelectCi(ConfigurationItemQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("ci", query, false);
        }

        /// <summary>
        /// Links where this interface is the remote endpoint.
        /// </summary>
        /// <param name="query">The inbound links query.</param>
        /// <returns>The same <see cref="ConfigurationItemNetworkInterfaceQuery"/>, updated to include the "InboundLinks" sub-query.</returns>
        public ConfigurationItemNetworkInterfaceQuery SelectInboundLinks(ConfigurationItemNetworkInterfaceLinkQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("inboundLinks", query, true);
        }

        /// <summary>
        /// The category classifying the kind of interface (Ethernet, loopback, etc.).
        /// </summary>
        /// <param name="query">The interface category query.</param>
        /// <returns>The same <see cref="ConfigurationItemNetworkInterfaceQuery"/>, updated to include the "InterfaceCategory" sub-query.</returns>
        public ConfigurationItemNetworkInterfaceQuery SelectInterfaceCategory(ConfigurationItemNetworkInterfaceCategoryQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("interfaceCategory", query, false);
        }

        /// <summary>
        /// Links where this interface is the local endpoint.
        /// </summary>
        /// <param name="query">The outbound links query.</param>
        /// <returns>The same <see cref="ConfigurationItemNetworkInterfaceQuery"/>, updated to include the "OutboundLinks" sub-query.</returns>
        public ConfigurationItemNetworkInterfaceQuery SelectOutboundLinks(ConfigurationItemNetworkInterfaceLinkQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("outboundLinks", query, true);
        }
    }
}
