namespace QueryMortgageApplication.Models;

public class House
{
    public long Id { get; init; }
    public required string Address { get; init; }
    public decimal Price { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}
