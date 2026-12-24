using Apps.Pendo.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;

namespace Apps.Pendo.Models.Requests.Guides;

public class SearchGuidesRequest
{
    [Display("App ID", Description = "Leave empty to search all apps. The default app is always -323232.")]
    public string? AppId { get; set; }

    [Display("Guide state"), StaticDataSource(typeof(GuideStateHandler))]
    public string? State { get; set; }

    [Display("Guide name contains")]
    public string? NameContains { get; set; }
}