using Apps.Pendo.Models.Entities.Guides;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Pendo.Models.Responses.Guides;

public class GuideResponse(GuideEntity guide)
{
    [Display("Guide ID")]
    public string Id { get; set; } = guide.Id;

    [Display("Guide name")]
    public string Name { get; set; } = guide.Name;

    [Display("Guide description")]
    public string? Description { get; set; } = guide.Description;

    [Display("Guide kind")]
    public string Kind { get; set; } = guide.Kind;

    [Display("Guide authored language")]
    public string AuthoredLanguage { get; set; } = guide.AuthoredLanguage;

    [Display("Guide state")]
    public string State { get; set; } = guide.State;

    [Display("Guide app ID")]
    public string AppId { get; set; } = guide.AppId;

    [Display("Guide root version ID")]
    public string RootVersionId { get; set; } = guide.RootVersionId;

    [Display("Guide stable version ID")]
    public string StableVersionId { get; set; } = guide.StableVersionId;

    [Display("Guide created at")]
    public DateTime CreatedAt { get; set; } = guide.CreatedAt;

    [Display("Created by full name")]
    public string? CreatedByFullName { get; set; } = guide.CreatedByUser?.FullName;

    [Display("Created by email")]
    public string? CreatedByEmail { get; set; } = guide.CreatedByUser?.Username;

    [Display("Guide updated at")]
    public DateTime? UpdatedAt { get; set; } = guide.LastUpdatedAt;

    [Display("Updated by full name")]
    public string? UpdatedByFullName { get; set; } = guide.LastUpdatedByUser?.FullName;

    [Display("Updated by email")]
    public string? UpdatedByEmail { get; set; } = guide.LastUpdatedByUser?.Username;

    [Display("Guide published at")]
    public DateTime? PublishedAt { get; set; } = guide.PublishedAt;

    [Display("Guide is ever published")]
    public bool IsEverPublished { get; set; } = guide.IsEverPublished;

    [Display("Guide launch method")]
    public string LaunchMethod { get; set; } = guide.LaunchMethod;

    [Display("Guide is multi-step")]
    public bool IsMultiStep { get; set; } = guide.IsMultiStep;

    [Display("Guide is training")]
    public bool IsTraining { get; set; } = guide.IsTraining;

    [Display("Guide expires after")]
    public DateTime? ExpiresAfter { get; set; } = guide.ExpiresAfter;

    [Display("Guide is top level")]
    public bool IsTopLevel { get; set; } = guide.IsTopLevel;

    [Display("Guide is module")]
    public bool IsModule { get; set; } = guide.IsModule;
}