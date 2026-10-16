using System.Globalization;
using System.Numerics;
using System.Text.Json;
using Works4me.Xurrent.GraphQL.Serialization;
using Xunit;

namespace Works4me.Xurrent.GraphQL.Tests.Unit.Serialization
{
    public class BigIntNullableConverterSpecs
    {
        private readonly JsonSerializerOptions _options;

        public BigIntNullableConverterSpecs()
        {
            _options = new JsonSerializerOptions();
            _options.Converters.Add(new BigIntNullableConverter());
        }

        [Fact]
        public void Read_ReturnsNull_WhenTokenIsNull()
        {
            BigInteger? result = JsonSerializer.Deserialize<BigInteger?>("null", _options);

            Assert.Null(result);
        }

        [Theory]
        [InlineData("0")]
        [InlineData("-123")]
        [InlineData("9223372036854775808")]
        [InlineData("1234567890123456789012345678901234567890")]
        public void Read_ParsesValidBigIntString(string value)
        {
            string json = $"\"{value}\"";

            BigInteger? result = JsonSerializer.Deserialize<BigInteger?>(json, _options);

            Assert.True(result.HasValue);
            Assert.Equal(BigInteger.Parse(value, CultureInfo.InvariantCulture), result.Value);
        }

        [Theory]
        [InlineData("0")]
        [InlineData("-123")]
        [InlineData("9223372036854775808")]
        [InlineData("1234567890123456789012345678901234567890")]
        public void Write_SerializesValueAsJsonString(string value)
        {
            BigInteger? number = BigInteger.Parse(value, CultureInfo.InvariantCulture);

            string json = JsonSerializer.Serialize(number, _options);

            Assert.Equal($"\"{value}\"", json);
        }

        [Fact]
        public void Write_WritesNull_WhenValueIsNull()
        {
            BigInteger? value = null;

            string json = JsonSerializer.Serialize(value, _options);

            Assert.Equal("null", json);
        }

        [Theory]
        [InlineData("123")]
        [InlineData("true")]
        public void Read_Throws_WhenTokenIsNotStringOrNull(string json)
        {
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<BigInteger?>(json, _options));
        }

        [Theory]
        [InlineData("\"abc\"")]
        [InlineData("\"1.5\"")]
        public void Read_Throws_WhenStringIsNotValidBigInt(string json)
        {
            JsonException exception = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<BigInteger?>(json, _options));

            Assert.Contains("Invalid GraphQL BigInt value", exception.Message);
        }
    }
}
