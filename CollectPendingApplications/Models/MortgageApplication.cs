using System.Text.Json.Serialization;

namespace CollectPendingApplications.Models;

public class MortgageApplication
{
    public Guid Id { get; set; }

    public required string Email { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }

    public decimal MonthlyIncome { get; set; }
    public long HouseId { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public bool IsProcessed { get; set; }
}
