using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace ProcessMortgageApplication;

public class ProcessPendingApplication(ILogger<ProcessPendingApplication> logger)
{
    [Function(nameof(ProcessPendingApplication))]
    public void Run([QueueTrigger("pending-applications", Connection = "")] QueueMessage message)
    {
        logger.LogInformation("C# Queue trigger function processed: {messageText}", message.MessageText);
    }
}