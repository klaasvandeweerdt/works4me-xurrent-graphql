using System;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="ConfigurationItemMemoryModule"/> query class.
    /// </summary>
    public class ConfigurationItemMemoryModuleQuery : Query<ConfigurationItemMemoryModule, ConfigurationItemMemoryModuleQuery, DefaultView, ConfigurationItemMemoryModuleField, DefaultFilterField, DefaultOrderField>
    {
        /// <summary>
        /// Initialize a new <see cref="ConfigurationItemMemoryModuleQuery"/> instance.
        /// </summary>
        public ConfigurationItemMemoryModuleQuery() : base(string.Empty, true)
        {
        }

        /// <summary>
        /// The configuration item that hosts this memory module.
        /// </summary>
        /// <param name="query">The ci query.</param>
        /// <returns>The same <see cref="ConfigurationItemMemoryModuleQuery"/>, updated to include the "Ci" sub-query.</returns>
        public ConfigurationItemMemoryModuleQuery SelectCi(ConfigurationItemQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("ci", query, false);
        }
    }
}
