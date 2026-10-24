using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace CollectEligibleApplications;

public class CollectEligibleApplications(ILogger<CollectEligibleApplications> logger)
{
    [Function("CollectEligibleApplications")]
    public void Run([TimerTrigger("0 0 8 * * *")] TimerInfo myTimer)
    {
        logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);

        if (myTimer.ScheduleStatus is not null)
        {
            logger.LogInformation("Next timer schedule at: {nextSchedule}", myTimer.ScheduleStatus.Next);
            
        }
    }
}