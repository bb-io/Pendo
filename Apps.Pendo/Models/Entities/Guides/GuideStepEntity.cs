using Apps.Pendo.Utils.JsonConverters;
using Newtonsoft.Json;

namespace Apps.Pendo.Models.Entities.Guides;

public class GuideStepEntity
{
    [JsonProperty("lastUpdatedAt"), JsonConverter(typeof(UnixMillisecondsConverter))]
    public DateTime LastUpdatedAt { get; set; }
}