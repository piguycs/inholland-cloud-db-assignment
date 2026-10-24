using Microsoft.EntityFrameworkCore;
using Npgsql;
using SubmitMortgageApplication.Data;
using SubmitMortgageApplication.Dto;
using SubmitMortgageApplication.Exception;
using SubmitMortgageApplication.Models;

namespace SubmitMortgageApplication.Service;

public class MortgageApplicationService(AppDbContext db): IMortgageApplicationService
{
    public async Task<Guid> SubmitAsync(MortgageApplicationReq request, CancellationToken cancellationToken = default)
    {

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