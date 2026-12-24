using Apps.Pendo.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Pendo.Models.Requests.Guides;

public class UploadGuidesRequest
{
    [Display("Files")]
    public IEnumerable<FileReference> Files { get; set; } = [];

    [Display("Target language", Description = "Overrides the language in the files. Leave empty to use theirs")] 
    [DataSource(typeof(TargetLanguageHandler))]
    public string? TargetLanguage { get; set; }
}