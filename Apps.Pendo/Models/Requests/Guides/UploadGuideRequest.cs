using Apps.Pendo.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Pendo.Models.Requests.Guides;

public class UploadGuideRequest
{
    [Display("Target language"), DataSource(typeof(TargetLanguageHandler))]
    public string TargetLanguage { get; set; } = string.Empty;

    [Display("Content")]
    public FileReference Content { get; set; } = null!;
}