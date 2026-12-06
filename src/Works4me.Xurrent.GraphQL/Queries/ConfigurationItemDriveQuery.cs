using System;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="ConfigurationItemDrive"/> query class.
    /// </summary>
    public class ConfigurationItemDriveQuery : Query<ConfigurationItemDrive, ConfigurationItemDriveQuery, DefaultView, ConfigurationItemDriveField, DefaultFilterField, DefaultOrderField>
    {
        /// <summary>
        /// Initialize a new <see cref="ConfigurationItemDriveQuery"/> instance.
        /// </summary>
        public ConfigurationItemDriveQuery() : base(string.Empty, true)
        {
        }

        /// <summary>
        /// The configuration item that hosts this drive.
        /// </summary>
        /// <param name="query">The ci query.</param>
        /// <returns>The same <see cref="ConfigurationItemDriveQuery"/>, updated to include the "Ci" sub-query.</returns>
        public ConfigurationItemDriveQuery SelectCi(ConfigurationItemQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("ci", query, false);
        }
    }
}
