using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SubmitMortgageApplication;

// ReSharper disable ClassNeverInstantiated.Global
public class SubmitMortgageApplication(ILogger<SubmitMortgageApplication> logger)
{
    [Function("SubmitMortgageApplication")]
    public IActionResult Run(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req,
        [FromBody] Object request)
    {
        logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions!");
        
    }
}