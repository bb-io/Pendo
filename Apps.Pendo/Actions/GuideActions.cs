using Apps.Pendo.Models.Entities.Guides;
using Apps.Pendo.Models.Requests.Guides;
using Apps.Pendo.Models.Responses.Guides;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using RestSharp;

namespace Apps.Pendo.Actions;

[ActionList("Guides")]
public class GuideActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient) 
    : PendoInvocable(invocationContext)
{
    // https://engageapi.pendo.io/#4f1e3ca1-fc41-4469-bf4b-da90ee8caf3d
    [Action("Search guides", Description = "Search guides in a subscription")]
    public async Task<SearchGuidesResponse> SearchGuides([ActionParameter] SearchGuidesRequest input)
    {
        var request = new RestRequest("v1/guide");

        if (!string.IsNullOrWhiteSpace(input.AppId))
            request.AddQueryParameter("appId", input.AppId);
        else
            request.AddQueryParameter("expand", "*");

        var guides = await Client.ExecuteWithErrorHandling<IEnumerable<GuideEntity>>(request);

        if (!string.IsNullOrWhiteSpace(input.State))
            guides = guides.Where(x => x.State == input.State);

        if (!string.IsNullOrWhiteSpace(input.NameContains))
            guides = guides.Where(x => x.Name.Contains(input.NameContains, StringComparison.OrdinalIgnoreCase));

        var response = guides.Select(x => new GuideResponse(x)).ToArray();
        return new(response);
    }
}