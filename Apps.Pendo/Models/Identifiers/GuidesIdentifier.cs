using Apps.Pendo.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Pendo.Models.Identifiers;

public class GuidesIdentifier
{
    [Display("Guide IDs"), DataSource(typeof(GuideHandler))]
    public IEnumerable<string> GuideIds { get; set; } = [];
}