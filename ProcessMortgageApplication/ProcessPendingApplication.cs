using System.Text.Json;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using MortgageEligibilityCheck;
using ProcessMortgageApplication.Dto;
using ProcessMortgageApplication.Service;

namespace ProcessMortgageApplication;

public class ProcessPendingApplication(ILogger<ProcessPendingApplication> logger,
                                       IMortgageApplicationService service,
                                       IEligibilityChecker eligibilityChecker)
{
    [Function(nameof(ProcessPendingApplication))]
    public async Task Run([QueueTrigger("pending-applications", Connection = "")] QueueMessage message,
                          CancellationToken cancellationToken)
    {
        logger.LogTrace("Processing Pending Mortgage Application");

        var dto = JsonSerializer.Deserialize<MortgageApplicationMessage>(message.MessageText);

        if (dto is null || dto.Id == Guid.Empty)
        {
            throw new JsonException("Invalid mortgage application message");
        }

        var application = await service.GetByIdAsync(dto.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Mortgage application {dto.Id} was not found");

        if (application.IsProcessed)
        {
            return;
        }

        var isEligible = eligibilityChecker.IsEligible(application.MonthlyIncome, application.House.Price);

        // TODO(kunal): Handle the eligibility result beyond logging.
        logger.LogInformation("Mortgage application {ApplicationId} eligibility: {IsEligible}",
                              application.Id, isEligible);

        await service.MarkAsProcessedAsync(application, cancellationToken);
    }
}
