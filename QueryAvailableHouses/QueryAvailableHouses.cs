using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mediator;
using QueryAvailableHouses.Queries;

namespace QueryAvailableHouses;

public class QueryAvailableHouses(ILogger<QueryAvailableHouses> logger,
                                 IMediator mediator)
{
    [Function("QueryAvailableHouses")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
    {
        logger.LogTrace("Collecting Available Houses");

        var houses = await mediator.Send(new GetAvailableHousesQuery(), req.HttpContext.RequestAborted);

        return new OkObjectResult(houses);
    }
}
