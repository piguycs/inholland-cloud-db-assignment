namespace QueryMortgageApplication.Models;

public class MortgageApplication
{
    public Guid Id { get; init; }
    public required string Email { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public decimal MonthlyIncome { get; init; }
    public long HouseId { get; init; }
    public House House { get; init; } = null!;
    public DateTime CreatedAtUtc { get; init; }
    public bool IsProcessed { get; init; }
}
