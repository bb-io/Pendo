using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Pendo.Models.Requests.Guides;

public class UploadGuideRequest
{
    [Display("Target language", Description = "Must match the language's metadata value in Pendo's localization settings, e.g. fr")]
    public string TargetLanguage { get; set; } = string.Empty;

    [Display("Content")]
    public FileReference Content { get; set; } = null!;
}