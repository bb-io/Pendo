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
using Blackbird.Applications.Sdk.Common.Files;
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

    [Action("Get guide", Description = "Get details for a specific guide")]
    public async Task<GuideResponse> GetGuide([ActionParameter] GuideIdentifier guideIdentifier)
    {
        string guideId = guideIdentifier.GuideId;
        
        var guides = await GetGuides(guideId);
        return guides.FirstOrDefault() ?? throw new PluginMisconfigurationException($"Guide ID {guideId} not found");
    }
    
    [Action("Download guide", Description = "Download guide content as XLIFF")]
    public async Task<FileResponse> DownloadGuide([ActionParameter] GuideIdentifier guideIdentifier)
    {
        var files = await ExportBatch([guideIdentifier.GuideId]);
        return new(files.First());
    }
    
    [Action("Download guides", Description = "Download content of multiple guides as XLIFF, one file per guide")]
    public async Task<FilesResponse> DownloadGuides([ActionParameter] GuidesIdentifier guidesIdentifier)
    {
        var files = new List<FileReference>();

        foreach (var guideIds in guidesIdentifier.GuideIds.Distinct().Chunk(15))
        {
            var fileReferences = await ExportBatch(guideIds);
            files.AddRange(fileReferences);
        }

        return new(files.ToArray());
    }
    
    [Action("Upload guide", Description = "Upload content of a specific guide")]
    public async Task<FileResponse> UploadGuide(
        [ActionParameter] GuideIdentifier guideIdentifier,
        [ActionParameter] UploadGuideRequest input)
    {
        var file = await ImportGuide(input.Content, guideIdentifier.GuideId, input.TargetLanguage);
        return new(file);
    }
    
    [Action("Upload guides", Description = "Upload multiple guide files")]
    public async Task<FilesResponse> UploadGuides([ActionParameter] UploadGuidesRequest input)
    {
        var files = new List<FileReference>();

        foreach (var file in input.Files)
        {
            try
            {
                var fileReference = await ImportGuide(file, null, input.TargetLanguage);
                files.Add(fileReference);
            }
            catch (Exception ex) when (ex is PluginApplicationException or PluginMisconfigurationException)
            {
                InvocationContext.Logger?.LogError($"{file.Name}: {ex.Message}", []);
            }
        }

        return new(files.ToArray());
    }
    
    // https://engageapi.pendo.io/#9071aa53-62ff-4d2e-8dd7-0ef06ab26209
    private async Task<GuideResponse[]> GetGuides(string ids)
    {
        var request = new RestRequest("v1/guide").AddQueryParameter("id", ids);
        var guides = await Client.ExecuteWithErrorHandling<IEnumerable<GuideEntity>>(request);
        return guides.Select(x => new GuideResponse(x)).ToArray();
    }
    
    // https://engageapi.pendo.io/#128d1ca9-690b-47de-8db2-7722f37706ec
    private async Task<FileReference[]> ExportBatch(string[] guideIds)
    {
        string ids = string.Join(',', guideIds);

        var request = new RestRequest("v1/guide/localization/export").AddQueryParameter("guideids", ids);
        var response = await Client.ExecuteWithErrorHandling(request);

        if (string.IsNullOrWhiteSpace(response.Content))
            throw new PluginApplicationException($"Pendo returned no content for {ids}");

        var stream = new MemoryStream(Encoding.UTF8.GetBytes(response.Content));
        var transformation = stream.LoadTransformation("guides.xliff");
        var guides = await GetGuides(ids);

        var uploads = transformation.SplitByGuide().Select(x =>
        {
            string guideId = x.ExternalReference!;
            var guide = guides.FirstOrDefault(g => g.Id == guideId) ?? 
                        throw new PluginApplicationException($"Pendo returned no details for guide {guideId}");
            
            x.SourceSystemReference.FromGuide(guide);
            return fileManagementClient.UploadAsync(x.ToStream(), MediaTypes.Xliff2, $"{guideId}.xliff");
        });

        return await Task.WhenAll(uploads);
    }
    
    // https://engageapi.pendo.io/#787ee318-fc07-41a9-91e8-d3606addcda6
    private async Task<FileReference> ImportGuide(FileReference content, string? guideId, string? targetLanguage)
    {
        await using var stream = await fileManagementClient.DownloadAsync(content);
        var transformation = stream.LoadTransformation(content.Name);

        if (!string.IsNullOrWhiteSpace(guideId))
            transformation.ExternalReference = guideId;

        if (!string.IsNullOrWhiteSpace(targetLanguage))
            transformation.TargetLanguage = targetLanguage;

        if (string.IsNullOrWhiteSpace(transformation.ExternalReference))
            throw new PluginMisconfigurationException("The file has no guide ID");

        if (string.IsNullOrWhiteSpace(transformation.TargetLanguage))
            throw new PluginMisconfigurationException("The file has no target language. Please specify one");

        var guide = await GetGuide(new GuideIdentifier { GuideId = transformation.ExternalReference });

        string xliff = Xliff1Serializer.Serialize(transformation);
        var request = new RestRequest("v1/guide/localization/import", Method.Post).AddStringBody(xliff, ContentType.Xml);
        var response = await Client.ExecuteWithErrorHandling(request);

        if (response.StatusCode == HttpStatusCode.MultiStatus)
            throw new PluginApplicationException($"Pendo couldn't import guide {guide.Id}. {response.Content}");

        transformation.TargetSystemReference.FromGuide(guide);
        return await fileManagementClient.UploadAsync(transformation.ToStream(), MediaTypes.Xliff2, content.Name);
    }
}