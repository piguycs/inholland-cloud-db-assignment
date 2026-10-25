using System.Text.Json;
using CollectEligibleApplications.Commands;
using CollectEligibleApplications.Queries;
using Mediator;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace CollectEligibleApplications;

public class CollectEligibleApplications(ILogger<CollectEligibleApplications> logger,
                                         IMediator mediator)
{
    [Function("CollectEligibleApplications")]
    [QueueOutput("unsent-emails")]
    public async Task<string[]> Run([TimerTrigger("0 0 8 * * *")] TimerInfo myTimer,
                                    CancellationToken cancellationToken)
    {
        logger.LogTrace("Collecting Eligible Mortgage Applications");

        var applications = (await mediator.Send(new GetEligibleApplicationsQuery(), cancellationToken)).ToList();

        var messages = applications
            .Select(application => JsonSerializer.Serialize(application))
            .ToArray();

        // Clear before the output binding queues messages; a queue failure can lose notifications.
        var resultIds = applications.Select(application => application.Id).ToArray();
        await mediator.Send(new ClearPendingNotificationsCommand(resultIds), cancellationToken);

        logger.LogInformation("Collected {Count} eligible mortgage applications", messages.Length);

        return messages;
    }
}
