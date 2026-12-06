using System;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="SelfServiceDesign"/> query class.
    /// </summary>
    public class SelfServiceDesignQuery : Query<SelfServiceDesign, SelfServiceDesignQuery, DefaultView, SelfServiceDesignField, DefaultFilterField, DefaultOrderField>
    {
        /// <summary>
        /// Initialize a new <see cref="SelfServiceDesignQuery"/> instance.
        /// </summary>
        public SelfServiceDesignQuery() : base("selfServiceDesign", false)
        {
        }

        /// <summary>
        /// The account this record belongs to.
        /// </summary>
        /// <param name="query">The account query.</param>
        /// <returns>The same <see cref="SelfServiceDesignQuery"/>, updated to include the "Account" sub-query.</returns>
        public SelfServiceDesignQuery SelectAccount(AccountQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("account", query, false);
        }

        /// <summary>
        /// The version of the design that Self Service shows.
        /// </summary>
        /// <param name="query">The active version query.</param>
        /// <returns>The same <see cref="SelfServiceDesignQuery"/>, updated to include the "ActiveVersion" sub-query.</returns>
        public SelfServiceDesignQuery SelectActiveVersion(SelfServiceDesignVersionQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("activeVersion", query, false);
        }

        /// <summary>
        /// The version of the design that is being prepared. Activate it to make it the Active Version.
        /// </summary>
        /// <param name="query">The prepared version query.</param>
        /// <returns>The same <see cref="SelfServiceDesignQuery"/>, updated to include the "PreparedVersion" sub-query.</returns>
        public SelfServiceDesignQuery SelectPreparedVersion(SelfServiceDesignVersionQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("preparedVersion", query, false);
        }

        /// <summary>
        /// Translations associated with this object.
        /// </summary>
        /// <param name="query">The translations query.</param>
        /// <returns>The same <see cref="SelfServiceDesignQuery"/>, updated to include the "Translations" sub-query.</returns>
        public SelfServiceDesignQuery SelectTranslations(TranslationQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("translations", query, true);
        }
    }
}
