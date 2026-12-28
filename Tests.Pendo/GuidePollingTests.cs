using Apps.Pendo.Events.Polling;
using Apps.Pendo.Models.Polling;
using Apps.Pendo.Models.Polling.Requests.Guides;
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
        var input = new OnGuideCreatedOrUpdatedRequest { };

        // Act
        var result = await Polling.OnGuideCreatedOrUpdated(request, input);

        // Assert
        PrintJsonResult(result);
    }
}