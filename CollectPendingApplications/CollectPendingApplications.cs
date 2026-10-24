using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace CollectPendingApplications;

public class CollectPendingApplications(ILogger<CollectPendingApplications> logger)
{
    [Function("CollectPendingApplications")]
    [QueueOutput("pending-applications")]
    public async Task<string[]> Run([TimerTrigger("0 0 0 * * *")] TimerInfo myTimer)
    {
        return [];
    }
}