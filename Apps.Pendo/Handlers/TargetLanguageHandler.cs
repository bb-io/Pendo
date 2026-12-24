using Apps.Pendo.Models.Entities.Guides;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Pendo.Handlers;

public class TargetLanguageHandler(InvocationContext invocationContext) : PendoInvocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var request = new RestRequest("v1/guide").AddQueryParameter("expand", "*");
        var guides = await Client.ExecuteWithErrorHandling<IEnumerable<GuideEntity>>(request);

        return guides
            .SelectMany(x => x.TranslationStates?.Keys ?? Enumerable.Empty<string>())
            .Distinct()
            .Where(x => x.Contains(context.SearchString ?? string.Empty, StringComparison.OrdinalIgnoreCase))
            .Select(x => new DataSourceItem(x, x))
            .ToList();
    }
}