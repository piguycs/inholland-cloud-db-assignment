using CollectPendingApplications.Data;
using CollectPendingApplications.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CollectPendingApplications.Queries.Handlers;

public sealed class GetPendingApplicationsQueryHandler(AppDbContext db)
    : IQueryHandler<GetPendingApplicationsQuery, IEnumerable<MortgageApplication>>
{
    public async ValueTask<IEnumerable<MortgageApplication>> Handle(GetPendingApplicationsQuery query,
        CancellationToken cancellationToken)
    {
        return await db.MortgageApplications
            .AsNoTracking()
            .Where(application => !application.IsProcessed)
            .OrderBy(application => application.CreatedAtUtc)
            .ThenBy(application => application.Id)
            .ToListAsync(cancellationToken);
    }
}