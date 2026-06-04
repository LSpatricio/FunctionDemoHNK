using Azure.Monitor.OpenTelemetry.Exporter;
using FunctionDemoHNK.Infrastructure.KeyVault;
using FunctionDemoHNK.Infrastructure.Storage;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

//builder.Services.AddOpenTelemetry()
  //  .UseFunctionsWorkerDefaults()
   // .UseAzureMonitorExporter();

builder.Services.AddApplicationInsightsTelemetryWorkerService();

//builder.Services.Configure <BlobStorageOptions>(builder.Configuration.GetSection("nombreSeccioneneljson"));
builder.Services.AddScoped<BlobStorageService>();

builder.Services.Configure <BlobStorageOptions>(
    options => {
        builder.Configuration.GetSection(BlobStorageOptions.SectionName).Bind(options);

     
    }
    
    
    )

    ;

builder.Services.Configure<EncryptionOptions>(builder.Configuration.GetSection(EncryptionOptions.SectionName));

//builder.Services.Configure <EncryptionOptions>(
  //  options => {
  //      builder.Configuration.GetSection(EncryptionOptions.SectionName).Bind(options);
// });

    //Obtención de valores para uso sin di 
    builder.Services
    .AddOptions<BlobStorageOptions>()
    .Bind(builder.Configuration.GetSection(BlobStorageOptions.SectionName))
    .Validate(options => !string.IsNullOrWhiteSpace(options.BlobUri),
        "BlobUri is required")
    .ValidateOnStart();

var opccionesBlob= builder.Configuration.GetSection(BlobStorageOptions.SectionName).Get<BlobStorageOptions>();

builder.Services.AddAzureClients(clientBuilder =>
{
    clientBuilder.AddBlobServiceClient(new Uri(opccionesBlob!.BlobUri));
});



builder.Build().Run();
