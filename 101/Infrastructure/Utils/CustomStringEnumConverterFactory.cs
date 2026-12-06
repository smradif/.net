using System.Text.Json;
using System.Text.Json.Serialization;

namespace _101.Infrastructure.Utils;

public class CustomStringEnumConverterFactory : JsonConverterFactory
{
    private readonly JsonStringEnumConverter _innerConverter = new();

    public override bool CanConvert(Type typeToConvert) => _innerConverter.CanConvert(typeToConvert);

    public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var converter = _innerConverter.CreateConverter(typeToConvert, options);
        var wrapperType = typeof(SafeEnumConverter<>).MakeGenericType(typeToConvert);
        return (JsonConverter?)Activator.CreateInstance(wrapperType, converter);
    }

    private class SafeEnumConverter<T>(JsonConverter<T> inner) : JsonConverter<T> where T : struct, Enum
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            try
            {
                return inner.Read(ref reader, typeToConvert, options);
            }
            catch (JsonException)
            {
                // Return the 0-value (e.g., Unknown) instead of crashing
                return default;
            }
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            inner.Write(writer, value, options);
        }
    }
}
