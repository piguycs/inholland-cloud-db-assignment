using CollectPendingApplications.Models;

namespace CollectPendingApplications.Service;

public interface IMortgageApplicationService
{
    /// <returns>Returns the pending applications ordered by creation time</returns>
    Task<IEnumerable<MortgageApplication>> GetPendingAsync(CancellationToken cancellationToken = default);
}
