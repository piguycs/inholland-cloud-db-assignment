using SubmitMortgageApplication.Dto;

namespace SubmitMortgageApplication.Service;

public interface IMortgageApplicationService
{
    /// <returns>Returns the Application ID if created successfully</returns>
    Task<Guid> SubmitAsync(MortgageApplicationReq request,
                           CancellationToken cancellationToken = default);
}