namespace CollectEligibleApplications.Models;

public class MortgageApplicationResult
{
    public Guid Id { get; set; }
    public Guid MortgageApplicationId { get; set; }

    public bool IsEligible { get; set; }

    public DateTime? NotificationSentAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
