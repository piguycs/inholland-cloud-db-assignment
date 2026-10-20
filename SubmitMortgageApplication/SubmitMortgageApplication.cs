using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SubmitMortgageApplication.Dto;

namespace SubmitMortgageApplication;

// ReSharper disable ClassNeverInstantiated.Global
public class SubmitMortgageApplication(ILogger<SubmitMortgageApplication> logger)
{
    [Function("SubmitMortgageApplication")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        logger.LogTrace("Collecting Mortgage Application");

        if (!req.HasJsonContentType())
        {
            return new UnsupportedMediaTypeResult();
        }

        MortgageApplicationReq? dto;
        try
        {
            dto = await req.ReadFromJsonAsync<MortgageApplicationReq>();
        }
        catch (JsonException)
        {
            return new BadRequestObjectResult("Invalid JSON body");
        }

        if (dto is null)
        {
            return new BadRequestObjectResult("Invalid JSON body");
        }
        
        return new OkObjectResult(dto);
    }
}
