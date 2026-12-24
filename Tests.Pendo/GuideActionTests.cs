using Apps.Pendo.Actions;
using Apps.Pendo.Models.Identifiers;
using Apps.Pendo.Models.Requests.Guides;
using Tests.Pendo.Base;

namespace Tests.Pendo;

[TestClass]
public class GuideActionTests : TestBase
{
    private GuideActions Actions => new(InvocationContext, FileManager);
    
    [TestMethod]
    public async Task SearchGuides_ReturnsGuides()
    {
        // Arrange
        var input = new SearchGuidesRequest { };

        // Act
        var response = await Actions.SearchGuides(input);

        // Assert
        PrintJsonResult(response.Guides);
    }
    
    [TestMethod]
    public async Task GetGuide_ReturnsGuide()
    {
        // Arrange
        var guideIdentifier = new GuideIdentifier { GuideId = "gLpujYR4mn_56vWCL_r7CuptQXs" };

        // Act
        var response = await Actions.GetGuide(guideIdentifier);

        // Assert
        PrintJsonResult(response);
        Assert.IsNotNull(response);
    }
    
    [TestMethod]
    public async Task DownloadGuide_IsSuccess()
    {
        // Arrange
        var guideIdentifier = new GuideIdentifier { GuideId = "gLpujYR4mn_56vWCL_r7CuptQXs" };

        // Act
        var response = await Actions.DownloadGuide(guideIdentifier);

        // Assert
        Console.WriteLine(response.Content.Name);
        Assert.IsNotNull(response.Content);
    }
}
