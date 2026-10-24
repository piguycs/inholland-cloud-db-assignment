namespace CollectEligibleApplications.Models;

public class MortgageApplicationResult
{
    public Guid Id { get; init; }
    public Guid MortgageApplicationId { get; init; }

    public bool IsEligible { get; init; }

    public DateTime? NotificationSentAtUtc { get; init; }
    public DateTime ExpiresAtUtc { get; init; }

    public DateTime CreatedAtUtc { get; init; }
}
