using Apps.Pendo.Extensions;
using Apps.Pendo.Models.Identifiers.Optional;
using Apps.Pendo.Models.Polling;
using Apps.Pendo.Models.Responses.Guides;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Polling;

namespace Apps.Pendo.Events.Polling;

[PollingEventList("Guides")]
public class GuidePollingList(InvocationContext invocationContext) : PendoInvocable(invocationContext)
{
    [MultipleEvents, PollingEvent("On guide created or updated", Description = "Triggered when a guide is created or its content is updated.")]
    public async Task<PollingEventResponse<DateMemory, List<GuideResponse>>> OnGuideCreatedOrUpdated(
        PollingEventRequest<DateMemory> request,
        [PollingEventParameter] AppOptionalIdentifier appIdentifier)
    {
        var pollingStart = DateTime.UtcNow;
        
        if (request.Memory?.LastPollingTime is null)
            return Baseline<List<GuideResponse>>(pollingStart);
        
        var guides = await Client.FetchGuides(appIdentifier.AppId);
        var filtered = guides
            .Where(x => x.ContentUpdatedAt > request.Memory.LastPollingTime && x.ContentUpdatedAt <= pollingStart)
            .Select(x => new GuideResponse(x))
            .ToList();
        
        return new PollingEventResponse<DateMemory, List<GuideResponse>>
        {
            FlyBird = filtered.Count > 0,
            Memory = new DateMemory { LastPollingTime = pollingStart },
            Result = filtered
        };
    }
    
    [MultipleEvents, PollingEvent("On guide published", Description = "Triggered when a guide is published.")]
    public async Task<PollingEventResponse<DateMemory, List<GuideResponse>>> OnGuidePublished(
        PollingEventRequest<DateMemory> request,
        [PollingEventParameter] AppOptionalIdentifier appIdentifier)
    {
        InvocationContext.Logger?.LogInformation($"PollingTime: {request.PollingTime:o} ({request.PollingTime.Kind}), now: {DateTime.UtcNow:o}", []);
        var pollingStart = DateTime.UtcNow;
        
        if (request.Memory?.LastPollingTime is null)
            return Baseline<List<GuideResponse>>(pollingStart);
        
        var guides = await Client.FetchGuides(appIdentifier.AppId);
        var filtered = guides
            .Where(x => x.PublishedAt > request.Memory.LastPollingTime && x.PublishedAt <= pollingStart)
            .Select(x => new GuideResponse(x))
            .ToList();
        
        return new PollingEventResponse<DateMemory, List<GuideResponse>>
        {
            FlyBird = filtered.Count > 0,
            Memory = new DateMemory { LastPollingTime = pollingStart },
            Result = filtered
        };
    }
    
    private static PollingEventResponse<DateMemory, TResult> Baseline<TResult>(DateTime pollingStart) where TResult : class
    {
        return new PollingEventResponse<DateMemory, TResult>
        {
            FlyBird = false,
            Memory = new DateMemory { LastPollingTime = pollingStart },
            Result = null
        };
    }
}