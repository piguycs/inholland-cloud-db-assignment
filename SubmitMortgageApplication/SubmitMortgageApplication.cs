using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SubmitMortgageApplication.Dto;
using SubmitMortgageApplication.Exception;
using SubmitMortgageApplication.Service;

namespace SubmitMortgageApplication;

public class SubmitMortgageApplication(ILogger<SubmitMortgageApplication> logger,
                                       IMortgageApplicationService service)
{
    [Function("SubmitMortgageApplication")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req,
                                        CancellationToken ct)
    {
        logger.LogTrace("Collecting Mortgage Application");

        if (!req.HasJsonContentType())
        {
            return new UnsupportedMediaTypeResult();
        }

        MortgageApplicationReq? dto;
        try
        {
            dto = await req.ReadFromJsonAsync<MortgageApplicationReq>(ct);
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
            var applicationId = await service.SubmitAsync(dto, ct);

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
