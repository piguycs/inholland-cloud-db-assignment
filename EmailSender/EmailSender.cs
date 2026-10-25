using System.Text.Json;
using Azure.Storage.Queues.Models;
using EmailSender.Dto;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using UserNotifier;

namespace EmailSender;

public class EmailSender(ILogger<EmailSender> logger)
{
    [Function(nameof(EmailSender))]
    public void Run([QueueTrigger("unsent-emails", Connection = "")] QueueMessage message,
                    IUserNotifier userNotifier)
    {
        logger.LogInformation("C# Queue trigger function processed: {messageText}", message.MessageText);

        var dto = JsonSerializer.Deserialize<MortgageApplicationResult>(message.MessageText);
        
        if (dto is null || dto.Id == Guid.Empty)
        {
            throw new JsonException("Invalid mortgage application message");
        }

        userNotifier.SendEmail("test@test.test", "Test", message.MessageText);
    }
}