using Apps.Pendo.Handlers;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Tests.Pendo.Base;

namespace Tests.Pendo;

[TestClass]
public class HandlerTests : TestBase
{
    [TestMethod]
    public async Task GuideHandler_ReturnsGuides()
    {
        // Arrange
        var handler = new GuideHandler(InvocationContext);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsTrue(result.Count() > 0);
    }
    
    [TestMethod]
    public async Task TargetLanguageHandler_ReturnsLanguages()
    {
        // Arrange
        var handler = new TargetLanguageHandler(InvocationContext);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
    }
}
