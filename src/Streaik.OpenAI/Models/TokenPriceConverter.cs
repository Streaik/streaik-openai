
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Streaik.OpenAI.Models;

public sealed class TokenPriceConverter : JsonConverter<decimal>
{
    public override decimal Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
        => reader.TokenType switch
        {
            JsonTokenType.String when decimal.TryParse(reader.GetString(),
                NumberStyles.Number | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out var quotedPrice) => quotedPrice,
            JsonTokenType.Number when reader.TryGetDecimal(out var numericPrice) => numericPrice,
            _ => throw new JsonException("Invalid token price")
        };

    public override void Write(
        Utf8JsonWriter writer,
        decimal value,
        JsonSerializerOptions options)
        => writer.WriteNumberValue(value);
}
