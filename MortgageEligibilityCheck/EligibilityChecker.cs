namespace MortgageEligibilityCheck;

public class EligibilityChecker(int termYears = 10) : IEligibilityChecker
{
    public bool IsEligible(decimal monthlyIncome, decimal housePrice)
    {
        var speculateRent = housePrice / (termYears * 12);
        var speculateExpenses = monthlyIncome * (decimal)0.10;
        
        var isEligible = speculateRent + speculateExpenses < monthlyIncome;
        
        return isEligible;
    }
}