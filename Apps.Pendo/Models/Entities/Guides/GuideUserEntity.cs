using Newtonsoft.Json;

namespace Apps.Pendo.Models.Entities.Guides;

public class GuideUserEntity
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    [JsonProperty("first")]
    public string FirstName { get; set; } = string.Empty;

    [JsonProperty("last")]
    public string LastName { get; set; } = string.Empty;
    
    public string FullName => $"{FirstName} {LastName}".Trim();
}