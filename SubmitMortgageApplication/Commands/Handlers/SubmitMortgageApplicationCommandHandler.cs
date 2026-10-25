using Mediator;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SubmitMortgageApplication.Data;
using SubmitMortgageApplication.Exception;
using SubmitMortgageApplication.Models;

namespace SubmitMortgageApplication.Commands.Handlers;

public sealed class SubmitMortgageApplicationCommandHandler(AppDbContext db)
    : ICommandHandler<SubmitMortgageApplicationCommand, Guid>
{
    public async ValueTask<Guid> Handle(SubmitMortgageApplicationCommand command,
                                       CancellationToken cancellationToken)
    {
        var request = command.Request;
        var application = new MortgageApplication
        {
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            MonthlyIncome = request.MonthlyIncome,
            HouseId = request.HouseId,
        };

        db.MortgageApplications.Add(application);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.ForeignKeyViolation,
                ConstraintName: "mortgage_applications_house_id_fkey"
            })
        {
            throw new HouseNotFoundException(request.HouseId, ex);
        }

        return application.Id;
    }
}
