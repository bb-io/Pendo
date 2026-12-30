using Apps.Pendo.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Pendo.Models.Requests.Guides;

public class UploadGuideRequest
{
    [Display("Target language", Description = "Overrides the language in the file. Leave empty to use the file's own")]
    [DataSource(typeof(TargetLanguageHandler))]
    public string? TargetLanguage { get; set; }

    [Display("Content")]
    public FileReference Content { get; set; } = null!;
}