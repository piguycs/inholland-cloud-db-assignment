using Microsoft.Extensions.Logging;

namespace UserNotifier;

/// <summary>
/// Logs data to the console instead of sending an actual email.
/// </summary>
public class FakeEmailNotifier(ILogger<FakeEmailNotifier> logger) : IUserNotifier
{
    public void SendEmail(string address, string subject, string body)
    {
        const string separatorStart = "============ EMAIL ============ ";
        const string separatorEnd = "========== EMAIL END ========== ";
        logger.LogInformation($"{separatorStart}To: {address}\nSubject: {subject}\n\n{body}\n{separatorEnd}");
    }
}