using System;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Works4me.Xurrent.GraphQL.Serialization
{
    /// <summary>
    /// Provides JSON serialization and deserialization for nullable GraphQL BigInt values represented as strings.
    /// </summary>
    internal sealed class BigIntNullableConverter : JsonConverter<BigInteger?>
    {
        private readonly BigIntConverter _inner = new();

        /// <summary>
        /// Reads a nullable <see cref="BigInteger"/> value from a GraphQL BigInt string in JSON.
        /// </summary>
        /// <param name="reader">The <see cref="Utf8JsonReader"/> to read from.</param>
        /// <param name="typeToConvert">The type to convert (should be <see cref="Nullable{BigInteger}"/>).</param>
        /// <param name="options">The <see cref="JsonSerializerOptions"/> in use.</param>
        /// <returns>The deserialized value, or <c>null</c> if the token is null.</returns>
        public override BigInteger? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            return _inner.Read(ref reader, typeof(BigInteger), options);
        }

        /// <summary>
        /// Writes a nullable <see cref="BigInteger"/> value as a GraphQL BigInt string in JSON.
        /// </summary>
        /// <param name="writer">The <see cref="Utf8JsonWriter"/> to write to.</param>
        /// <param name="value">The nullable value to write.</param>
        /// <param name="options">The <see cref="JsonSerializerOptions"/> in use.</param>
        public override void Write(Utf8JsonWriter writer, BigInteger? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
                _inner.Write(writer, value.Value, options);
            else
                writer.WriteNullValue();
        }
    }
}
