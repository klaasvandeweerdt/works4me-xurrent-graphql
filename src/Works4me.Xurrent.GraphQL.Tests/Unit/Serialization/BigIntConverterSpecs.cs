using System.Globalization;
using System.Numerics;
using System.Text.Json;
using Works4me.Xurrent.GraphQL.Serialization;
using Xunit;

namespace Works4me.Xurrent.GraphQL.Tests.Unit.Serialization
{
    public class BigIntConverterSpecs
    {
        private readonly JsonSerializerOptions _options;

        public BigIntConverterSpecs()
        {
            _options = new JsonSerializerOptions();
            _options.Converters.Add(new BigIntConverter());
        }

        [Theory]
        [InlineData("0")]
        [InlineData("123")]
        [InlineData("-123")]
        [InlineData("9223372036854775807")]
        [InlineData("9223372036854775808")]
        [InlineData("-9223372036854775809")]
        [InlineData("1234567890123456789012345678901234567890")]
        public void Read_ParsesValidBigIntString(string expectedValue)
        {
            string json = $"\"{expectedValue}\"";

            BigInteger result = JsonSerializer.Deserialize<BigInteger>(json, _options);

            Assert.Equal(BigInteger.Parse(expectedValue, CultureInfo.InvariantCulture), result);
        }

        [Theory]
        [InlineData("0")]
        [InlineData("-123")]
        [InlineData("9223372036854775808")]
        [InlineData("1234567890123456789012345678901234567890")]
        public void Write_SerializesBigIntAsJsonString(string value)
        {
            BigInteger number = BigInteger.Parse(value, CultureInfo.InvariantCulture);

            string json = JsonSerializer.Serialize(number, _options);

            Assert.Equal($"\"{value}\"", json);
        }

        [Theory]
        [InlineData("123")]
        [InlineData("-9223372036854775809")]
        [InlineData("1234567890123456789012345678901234567890")]
        public void RoundTrip_PreservesBigInt(string value)
        {
            BigInteger expected = BigInteger.Parse(value, CultureInfo.InvariantCulture);

            string json = JsonSerializer.Serialize(expected, _options);
            BigInteger result = JsonSerializer.Deserialize<BigInteger>(json, _options);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("123")]
        [InlineData("true")]
        [InlineData("null")]
        [InlineData("{}")]
        public void Read_Throws_WhenTokenIsNotString(string json)
        {
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<BigInteger>(json, _options));
        }

        [Theory]
        [InlineData("\"\"")]
        [InlineData("\"12.5\"")]
        [InlineData("\"abc\"")]
        [InlineData("\"1,000\"")]
        public void Read_Throws_WhenStringIsNotValidBigInt(string json)
        {
            JsonException exception = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<BigInteger>(json, _options));

            Assert.Contains("Invalid GraphQL BigInt value", exception.Message);
        }

        [Fact]
        public void ReadAndWrite_UseInvariantCulture()
        {
            CultureInfo original = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
                BigInteger expected = BigInteger.Parse("123456789012345678901234567890", CultureInfo.InvariantCulture);

                string json = JsonSerializer.Serialize(expected, _options);
                BigInteger result = JsonSerializer.Deserialize<BigInteger>(json, _options);

                Assert.Equal("\"123456789012345678901234567890\"", json);
                Assert.Equal(expected, result);
            }
            finally
            {
                CultureInfo.CurrentCulture = original;
            }
        }
    }
}
