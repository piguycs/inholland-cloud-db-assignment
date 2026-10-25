using CollectEligibleApplications.Data;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CollectEligibleApplications.Commands.Handlers;

public sealed class ClearPendingNotificationsCommandHandler(AppDbContext db)
    : ICommandHandler<ClearPendingNotificationsCommand>
{
    public async ValueTask<Unit> Handle(ClearPendingNotificationsCommand command,
                                       CancellationToken cancellationToken)
    {
        if (command.ResultIds.Length == 0)
        {
            return Unit.Value;
        }

        await db.MortgageApplicationResults
            .Where(result => command.ResultIds.Contains(result.Id))
            .ExecuteUpdateAsync(setters => setters.SetProperty(result => result.NotificationPending, false),
                                cancellationToken);
        return Unit.Value;
    }
}
