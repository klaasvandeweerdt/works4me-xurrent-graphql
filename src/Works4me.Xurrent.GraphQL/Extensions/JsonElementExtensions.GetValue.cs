using System;
using System.Globalization;
using System.Text.Json;

namespace Works4me.Xurrent.GraphQL.Extensions
{
    public static partial class JsonElementExtensions
    {
        /// <summary>
        /// Gets the value of the specified type from a <see cref="JsonElement"/>, supporting nulls and nullable value types.
        /// </summary>
        public static T? GetValue<T>(this JsonElement? element)
        {
            if (element is null || element.Value.ValueKind == JsonValueKind.Null || element.Value.ValueKind == JsonValueKind.Undefined)
                return default;

            Type type = typeof(T);
            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;

            return (T?)element.Value.GetValue(underlyingType);
        }

        /// <summary>
        /// Gets the value of the specified <paramref name="type"/> from a <see cref="JsonElement"/>.<br />
        /// Handles primitive types, strings, enums, arrays, objects, and date/time types mirrored by <c>ToJsonElement</c>.<br />
        /// Returns <c>null</c> if the JSON value is null or undefined.
        /// </summary>
        /// <param name="element">The <see cref="JsonElement"/> to extract the value from.</param>
        /// <param name="type">The target <see cref="Type"/> to convert to.</param>
        /// <returns>An object of the specified <paramref name="type"/>, or <c>null</c> if the JSON value is null or undefined.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the specified <paramref name="type"/> is not supported or the JSON string cannot be converted to a character.</exception>
        private static object? GetValue(this JsonElement element, Type type)
        {
            if (element.ValueKind == JsonValueKind.Null || element.ValueKind == JsonValueKind.Undefined)
                return null;

            if (type == typeof(string))
                return element.GetString();

            if (type == typeof(char))
            {
                string? value = element.GetString();

                if (value is null || value.Length != 1)
                    throw new InvalidOperationException("Cannot convert a JSON string to char unless it contains exactly one character.");

                return value[0];
            }

            if (type == typeof(int))
                return element.GetInt32();

            if (type == typeof(long))
                return element.GetInt64();

            if (type == typeof(short))
                return element.GetInt16();

            if (type == typeof(sbyte))
                return element.GetSByte();

            if (type == typeof(byte))
                return element.GetByte();

            if (type == typeof(uint))
                return element.GetUInt32();

            if (type == typeof(ulong))
                return element.GetUInt64();

            if (type == typeof(ushort))
                return element.GetUInt16();

            if (type == typeof(double))
                return element.GetDouble();

            if (type == typeof(float))
                return element.GetSingle();

            if (type == typeof(decimal))
                return element.GetDecimal();

            if (type == typeof(bool))
                return element.GetBoolean();

            if (type == typeof(DateTime))
                return DateTime.Parse(element.GetString()!, CultureInfo.InvariantCulture);

            if (type == typeof(DateTimeOffset))
                return DateTimeOffset.Parse(element.GetString()!, CultureInfo.InvariantCulture);

#if NET6_0_OR_GREATER
            if (type == typeof(DateOnly))
                return DateOnly.Parse(element.GetString()!, CultureInfo.InvariantCulture);

            if (type == typeof(TimeOnly))
                return TimeOnly.Parse(element.GetString()!, CultureInfo.InvariantCulture);
#endif

            if (type.IsEnum || type.IsArray || !type.IsPrimitive)
                return element.Deserialize(type);

            throw new InvalidOperationException($"GetValue<{type.Name}> is not supported for this JsonElement.");
        }
    }
}