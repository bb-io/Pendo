using Apps.Pendo.Models.Entities.Guides;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Pendo.Handlers;

public class GuideHandler(InvocationContext invocationContext) : PendoInvocable(invocationContext), IAsyncDataSourceItemHandler
{
    // https://engageapi.pendo.io/#4f1e3ca1-fc41-4469-bf4b-da90ee8caf3d
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var request = new RestRequest("v1/guide").AddQueryParameter("expand", "*");
        var guides = await Client.ExecuteWithErrorHandling<IEnumerable<GuideEntity>>(request);

        if (!string.IsNullOrWhiteSpace(context.SearchString))
            guides = guides.Where(x => x.Name.Contains(context.SearchString, StringComparison.OrdinalIgnoreCase));

        return guides.Select(x => new DataSourceItem(x.Id, x.Name)).ToList();
    }
}
