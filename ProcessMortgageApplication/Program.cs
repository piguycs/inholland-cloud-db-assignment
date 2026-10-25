using Azure.Monitor.OpenTelemetry.Exporter;
using Mediator;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MortgageEligibilityCheck;
using ProcessMortgageApplication.Data;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

var sqlConnection = builder.Configuration["PostgresConnectionString"]
                    ?? throw new InvalidOperationException("PostgresConnectionString is missing");

builder.Services.AddDbContext<AppDbContext>(options =>
    options
        .UseNpgsql(sqlConnection)
        .UseSnakeCaseNamingConvention());

builder.Services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Scoped);
builder.Services.AddScoped<IEligibilityChecker, EligibilityChecker>();

if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("APPLICATIONINSIGHTS_CONNECTION_STRING")))
{
    builder.Services.AddOpenTelemetry()
        .UseFunctionsWorkerDefaults()
        .UseAzureMonitorExporter();
}

builder.Build().Run();
