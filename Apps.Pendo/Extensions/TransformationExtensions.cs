using Apps.Pendo.Models.Responses.Guides;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Filters.Shared;
using Blackbird.Filters.Transformations;

namespace Apps.Pendo.Extensions;

public static class TransformationExtensions
{
    public static Transformation LoadTransformation(this Stream content, string fileName)
    {
        var result = Transformation.Load(content, fileName);

        return result.Success
            ? result.Value
            : throw new PluginApplicationException($"Error loading content. {result.Error}".TrimEnd());
    }

    public static void FromGuide(this SystemReference reference, GuideResponse guide)
    {
        reference.ContentId = guide.Id;
        reference.ContentName = guide.Name;
        reference.SystemName = "Pendo";
        reference.SystemRef = "https://www.pendo.io";
    }
    
    // Multiple guides in one XLIFF are loaded as nested transformations
    public static IEnumerable<Transformation> SplitByGuide(this Transformation transformation)
    {
        var guides = transformation.Children.OfType<Transformation>().ToList();
        return guides.Count > 0 ? guides : [transformation];
    }
}