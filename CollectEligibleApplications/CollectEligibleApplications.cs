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

        var applications = await service.GetEligibleAsync(cancellationToken);

        logger.LogInformation("Collected {Count} eligible mortgage applications", applications.Count());

        var iterator = applications.Select(application => JsonSerializer.Serialize(application));
        return [ ..iterator ];
    }
}
