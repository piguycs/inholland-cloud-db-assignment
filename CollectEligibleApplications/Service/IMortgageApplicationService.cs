using CollectEligibleApplications.Models;

namespace CollectEligibleApplications.Service;

public interface IMortgageApplicationService
{
    /// <returns>Returns eligible, unexpired applications awaiting notification, ordered by creation time</returns>
    Task<IEnumerable<MortgageApplicationResult>> GetEligibleAsync(CancellationToken cancellationToken = default);

    /// <summary>Clears pending flags before returning results to the notification queue output binding.</summary>
    Task ClearPendingNotificationsAsync(IEnumerable<Guid> resultIds, CancellationToken cancellationToken = default);
}
