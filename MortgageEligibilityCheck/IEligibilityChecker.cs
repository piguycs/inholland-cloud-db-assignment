namespace MortgageEligibilityCheck;

public interface IEligibilityChecker
{
    bool IsEligible(decimal monthlyIncome, decimal housePrice);
}