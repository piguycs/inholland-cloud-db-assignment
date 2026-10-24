using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SubmitMortgageApplication.Dto;
using SubmitMortgageApplication.Exception;
using SubmitMortgageApplication.Service;

namespace SubmitMortgageApplication;

public class SubmitMortgageApplication(ILogger<SubmitMortgageApplication> logger,
                                       IMortgageApplicationService service)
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

        try
        {
            var applicationId = await service.SubmitAsync(dto);

            return new OkObjectResult(new
            {
                Response = "Your application has been submitted",
                ApplicationId = applicationId,
            });
        }
        catch (HouseNotFoundException ex)
        {
            return new NotFoundObjectResult(ex.Message);
        }
    }
}
