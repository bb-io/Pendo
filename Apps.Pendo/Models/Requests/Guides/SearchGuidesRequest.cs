using Apps.Pendo.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;

namespace Apps.Pendo.Models.Requests.Guides;

public class SearchGuidesRequest
{
    [Display("Guide state"), StaticDataSource(typeof(GuideStateHandler))]
    public string? State { get; set; }

    [Display("Guide name contains")]
    public string? NameContains { get; set; }
}