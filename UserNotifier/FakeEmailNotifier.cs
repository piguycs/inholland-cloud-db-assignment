using Microsoft.Extensions.Logging;

namespace UserNotifier;

/// <summary>
/// Logs data to the console instead of sending an actual email.
/// </summary>
public class FakeEmailNotifier(ILogger<FakeEmailNotifier> logger, Uri mortgageApplicationQueryUrl) : IUserNotifier
{
    public void SendApproveHouseEmail(string to, string houseAddress, Guid applicationId)
    {
        const string separatorStart = "============ EMAIL ============ ";
        const string separatorEnd = "========== EMAIL END ========== ";
        const string subject = "Eligible to purchase house";
        
        var urlBuilder = new UriBuilder(mortgageApplicationQueryUrl);
        var query = urlBuilder.Query.TrimStart('?');

        urlBuilder.Query = string.IsNullOrEmpty(query)
            ? $"applicationId={applicationId}"
            : $"{query}&applicationId={applicationId}";

        var url = urlBuilder.Uri.AbsoluteUri;
        var body = $"You are eligible to purchase the house at {houseAddress}. Please view your application at {url}";
        
        logger.LogInformation($"{separatorStart}To: {to}\nSubject: {subject}\n\n{body}\n{separatorEnd}");
    }
}
