using Apps.Pendo.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Pendo.Models.Identifiers;

public class GuideIdentifier
{
    [Display("Guide ID"), DataSource(typeof(GuideHandler))]
    public string GuideId { get; set; } = string.Empty;
}