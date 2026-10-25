using CollectEligibleApplications.Data;
using CollectEligibleApplications.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CollectEligibleApplications.Queries.Handlers;

public sealed class GetEligibleApplicationsQueryHandler(AppDbContext db)
    : IQueryHandler<GetEligibleApplicationsQuery, IEnumerable<MortgageApplicationResult>>
{
    public async ValueTask<IEnumerable<MortgageApplicationResult>> Handle(GetEligibleApplicationsQuery query,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        return await db.MortgageApplicationResults
            .AsNoTracking()
            // index (configured in init.sql) should make this quick even on larger databases
            .Where(application => application.IsEligible
                                  && application.NotificationPending
                                  && application.ExpiresAtUtc > now)
            .OrderBy(application => application.CreatedAtUtc)
            .ThenBy(application => application.Id)
            .ToListAsync(cancellationToken);
    }
}