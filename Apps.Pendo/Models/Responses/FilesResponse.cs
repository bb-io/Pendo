using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Pendo.Models.Responses;

public record FilesResponse(List<FileReference> Files);