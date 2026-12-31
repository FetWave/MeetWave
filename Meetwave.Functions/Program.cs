using Azure.Monitor.OpenTelemetry.Exporter;
using MeetWave.Data;
using MeetWave.Services;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.EntityFrameworkCore;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("APPLICATIONINSIGHTS_CONNECTION_STRING")))
{
    builder.Services.AddOpenTelemetry()
        .UseFunctionsWorkerDefaults()
        .UseAzureMonitorExporter();
}

builder.Services.AddSingleton<IEmailSender, SMTPEmailSender>();

builder.Services.AddDbContext<MeetWaveContext>(options =>
    options.UseSqlServer(builder.Configuration["Database"]),
    ServiceLifetime.Transient,
    ServiceLifetime.Transient);

builder.Build().Run();
