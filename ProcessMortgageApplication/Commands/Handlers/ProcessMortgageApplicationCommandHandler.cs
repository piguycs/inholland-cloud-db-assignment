using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MortgageEligibilityCheck;
using ProcessMortgageApplication.Data;
using ProcessMortgageApplication.Models;

namespace ProcessMortgageApplication.Commands.Handlers;

public sealed class ProcessMortgageApplicationCommandHandler(AppDbContext db,
                                                            IEligibilityChecker eligibilityChecker,
                                                            ILogger<ProcessMortgageApplicationCommandHandler> logger)
    : ICommandHandler<ProcessMortgageApplicationCommand>
{
    public async ValueTask<Unit> Handle(ProcessMortgageApplicationCommand command,
                                       CancellationToken cancellationToken)
    {
        var application = await db.MortgageApplications
            .Include(application => application.House)
            .SingleOrDefaultAsync(application => application.Id == command.ApplicationId, cancellationToken)
            ?? throw new InvalidOperationException($"Mortgage application {command.ApplicationId} was not found");

        if (application.IsProcessed)
        {
            return Unit.Value;
        }

        var isEligible = eligibilityChecker.IsEligible(application.MonthlyIncome, application.House.Price);

        logger.LogInformation("Mortgage application {ApplicationId} eligibility: {IsEligible}",
                              application.Id, isEligible);

        var createdAtUtc = DateTime.UtcNow;
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Amsterdam");
        var expiresAtLocal = TimeZoneInfo.ConvertTimeFromUtc(createdAtUtc, timeZone).Date.AddDays(1);

        var result = new MortgageApplicationResult
        {
            MortgageApplicationId = application.Id,
            IsEligible = isEligible,
            NotificationPending = true,
            CreatedAtUtc = createdAtUtc,
            ExpiresAtUtc = TimeZoneInfo.ConvertTimeToUtc(expiresAtLocal, timeZone)
        };

        db.MortgageApplicationResults.Add(result);
        application.IsProcessed = true;

        // Save the result and processed flag in the same database transaction.
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
