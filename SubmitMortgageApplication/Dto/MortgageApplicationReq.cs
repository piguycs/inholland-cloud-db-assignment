namespace SubmitMortgageApplication.Dto;

public record MortgageApplicationReq
{
    public required string Email { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required decimal MonthlyIncome { get; init; }
    public required long HouseId { get; init; }
}