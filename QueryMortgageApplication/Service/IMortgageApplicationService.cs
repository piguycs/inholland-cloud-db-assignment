using QueryMortgageApplication.Models;

namespace QueryMortgageApplication.Service;

public interface IMortgageApplicationService
{
    Task<MortgageApplicationResult?> GetByIdAsync(Guid resultId,
                                                  CancellationToken cancellationToken = default);
}
