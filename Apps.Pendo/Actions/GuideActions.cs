using System.Net;
using System.Text;
using Apps.Pendo.Extensions;
using Apps.Pendo.Models.Entities.Guides;
using Apps.Pendo.Models.Identifiers;
using Apps.Pendo.Models.Requests.Guides;
using Apps.Pendo.Models.Responses;
using Apps.Pendo.Models.Responses.Guides;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using Blackbird.Filters.Bilingual.Xliff1;
using Blackbird.Filters.Constants;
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

    // https://engageapi.pendo.io/#9071aa53-62ff-4d2e-8dd7-0ef06ab26209
    [Action("Get guide", Description = "Get details for a specific guide")]
    public async Task<GuideResponse> GetGuide([ActionParameter] GuideIdentifier guideIdentifier)
    {
        string guideId = guideIdentifier.GuideId;
        
        var request = new RestRequest("v1/guide").AddQueryParameter("id", guideId);
        var guides = await Client.ExecuteWithErrorHandling<IEnumerable<GuideEntity>>(request);
        
        var guide = guides.FirstOrDefault() ?? throw new PluginMisconfigurationException($"Guide ID {guideId} not found");
        return new(guide);
    }
    
    // https://engageapi.pendo.io/#128d1ca9-690b-47de-8db2-7722f37706ec
    [Action("Download guide", Description = "Download guide content as XLIFF")]
    public async Task<FileResponse> DownloadGuide([ActionParameter] GuideIdentifier guideIdentifier)
    {
        string guideId = guideIdentifier.GuideId;
        
        var request = new RestRequest("v1/guide/localization/export").AddQueryParameter("guideids", guideId);
        var response = await Client.ExecuteWithErrorHandling(request);

        string rawXliff = !string.IsNullOrWhiteSpace(response.Content) 
            ? response.Content 
            : throw new PluginApplicationException($"Guide {guideId} content is empty");
        
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(rawXliff));
        string fileName = $"{guideId}.xliff";

        var transformation = stream.LoadTransformation(fileName);
        var guide = await GetGuide(guideIdentifier);
        transformation.SourceSystemReference.FromGuide(guide);

        var file = await fileManagementClient.UploadAsync(transformation.ToStream(), MediaTypes.Xliff2, fileName);
        return new(file);
    }
    
    // https://engageapi.pendo.io/#787ee318-fc07-41a9-91e8-d3606addcda6
    [Action("Upload guide", Description = "Upload content of a specific guide")]
    public async Task<FileResponse> UploadGuide(
        [ActionParameter] GuideIdentifier guideIdentifier,
        [ActionParameter] UploadGuideRequest input)
    {
        string guideId = guideIdentifier.GuideId;
        var guide = await GetGuide(guideIdentifier);

        await using var stream = await fileManagementClient.DownloadAsync(input.Content);
        
        var transformation = stream.LoadTransformation(input.Content.Name);
        transformation.TargetLanguage = input.TargetLanguage;
        transformation.ExternalReference = guideId;

        string xliff = Xliff1Serializer.Serialize(transformation);
        var request = new RestRequest("v1/guide/localization/import", Method.Post).AddStringBody(xliff, ContentType.Xml);
        var response = await Client.ExecuteWithErrorHandling(request);

        if (response.StatusCode == HttpStatusCode.MultiStatus)
            throw new PluginApplicationException($"Pendo couldn't import guide {guideId}. {response.Content}");
        
        transformation.TargetSystemReference.FromGuide(guide);
        
        var file = await fileManagementClient.UploadAsync(transformation.ToStream(), MediaTypes.Xliff2, input.Content.Name);
        return new(file);
    }
}