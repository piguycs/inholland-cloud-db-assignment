using Microsoft.EntityFrameworkCore;
using ProcessMortgageApplication.Data;
using ProcessMortgageApplication.Models;

namespace ProcessMortgageApplication.Service;

public class MortgageApplicationService(AppDbContext db): IMortgageApplicationService
{
    public async Task<MortgageApplication?> GetByIdAsync(Guid applicationId,
                                                       CancellationToken cancellationToken = default)
    {
        return await db.MortgageApplications
            .Include(application => application.House)
            .SingleOrDefaultAsync(application => application.Id == applicationId, cancellationToken);
    }

    public async Task MarkAsProcessedAsync(MortgageApplication application,
                                          CancellationToken cancellationToken = default)
    {
        application.IsProcessed = true;
        await db.SaveChangesAsync(cancellationToken);
    }
}
