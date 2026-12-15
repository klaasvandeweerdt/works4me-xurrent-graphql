using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Builders
{
    /// <summary>
    /// Extends v1's generated connection traversal to include selected single-object relationships.
    /// </summary>
    internal static class SingleObjectPagination
    {
        private static readonly ConcurrentDictionary<Type, List<(string Name, PropertyInfo Property)>> _relationships = new();

        /// <summary>
        /// Gets the continuation paths from an item and its single-object relationships.
        /// </summary>
        /// <param name="item">The current response item.</param>
        /// <param name="depth">The position of its fields in the response path.</param>
        /// <returns>Continuation records for the selected connections.</returns>
        public static IEnumerable<ExecutionPageInfo> GetPageInfo(IDataItem item, int depth)
        {
            foreach (ExecutionPageInfo page in item.GetPageInfo(depth))
                yield return page;

            foreach ((string name, PropertyInfo property) in _relationships.GetOrAdd(item.GetType(), FindRelationships))
            {
                if (property.GetValue(item) is not IDataItem child)
                    continue;

                foreach (ExecutionPageInfo page in GetPageInfo(child, depth + 1))
                    yield return page.Prepend(name, child);
            }
        }

        /// <summary>
        /// Finds the serialized single-object relationships for a v1 entity type.
        /// </summary>
        /// <param name="type">The concrete response type.</param>
        /// <returns>The properties and their GraphQL field names.</returns>
        private static List<(string Name, PropertyInfo Property)> FindRelationships(Type type)
        {
            List<(string Name, PropertyInfo Property)> relationships = new();
            foreach (PropertyInfo property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (typeof(IDataItem).IsAssignableFrom(property.PropertyType)
                    && property.GetCustomAttribute<XurrentFieldAttribute>()?.FieldName is string name)
                    relationships.Add((name, property));
            }

            return relationships;
        }
    }
}
