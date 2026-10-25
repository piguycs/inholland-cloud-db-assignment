using EmailSender.Models;

namespace EmailSender.Service;

public interface IMortgageApplicationService
{
    /// <returns>Returns the result with its application and house, or null if the result was not found</returns>
    Task<MortgageApplicationResult?> GetByIdAsync(Guid resultId,
                                                  CancellationToken cancellationToken = default);
}
