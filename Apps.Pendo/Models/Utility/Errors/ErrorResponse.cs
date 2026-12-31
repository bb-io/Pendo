using Newtonsoft.Json;

namespace Apps.Pendo.Models.Utility.Errors;

public class ErrorResponse
{
    [JsonProperty("error")]
    public string? Error { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }
}