using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Pendo.Handlers.Static;

public class GuideStateHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new("public", "Public"),
        new("staged", "Staged"),
        new("draft", "Draft"),
        new("disabled", "Disabled")
    ];
}
