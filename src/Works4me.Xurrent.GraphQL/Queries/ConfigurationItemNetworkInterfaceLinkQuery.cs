using System;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="ConfigurationItemNetworkInterfaceLink"/> query class.
    /// </summary>
    public class ConfigurationItemNetworkInterfaceLinkQuery : Query<ConfigurationItemNetworkInterfaceLink, ConfigurationItemNetworkInterfaceLinkQuery, DefaultView, ConfigurationItemNetworkInterfaceLinkField, DefaultFilterField, DefaultOrderField>
    {
        /// <summary>
        /// Initialize a new <see cref="ConfigurationItemNetworkInterfaceLinkQuery"/> instance.
        /// </summary>
        public ConfigurationItemNetworkInterfaceLinkQuery() : base(string.Empty, true)
        {
        }

        /// <summary>
        /// The configuration item hosting the local endpoint of the link.
        /// </summary>
        /// <param name="query">The ci query.</param>
        /// <returns>The same <see cref="ConfigurationItemNetworkInterfaceLinkQuery"/>, updated to include the "Ci" sub-query.</returns>
        public ConfigurationItemNetworkInterfaceLinkQuery SelectCi(ConfigurationItemQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("ci", query, false);
        }

        /// <summary>
        /// The local endpoint of the link.
        /// </summary>
        /// <param name="query">The local interface query.</param>
        /// <returns>The same <see cref="ConfigurationItemNetworkInterfaceLinkQuery"/>, updated to include the "LocalInterface" sub-query.</returns>
        public ConfigurationItemNetworkInterfaceLinkQuery SelectLocalInterface(ConfigurationItemNetworkInterfaceQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("localInterface", query, false);
        }

        /// <summary>
        /// The remote endpoint of the link. May be on a configuration item in another account, or absent while the neighbor has not been resolved to a known interface.
        /// </summary>
        /// <param name="query">The remote interface query.</param>
        /// <returns>The same <see cref="ConfigurationItemNetworkInterfaceLinkQuery"/>, updated to include the "RemoteInterface" sub-query.</returns>
        public ConfigurationItemNetworkInterfaceLinkQuery SelectRemoteInterface(ConfigurationItemNetworkInterfaceQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("remoteInterface", query, false);
        }
    }
}
