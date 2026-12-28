using Apps.Pendo.Utils.JsonConverters;
using Newtonsoft.Json;

namespace Apps.Pendo.Models.Entities.Guides;

public class GuideEntity
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("kind")]
    public string Kind { get; set; } = string.Empty;

    [JsonProperty("authoredLanguage")]
    public string AuthoredLanguage { get; set; } = string.Empty;

    [JsonProperty("state")]
    public string State { get; set; } = string.Empty;

    [JsonProperty("appId")]
    public string AppId { get; set; } = string.Empty;

    [JsonProperty("rootVersionId")]
    public string RootVersionId { get; set; } = string.Empty;

    [JsonProperty("stableVersionId")]
    public string StableVersionId { get; set; } = string.Empty;

    [JsonProperty("createdAt"), JsonConverter(typeof(UnixMillisecondsConverter))]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("lastUpdatedAt"), JsonConverter(typeof(UnixMillisecondsConverter))]
    public DateTime LastUpdatedAt { get; set; }

    [JsonProperty("publishedAt"), JsonConverter(typeof(UnixMillisecondsConverter))]
    public DateTime? PublishedAt { get; set; }

    [JsonProperty("publishedEver")]
    public bool IsEverPublished { get; set; }

    [JsonProperty("createdByUser")]
    public GuideUserEntity CreatedByUser { get; set; } = null!;

    [JsonProperty("lastUpdatedByUser")]
    public GuideUserEntity LastUpdatedByUser { get; set; } = null!;
    
    [JsonProperty("launchMethod")]
    public string LaunchMethod { get; set; } = string.Empty;

    [JsonProperty("isMultiStep")]
    public bool IsMultiStep { get; set; }

    [JsonProperty("isTraining")]
    public bool IsTraining { get; set; }

    [JsonProperty("expiresAfter"), JsonConverter(typeof(UnixMillisecondsConverter))]
    public DateTime? ExpiresAfter { get; set; }

    [JsonProperty("isTopLevel")]
    public bool IsTopLevel { get; set; }

    [JsonProperty("isModule")]
    public bool IsModule { get; set; }
    
    [JsonProperty("translationStates")]
    public Dictionary<string, object>? TranslationStates { get; set; }
    
    [JsonProperty("steps")]
    public List<GuideStepEntity>? Steps { get; set; }

    // LastUpdatedAt also changes on publish, step dates only change on content edits
    public DateTime? ContentUpdatedAt => Steps?.Max(x => (DateTime?)x.LastUpdatedAt);
}