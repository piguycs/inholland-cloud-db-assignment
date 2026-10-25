using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mediator;
using QueryMortgageApplication.Queries;

namespace QueryMortgageApplication;

public class QueryMortgageApplication(ILogger<QueryMortgageApplication> logger,
                                      IMediator mediator)
{
    [Function("QueryMortgageApplication")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req,
                                         CancellationToken ct)
    {
        var applicationIds = req.Query["applicationId"];
        if (applicationIds.Count != 1
            || !Guid.TryParse(applicationIds[0], out var resultId)
            || resultId == Guid.Empty)
        {
            return new BadRequestObjectResult("applicationId must be a non-empty GUID");
        }

        logger.LogTrace("Collecting mortgage application result {ResultId}", resultId);

        var result = await mediator.Send(new GetMortgageApplicationResultQuery(resultId), ct);
        if (result is null)
        {
            return new NotFoundObjectResult("Mortgage application result was not found");
        }

        if (result.ExpiresAtUtc <= DateTime.UtcNow)
        {
            return new ObjectResult("This mortgage application result has expired")
            {
                StatusCode = StatusCodes.Status410Gone,
            };
        }

        return new OkObjectResult(new
        {
            result.IsEligible,
            result.ExpiresAtUtc,
            result.CreatedAtUtc,
            Application = new
            {
                result.MortgageApplication.Email,
                result.MortgageApplication.FirstName,
                result.MortgageApplication.LastName,
                result.MortgageApplication.MonthlyIncome,
                House = new
                {
                    result.MortgageApplication.House.Address,
                    result.MortgageApplication.House.Price,
                },
            },
        });
    }
}
