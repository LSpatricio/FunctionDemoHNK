using Azure.Monitor.OpenTelemetry.Exporter;
using FunctionDemoHNK.Infrastructure.KeyVault;
using FunctionDemoHNK.Infrastructure.Storage;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.Extensions.Configuration;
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
        builder.Configuration.GetSection(BlobStorageOptions.SectionName).Bind(options);
    });

builder.Services.Configure <EncryptionOptions>(
    options => {
        builder.Configuration.GetSection(EncryptionOptions.SectionName).Bind(options);
    });

builder.Services.AddScoped<BlobStorageService>();

builder.Build().Run();
