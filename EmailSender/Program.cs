using Azure.Monitor.OpenTelemetry.Exporter;
using EmailSender.Data;
using Mediator;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using UserNotifier;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

var sqlConnection = builder.Configuration["SqlServerConnectionString"]
                    ?? throw new InvalidOperationException("SqlServerConnectionString is missing");

builder.Services.AddDbContext<AppDbContext>(options =>
    options
        .UseSqlServer(sqlConnection)
        .UseSnakeCaseNamingConvention());

builder.Services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Scoped);
var queryUrlSetting = builder.Configuration["MortgageApplicationQueryUrl"];
if (!Uri.TryCreate(queryUrlSetting, UriKind.Absolute, out var mortgageApplicationQueryUrl)
    || (mortgageApplicationQueryUrl.Scheme != Uri.UriSchemeHttp
        && mortgageApplicationQueryUrl.Scheme != Uri.UriSchemeHttps))
{
    throw new InvalidOperationException("MortgageApplicationQueryUrl must be an absolute HTTP or HTTPS URL");
}

builder.Services.AddScoped<IUserNotifier>(services => new FakeEmailNotifier(mortgageApplicationQueryUrl));

if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("APPLICATIONINSIGHTS_CONNECTION_STRING")))
{
    builder.Services.AddOpenTelemetry()
        .UseFunctionsWorkerDefaults()
        .UseAzureMonitorExporter();
}

builder.Build().Run();
