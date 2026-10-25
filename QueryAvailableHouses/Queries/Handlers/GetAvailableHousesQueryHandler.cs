using Mediator;
using Microsoft.EntityFrameworkCore;
using QueryAvailableHouses.Data;
using QueryAvailableHouses.Models;

namespace QueryAvailableHouses.Queries.Handlers;

public sealed class GetAvailableHousesQueryHandler(AppDbContext db)
    : IQueryHandler<GetAvailableHousesQuery, IEnumerable<House>>
{
    public async ValueTask<IEnumerable<House>> Handle(GetAvailableHousesQuery query,
        CancellationToken cancellationToken)
    {
        return await db.Houses
            .AsNoTracking()
            .OrderBy(house => house.Id)
            .ToListAsync(cancellationToken);
    }
}