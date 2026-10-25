using EmailSender.Models;

namespace EmailSender.Service;

public interface IMortgageApplicationService
{
    /// <returns>Returns the result and its application, or null if the result was not found</returns>
    Task<MortgageApplicationResult?> GetByIdAsync(Guid resultId,
                                                  CancellationToken cancellationToken = default);
}
