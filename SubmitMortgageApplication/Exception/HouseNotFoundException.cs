namespace SubmitMortgageApplication.Exception;

public sealed class HouseNotFoundException(long houseId, System.Exception inner)
    : System.Exception($"House {houseId} does not exist", inner);