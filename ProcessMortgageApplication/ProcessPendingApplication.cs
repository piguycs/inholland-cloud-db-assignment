using System.Text.Json;
using Azure.Storage.Queues.Models;
using Mediator;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using ProcessMortgageApplication.Commands;
using ProcessMortgageApplication.Dto;

namespace ProcessMortgageApplication;

public class ProcessPendingApplication(ILogger<ProcessPendingApplication> logger,
                                       IMediator mediator)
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

        await mediator.Send(new ProcessMortgageApplicationCommand(dto.Id), cancellationToken);
    }
}
