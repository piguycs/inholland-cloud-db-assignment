using System.Text.Json;
using CollectEligibleApplications.Service;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace CollectEligibleApplications;

public class CollectEligibleApplications(ILogger<CollectEligibleApplications> logger,
                                         IMortgageApplicationService service)
{
    [Function("CollectEligibleApplications")]
    [QueueOutput("unsent-emails")]
    public async Task<string[]> Run([TimerTrigger("0 0 8 * * *")] TimerInfo myTimer,
                                    CancellationToken cancellationToken)
    {
        logger.LogTrace("Collecting Eligible Mortgage Applications");

        var applications = (await service.GetEligibleAsync(cancellationToken)).ToList();

        var messages = applications
            .Select(application => JsonSerializer.Serialize(application))
            .ToArray();

        // Clear before the output binding queues messages; a queue failure can lose notifications.
        await service.ClearPendingNotificationsAsync(applications.Select(application => application.Id),
                                                     cancellationToken);

        logger.LogInformation("Collected {Count} eligible mortgage applications", messages.Length);

        return messages;
    }
}
