using SubmitMortgageApplication.Dto;

namespace SubmitMortgageApplication.Service;

public interface IMortgageApplicationService
{
    Task<Guid> SubmitAsync(MortgageApplicationReq request,
                           CancellationToken cancellationToken = default);
}