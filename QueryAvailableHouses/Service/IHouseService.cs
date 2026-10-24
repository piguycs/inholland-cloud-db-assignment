using QueryAvailableHouses.Models;

namespace QueryAvailableHouses.Service;

public interface IHouseService
{
    /// <returns>Returns the available houses ordered by ID</returns>
    Task<List<House>> GetAvailableAsync(CancellationToken cancellationToken = default);
}
