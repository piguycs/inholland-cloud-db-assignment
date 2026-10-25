using Microsoft.EntityFrameworkCore;
using QueryMortgageApplication.Data;
using QueryMortgageApplication.Models;

namespace QueryMortgageApplication.Service;

public class MortgageApplicationService(AppDbContext db) : IMortgageApplicationService
{
    public async Task<MortgageApplicationResult?> GetByIdAsync(Guid resultId,
                                                              CancellationToken cancellationToken = default)
    {
        return await db.MortgageApplicationResults
            .AsNoTracking()
            .Include(result => result.MortgageApplication)
            .ThenInclude(application => application.House)
            .SingleOrDefaultAsync(result => result.Id == resultId, cancellationToken);
    }
}
