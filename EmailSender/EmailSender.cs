using System.Text.Json;
using Azure.Storage.Queues.Models;
using EmailSender.Dto;
using EmailSender.Queries;
using Mediator;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using UserNotifier;

namespace EmailSender;

public class EmailSender(ILogger<EmailSender> logger,
                         IMediator mediator,
                         IUserNotifier userNotifier)
{
    [Function(nameof(EmailSender))]
    public async Task Run([QueueTrigger("unsent-emails", Connection = "")] QueueMessage message,
                          CancellationToken cancellationToken)
    {
        logger.LogInformation("C# Queue trigger function processed: {messageText}", message.MessageText);

        var dto = JsonSerializer.Deserialize<MortgageApplicationResult>(message.MessageText);
        
        if (dto is null || dto.Id == Guid.Empty)
        {
            throw new JsonException("Invalid mortgage application message");
        }

        var result = await mediator.Send(new GetNotificationResultQuery(dto.Id), cancellationToken)
            ?? throw new InvalidOperationException($"Mortgage application result {dto.Id} was not found");

        if (!result.IsEligible || result.ExpiresAtUtc <= DateTime.UtcNow)
        {
            logger.LogInformation("Skipping ineligible or expired mortgage application result {ResultId}", result.Id);
            return;
        }

        userNotifier.SendApproveHouseEmail(result.MortgageApplication.Email, 
                                           result.MortgageApplication.House.Address,
                                           result.Id);
    }
}
