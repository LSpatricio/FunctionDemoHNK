using Azure.Identity;
using Azure.Storage.Blobs;
using FunctionDemoHNK.Application;
using FunctionDemoHNK.Infrastructure.KeyVault;
using FunctionDemoHNK.Infrastructure.Storage;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace FunctionDemoHNK.Funtions;

public class EncryptBlobFunction
{
    private readonly ILogger<EncryptBlobFunction> _logger;
    private readonly BlobStorageOptions _blobStorageOptions;
    private readonly BlobStorageService _blobService;
    private readonly EncryptionOptions _encryptionOptions;
    private readonly BlobServiceClient _blobServiceClient;


    public EncryptBlobFunction(ILogger<EncryptBlobFunction> logger, IOptions<BlobStorageOptions> blobStorageOptions, IOptions<EncryptionOptions> encryptionOptions, BlobStorageService blobService, BlobServiceClient blobServiceClient)
    {
        _logger = logger;
        _blobStorageOptions = blobStorageOptions.Value;
        _encryptionOptions = encryptionOptions.Value;
        _blobService = blobService;
        _blobServiceClient = blobServiceClient;
    }

    [Function(nameof(EncryptBlobFunction))]
    public async Task Run([BlobTrigger("%BlobStorage:ContenedorOrigenEncriptacion%/{name}", Connection = "AzureWebJobsStorage")] Stream stream, string name,IDictionary<string, string> metaData)
    {
        try

        {
           // BlobServiceClient blobServiceClient = new BlobServiceClient(_blobService.CadCone);
           // var blobServiceClient = new BlobServiceClient(
    //new Uri("https://sthnkproyectodemodev.blob.core.windows.net"),
    //new DefaultAzureCredential());

            if (metaData.ContainsKey("Encriptado") && metaData["Encriptado"] == "Si")
            {
                _logger.LogInformation($"El archivo {name} ya está encriptado.");
                return;
            }

            //Se crea un stream que sea el contenido encryptado
            using (MemoryStream encryptedStream = new MemoryStream())
            {

                // Crear el cliente de Blob Service
                Console.WriteLine(_encryptionOptions.PublicKeySecretName);
                string pgpKey = Encoding.UTF8.GetString(Convert.FromBase64String(_encryptionOptions.PublicKeySecretName));

                // Convertir a MemoryStream (si necesitas trabajar con stream)
                using (MemoryStream lectorStream = new MemoryStream(Encoding.UTF8.GetBytes(pgpKey)))
                {
                    PgpPublicKey publicKey = EncryptionService.ReadPublicKey(lectorStream);
                    await EncryptionService.EncryptCsvToStream(stream, encryptedStream, publicKey, name);
                }
                //Subir archivo a otro contenedor
                BlobClient blobEncriptado = await _blobService.UploadBlobAsync(encryptedStream, _blobServiceClient, $"{name}.pgp", _blobStorageOptions.ContenedorDestinoEncriptacion);

                IDictionary<string, string> metaDataBlob = await _blobService.ObtenerMetadata(blobEncriptado);

                metaDataBlob.Add("EnviadoSFTP", "No");

                await blobEncriptado.SetMetadataAsync(metaDataBlob);
            }

            //Ajuste al metadato del csv origen
            BlobClient blobCSVBase = await _blobService.ObtenerBlob(_blobServiceClient, _blobStorageOptions.ContenedorOrigenEncriptacion, name);

            IDictionary<string, string> metaDataBlobCSVBase = await _blobService.ObtenerMetadata(blobCSVBase);

            if (metaDataBlobCSVBase.ContainsKey("Encriptado"))
            {
                // Si ya existe, actualiza el valor de "Encriptado"
                metaDataBlobCSVBase["Encriptado"] = "Si";
            }
            else
            {
                // Si no existe, agregar la clave "Encriptado" con el valor "Si"
                metaDataBlobCSVBase.Add("Encriptado", "Si");

            }
            await blobCSVBase.SetMetadataAsync(metaDataBlobCSVBase);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error: {Message}", ex.Message);
        }
    }
}