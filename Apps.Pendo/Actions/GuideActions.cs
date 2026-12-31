using System.Net;
using System.Text;
using System.Xml.Linq;
using Apps.Pendo.Extensions;
using Apps.Pendo.Models.Entities.Guides;
using Apps.Pendo.Models.Identifiers;
using Apps.Pendo.Models.Identifiers.Optional;
using Apps.Pendo.Models.Requests.Guides;
using Apps.Pendo.Models.Responses;
using Apps.Pendo.Models.Responses.Guides;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Files;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using Blackbird.Filters.Constants;
using RestSharp;

namespace Apps.Pendo.Actions;

[ActionList("Guides")]
public class GuideActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient) 
    : PendoInvocable(invocationContext)
{
    [Action("Search guides", Description = "Search guides in a subscription")]
    public async Task<SearchGuidesResponse> SearchGuides(
        [ActionParameter] SearchGuidesRequest input,
        [ActionParameter] AppOptionalIdentifier appIdentifier)
    {
        var guides = await Client.FetchGuides(appIdentifier.AppId);

        if (!string.IsNullOrWhiteSpace(input.State))
            guides = guides.Where(x => x.State == input.State);

        if (!string.IsNullOrWhiteSpace(input.NameContains))
            guides = guides.Where(x => x.Name.Contains(input.NameContains, StringComparison.OrdinalIgnoreCase));

        var response = guides.Select(x => new GuideResponse(x)).ToList();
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
        var file = await BulkExportGuides([guideIdentifier.GuideId]);
        return new(file);
    }
    
    [Action("Download guides", Description = "Download content of multiple guides as XLIFF, up to 15 guides per file")]
    public async Task<FilesResponse> DownloadGuides([ActionParameter] GuidesIdentifier guidesIdentifier)
    {
        var files = new List<FileReference>();

        foreach (var guideIds in guidesIdentifier.GuideIds.Distinct().Chunk(15))
            files.Add(await BulkExportGuides(guideIds.ToList()));

        return new(files);
    }
    
    [Action("Upload guide", Description = "Upload content of a specific guide")]
    public async Task<FileResponse> UploadGuide(
        [ActionParameter] GuideIdentifier guideIdentifier,
        [ActionParameter] UploadGuideRequest input)
    {
        var file = await BulkImportGuides(input.Content, guideIdentifier.GuideId, input.TargetLanguage);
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
                var fileReference = await BulkImportGuides(file, null, input.TargetLanguage);
                files.Add(fileReference);
            }
            catch (Exception ex) when (ex is PluginApplicationException or PluginMisconfigurationException)
            {
                InvocationContext.Logger?.LogError($"{file.Name}: {ex.Message}", []);
            }
        }

        return files.Count == 0 
            ? throw new PluginMisconfigurationException("No files were imported. Please check the Logs tab for errors") 
            : new(files);
    }
    
    // https://engageapi.pendo.io/#9071aa53-62ff-4d2e-8dd7-0ef06ab26209
    private async Task<GuideResponse[]> GetGuides(string ids)
    {
        var request = new RestRequest("v1/guide").AddQueryParameter("id", ids);
        var guides = await Client.ExecuteWithErrorHandling<IEnumerable<GuideEntity>>(request);
        return guides.Select(x => new GuideResponse(x)).ToArray();
    }
    
    // https://engageapi.pendo.io/#128d1ca9-690b-47de-8db2-7722f37706ec
    private async Task<FileReference> BulkExportGuides(List<string> guideIds)
    {
        string ids = string.Join(',', guideIds);

        var request = new RestRequest("v1/guide/localization/export").AddQueryParameter("guideids", ids);
        var response = await Client.ExecuteWithErrorHandling(request);

        if (string.IsNullOrWhiteSpace(response.Content))
            throw new PluginApplicationException($"Pendo returned no content for {ids}");

        string fileName = guideIds.Count == 1 ? $"{guideIds[0]}.xlf" : $"{guideIds[0]}_and_{guideIds.Count - 1}_more.xlf";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(response.Content));
        return await fileManagementClient.UploadAsync(stream, MediaTypes.Xliff1, fileName);
    }
    
    // https://engageapi.pendo.io/#787ee318-fc07-41a9-91e8-d3606addcda6
    private async Task<FileReference> BulkImportGuides(FileReference content, string? guideId, string? targetLanguage)
    {
        await using var stream = await fileManagementClient.DownloadAsync(content);
        var xliff = await stream.LoadXliff1(content.Name);
        var guides = xliff.Root!.Elements().Where(x => x.Name.LocalName == "file").ToList();

        if (!string.IsNullOrWhiteSpace(guideId) && guides.Count > 1)
            throw new PluginMisconfigurationException("The file contains multiple guides. Please use the 'Upload guides' action");

        foreach (var guide in guides)
        {
            if (!string.IsNullOrWhiteSpace(guideId))
                guide.SetAttributeValue("original", guideId);

            if (!string.IsNullOrWhiteSpace(targetLanguage))
                guide.SetAttributeValue("target-language", targetLanguage);

            if (string.IsNullOrWhiteSpace(guide.Attribute("original")?.Value))
                throw new PluginMisconfigurationException("The file has no guide ID");

            if (string.IsNullOrWhiteSpace(guide.Attribute("target-language")?.Value))
                throw new PluginMisconfigurationException("The file has no target language. Please specify one");
        }

        string body = xliff.ToString(SaveOptions.DisableFormatting);
        var request = new RestRequest("v1/guide/localization/import", Method.Post)
            .AddStringBody(body, ContentType.Xml)
            .AddHeader("Content-Type", "application/xml; charset=UTF-8");
        
        var response = await Client.ExecuteWithErrorHandling(request);

        if (response.StatusCode == HttpStatusCode.MultiStatus)
            throw new PluginApplicationException($"Pendo couldn't import some guides from {content.Name}. {response.Content}");

        var result = new MemoryStream(Encoding.UTF8.GetBytes(body));
        return await fileManagementClient.UploadAsync(result, MediaTypes.Xliff1, content.Name);
    }
}