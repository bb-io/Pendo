using Apps.Pendo.Events.Polling;
using Apps.Pendo.Models.Identifiers.Optional;
using Apps.Pendo.Models.Polling;
using Blackbird.Applications.Sdk.Common.Polling;
using Tests.Pendo.Base;

namespace Tests.Pendo;

[TestClass]
public class GuidePollingTests : TestBase
{
    private GuidePollingList Polling => new(InvocationContext);
    
    [TestMethod]
    public async Task OnGuideCreatedOrUpdated_IsSuccess()
    {
        // Arrange
        var dateMemory = new DateMemory { LastPollingTime = DateTime.UtcNow - TimeSpan.FromMinutes(15) };
        var request = new PollingEventRequest<DateMemory> { Memory = dateMemory };
        var appId = new AppOptionalIdentifier { };

        // Act
        var result = await Polling.OnGuideCreatedOrUpdated(request, appId);

        // Assert
        PrintJsonResult(result);
    }
    
    [TestMethod]
    public async Task OnGuidePublished_IsSuccess()
    {
        // Arrange
        var dateMemory = new DateMemory { LastPollingTime = DateTime.UtcNow - TimeSpan.FromMinutes(5) };
        var request = new PollingEventRequest<DateMemory> { Memory = dateMemory };
        var appId = new AppOptionalIdentifier { };

        // Act
        var result = await Polling.OnGuidePublished(request, appId);

        // Assert
        PrintJsonResult(result);
    }
}