using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using CollectPendingApplications.Queries;
using Mediator;

namespace CollectPendingApplications;

public class CollectPendingApplications(ILogger<CollectPendingApplications> logger,
                                        IMediator mediator)
{
    [Function("CollectPendingApplications")]
    [QueueOutput("pending-applications")]
    public async Task<string[]> Run([TimerTrigger("0 0 0 * * *")] TimerInfo myTimer,
                                    CancellationToken cancellationToken)
    {
        logger.LogTrace("Collecting Pending Mortgage Applications");

        var applications = await mediator.Send(new GetPendingApplicationsQuery(), cancellationToken);

        var messages = applications
            .Select(application => JsonSerializer.Serialize(application))
            .ToArray();
        
        logger.LogInformation("Collected {Count} mortgage applications", messages.Length);

        return messages;
    }
}
