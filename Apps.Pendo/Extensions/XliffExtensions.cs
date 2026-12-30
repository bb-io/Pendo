using System.Xml;
using System.Xml.Linq;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Filters.Bilingual.Xliff1;
using Blackbird.Filters.Transformations;

namespace Apps.Pendo.Extensions;

public static class XliffExtensions
{
    public static async Task<XDocument> LoadXliff1(this Stream content, string fileName)
    {
        using var stream = new MemoryStream();
        await content.CopyToAsync(stream);
        
        var xliff = ParseXliff(stream, fileName);
        return xliff.Root!.Attribute("version")?.Value == "1.2" ? xliff : ConvertToXliff1(stream, fileName);
    }

    private static XDocument ParseXliff(MemoryStream stream, string fileName)
    {
        try
        {
            stream.Position = 0;
            var document = XDocument.Load(stream, LoadOptions.PreserveWhitespace);
            
            if (document.Root?.Name.LocalName == "xliff")
                return document;
        }
        catch (XmlException)
        {
            // Handled below
        }

        throw new PluginMisconfigurationException($"{fileName} is not a valid XLIFF file");
    }

    // Pendo only accepts XLIFF 1.2, but other apps can return 2.x
    private static XDocument ConvertToXliff1(MemoryStream stream, string fileName)
    {
        stream.Position = 0;
        var result = Transformation.Load(stream, fileName);
        
        return result.Success
            ? XDocument.Parse(Xliff1Serializer.Serialize(result.Value), LoadOptions.PreserveWhitespace)
            : throw new PluginApplicationException($"Error loading content. {result.Error}".TrimEnd());
    }
}