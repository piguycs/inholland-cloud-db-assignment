using CollectEligibleApplications.Models;

namespace CollectEligibleApplications.Service;

public interface IMortgageApplicationService
{
    /// <returns>Returns eligible, unexpired applications awaiting notification, ordered by creation time</returns>
    Task<IEnumerable<MortgageApplicationResult>> GetEligibleAsync(CancellationToken cancellationToken = default);
}
