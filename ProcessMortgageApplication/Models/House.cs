namespace ProcessMortgageApplication.Models;

public class House
{
    public long Id { get; set; }

    public required string Address { get; set; }
    public decimal Price { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
