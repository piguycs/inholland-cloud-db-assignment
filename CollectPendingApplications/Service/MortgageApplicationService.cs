using Microsoft.EntityFrameworkCore;
using CollectPendingApplications.Data;
using CollectPendingApplications.Models;

namespace CollectPendingApplications.Service;

public class MortgageApplicationService(AppDbContext db): IMortgageApplicationService
{
    public async Task<List<MortgageApplication>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        return await db.MortgageApplications
            .AsNoTracking()
            .Where(application => !application.IsProcessed)
            .OrderBy(application => application.CreatedAtUtc)
            .ThenBy(application => application.Id)
            .ToListAsync(cancellationToken);
    }
}
