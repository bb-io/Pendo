using Blackbird.Applications.Sdk.Common;

namespace Apps.Pendo.Models.Identifiers.Optional;

public class AppOptionalIdentifier
{
    [Display("App ID", Description = "Leave empty to search all apps. The default app is always -323232.")]
    public string? AppId { get; set; }
}