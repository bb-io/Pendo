using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Apps.Pendo.Utils.JsonConverters;

public class UnixMillisecondsConverter : DateTimeConverterBase
{
    public override bool CanWrite => false;

    public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
    {
        var milliseconds = Convert.ToInt64(reader.Value);

        return milliseconds == 0
            ? existingValue
            : DateTimeOffset.FromUnixTimeMilliseconds(milliseconds).UtcDateTime;
    }

    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) => throw new NotSupportedException();
}