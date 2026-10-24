using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QueryAvailableHouses.Service;

namespace QueryAvailableHouses;

public class QueryAvailableHouses(ILogger<QueryAvailableHouses> logger,
                                 IHouseService service)
{
    [Function("QueryAvailableHouses")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
    {
        logger.LogTrace("Collecting Available Houses");

        var houses = await service.GetAvailableAsync(req.HttpContext.RequestAborted);

        return new OkObjectResult(houses);
    }
}
