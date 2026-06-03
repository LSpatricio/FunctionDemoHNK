using Azure.Monitor.OpenTelemetry.Exporter;
using FunctionDemoHNK.Infrastructure.Storage;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services.AddOpenTelemetry()
    .UseFunctionsWorkerDefaults()
    .UseAzureMonitorExporter();

//builder.Services.Configure <BlobStorageOptions>(builder.Configuration.GetSection("nombreSeccioneneljson"));
builder.Services.Configure <BlobStorageOptions>(
    options => {
        builder.Configuration.GetSection(BlobStorageOptions.SectionName);
        });


builder.Build().Run();
