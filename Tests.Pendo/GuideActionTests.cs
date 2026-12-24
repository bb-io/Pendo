using Apps.Pendo.Actions;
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
}
