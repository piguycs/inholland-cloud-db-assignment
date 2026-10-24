using CollectEligibleApplications.Data;
using CollectEligibleApplications.Models;
using Microsoft.EntityFrameworkCore;

namespace CollectEligibleApplications.Service;

public class MortgageApplicationService(AppDbContext db): IMortgageApplicationService
{
    public async Task<IEnumerable<MortgageApplicationResult>> GetEligibleAsync(CancellationToken cancellationToken = default)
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

    public async Task ClearPendingNotificationsAsync(IEnumerable<Guid> resultIds,
                                                     CancellationToken cancellationToken = default)
    {
        var ids = resultIds.ToArray();
        if (ids.Length == 0)
        {
            return;
        }

        await db.MortgageApplicationResults
            .Where(result => ids.Contains(result.Id))
            .ExecuteUpdateAsync(setters => setters.SetProperty(result => result.NotificationPending, false),
                                cancellationToken);
    }
}
