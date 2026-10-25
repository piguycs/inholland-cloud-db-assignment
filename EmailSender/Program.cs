using Azure.Monitor.OpenTelemetry.Exporter;
using EmailSender.Data;
using EmailSender.Service;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using UserNotifier;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

var sqlConnection = builder.Configuration["PostgresConnectionString"]
                    ?? throw new InvalidOperationException("PostgresConnectionString is missing");

builder.Services.AddDbContext<AppDbContext>(options =>
    options
        .UseNpgsql(sqlConnection)
        .UseSnakeCaseNamingConvention());

builder.Services.AddScoped<IMortgageApplicationService, MortgageApplicationService>();
var queryUrlSetting = builder.Configuration["MortgageApplicationQueryUrl"];
if (!Uri.TryCreate(queryUrlSetting, UriKind.Absolute, out var mortgageApplicationQueryUrl)
    || (mortgageApplicationQueryUrl.Scheme != Uri.UriSchemeHttp
        && mortgageApplicationQueryUrl.Scheme != Uri.UriSchemeHttps))
{
    throw new InvalidOperationException("MortgageApplicationQueryUrl must be an absolute HTTP or HTTPS URL");
}

builder.Services.AddScoped<IUserNotifier>(services => new FakeEmailNotifier(
    services.GetRequiredService<ILogger<FakeEmailNotifier>>(),
    mortgageApplicationQueryUrl));

if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("APPLICATIONINSIGHTS_CONNECTION_STRING")))
{
    builder.Services.AddOpenTelemetry()
        .UseFunctionsWorkerDefaults()
        .UseAzureMonitorExporter();
}

builder.Build().Run();
