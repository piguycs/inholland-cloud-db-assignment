using Microsoft.EntityFrameworkCore;
using QueryAvailableHouses.Data;
using QueryAvailableHouses.Models;

namespace QueryAvailableHouses.Service;

public class HouseService(AppDbContext db): IHouseService
{
    public async Task<IEnumerable<House>> GetAvailableAsync(CancellationToken cancellationToken = default)
    {
        return await db.Houses
            .AsNoTracking()
            .OrderBy(house => house.Id)
            .ToListAsync(cancellationToken);
    }
}
