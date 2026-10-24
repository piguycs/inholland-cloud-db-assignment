using Microsoft.Extensions.Logging;

namespace UserNotifier;

/// <summary>
/// Logs data to the console instead of sending an actual email.
/// </summary>
public class UserNotifier(ILogger<UserNotifier> logger) : IUserNotifier
{
    public void SendEmail(string address, string subject, string body)
    {
        logger.LogInformation($"To: {address}\nSubject: {subject}\n\n{body}");
    }
}