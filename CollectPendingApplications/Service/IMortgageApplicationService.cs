using CollectPendingApplications.Models;

namespace CollectPendingApplications.Service;

public interface IMortgageApplicationService
{
    /// <returns>Returns the pending applications ordered by creation time</returns>
    Task<List<MortgageApplication>> GetPendingAsync(CancellationToken cancellationToken = default);
}
