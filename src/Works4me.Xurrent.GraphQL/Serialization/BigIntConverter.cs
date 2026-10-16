using System;
using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Works4me.Xurrent.GraphQL.Serialization
{
    /// <summary>
    /// Provides JSON serialization and deserialization for GraphQL BigInt values represented as strings.
    /// </summary>
    internal sealed class BigIntConverter : JsonConverter<BigInteger>
    {
        /// <summary>
        /// Reads a <see cref="BigInteger"/> value from a GraphQL BigInt string in JSON.
        /// </summary>
        /// <param name="reader">The <see cref="Utf8JsonReader"/> to read from.</param>
        /// <param name="typeToConvert">The type to convert (should be <see cref="BigInteger"/>).</param>
        /// <param name="options">The <see cref="JsonSerializerOptions"/> in use.</param>
        /// <returns>The deserialized <see cref="BigInteger"/> value.</returns>
        public override BigInteger Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
                throw new JsonException($"Expected string for GraphQL BigInt, got {reader.TokenType}.");

            string? value = reader.GetString();
            if (!BigInteger.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out BigInteger result))
                throw new JsonException($"Invalid GraphQL BigInt value: '{value}'.");

            return result;
        }

        /// <summary>
        /// Writes a <see cref="BigInteger"/> value as a GraphQL BigInt string in JSON.
        /// </summary>
        /// <param name="writer">The <see cref="Utf8JsonWriter"/> to write to.</param>
        /// <param name="value">The <see cref="BigInteger"/> value to write.</param>
        /// <param name="options">The <see cref="JsonSerializerOptions"/> in use.</param>
        public override void Write(Utf8JsonWriter writer, BigInteger value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(CultureInfo.InvariantCulture));
        }
    }
}
