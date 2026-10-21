using SubmitMortgageApplication.Data;
using SubmitMortgageApplication.Dto;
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
        await db.SaveChangesAsync(cancellationToken);

        return application.Id;
    }
}