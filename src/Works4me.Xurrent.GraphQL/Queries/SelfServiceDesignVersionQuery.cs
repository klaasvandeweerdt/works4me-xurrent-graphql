using System;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The <see cref="SelfServiceDesignVersion"/> query class.
    /// </summary>
    public class SelfServiceDesignVersionQuery : Query<SelfServiceDesignVersion, SelfServiceDesignVersionQuery, DefaultView, SelfServiceDesignVersionField, DefaultFilterField, DefaultOrderField>
    {
        /// <summary>
        /// Initialize a new <see cref="SelfServiceDesignVersionQuery"/> instance.
        /// </summary>
        public SelfServiceDesignVersionQuery() : base(string.Empty, false)
        {
        }

        /// <summary>
        /// The person who activated this version.
        /// </summary>
        /// <param name="query">The activated by query.</param>
        /// <returns>The same <see cref="SelfServiceDesignVersionQuery"/>, updated to include the "ActivatedBy" sub-query.</returns>
        public SelfServiceDesignVersionQuery SelectActivatedBy(PersonQuery query)
        {
            if (query is null)
                throw new ArgumentNullException(nameof(query));

            return Select("activatedBy", query, false);
        }
    }
}
