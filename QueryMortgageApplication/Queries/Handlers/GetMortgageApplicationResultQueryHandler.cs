using Mediator;
using Microsoft.EntityFrameworkCore;
using QueryMortgageApplication.Data;
using QueryMortgageApplication.Models;

namespace QueryMortgageApplication.Queries.Handlers;

public sealed class GetMortgageApplicationResultQueryHandler(AppDbContext db)
    : IQueryHandler<GetMortgageApplicationResultQuery, MortgageApplicationResult?>
{
    public async ValueTask<MortgageApplicationResult?> Handle(GetMortgageApplicationResultQuery query,
        CancellationToken cancellationToken)
    {
        return await db.MortgageApplicationResults
            .AsNoTracking()
            .Include(result => result.MortgageApplication)
            .ThenInclude(application => application.House)
            .SingleOrDefaultAsync(result => result.Id == query.ResultId, cancellationToken);
    }
}