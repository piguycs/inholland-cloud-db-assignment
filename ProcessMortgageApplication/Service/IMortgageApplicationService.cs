using ProcessMortgageApplication.Models;

namespace ProcessMortgageApplication.Service;

public interface IMortgageApplicationService
{
    Task<MortgageApplication?> GetByIdAsync(Guid applicationId,
                                            CancellationToken cancellationToken = default);

    Task MarkAsProcessedAsync(MortgageApplication application,
                              MortgageApplicationResult result,
                              CancellationToken cancellationToken = default);
}
