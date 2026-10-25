using EmailSender.Data;
using EmailSender.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace EmailSender.Queries.Handlers;

public sealed class GetNotificationResultQueryHandler(AppDbContext db)
    : IQueryHandler<GetNotificationResultQuery, MortgageApplicationResult?>
{
    public async ValueTask<MortgageApplicationResult?> Handle(GetNotificationResultQuery query,
        CancellationToken cancellationToken)
    {
        return await db.MortgageApplicationResults
            .AsNoTracking()
            .Include(result => result.MortgageApplication)
            .ThenInclude(application => application.House)
            .SingleOrDefaultAsync(result => result.Id == query.ResultId, cancellationToken);
    }
}