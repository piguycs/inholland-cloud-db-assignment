namespace QueryMortgageApplication.Models;

public class MortgageApplicationResult
{
    public Guid Id { get; init; }
    public Guid MortgageApplicationId { get; init; }
    public MortgageApplication MortgageApplication { get; init; } = null!;
    public bool IsEligible { get; init; }
    public bool NotificationPending { get; init; }
    public DateTime ExpiresAtUtc { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}
