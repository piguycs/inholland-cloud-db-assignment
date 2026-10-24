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
                                  && application.NotificationSentAtUtc == null
                                  && application.ExpiresAtUtc > now)
            .OrderBy(application => application.CreatedAtUtc)
            .ThenBy(application => application.Id)
            .ToListAsync(cancellationToken);
    }
}
