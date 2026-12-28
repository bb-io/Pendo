using Blackbird.Applications.Sdk.Common;

namespace Apps.Pendo.Models.Polling.Requests.Guides;

public class OnGuideCreatedOrUpdatedRequest
{
    [Display("App ID", Description = "Leave empty to search all apps. The default app is always -323232.")]
    public string? AppId { get; set; }
}