using Apps.Pendo.Api;
using Apps.Pendo.Models.Entities.Guides;
using RestSharp;

namespace Apps.Pendo.Extensions;

public static class PendoClientExtensions
{
    // https://engageapi.pendo.io/#4f1e3ca1-fc41-4469-bf4b-da90ee8caf3d
    public static Task<IEnumerable<GuideEntity>> FetchGuides(this PendoClient client, string? appId)
    {
        var request = new RestRequest("v1/guide");

        if (!string.IsNullOrWhiteSpace(appId))
            request.AddQueryParameter("appId", appId);
        else
            request.AddQueryParameter("expand", "*");

        return client.ExecuteWithErrorHandling<IEnumerable<GuideEntity>>(request);
    } 
}