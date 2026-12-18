using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MonoToMicro.Catalog.Application.Interfaces;
using MonoToMicro.Contracts.Constants;

namespace MonoToMicro.Catalog.Infrastructure.Storage;

public class AzureBlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly ILogger<AzureBlobStorageService> _logger;

    public AzureBlobStorageService(IConfiguration configuration, ILogger<AzureBlobStorageService> logger)
    {
        _logger = logger;
        var connectionString = configuration.GetConnectionString("AzureStorage") ?? "UseDevelopmentStorage=true";
        _blobServiceClient = new BlobServiceClient(connectionString);
    }

    private BlobContainerClient GetContainerClient() =>
        _blobServiceClient.GetBlobContainerClient(StorageContainerNames.ProductImages);

    public async Task EnsureContainerExistsAsync()
    {
        try
        {
            var containerClient = GetContainerClient();
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not ensure Azure Blob container exists. Verify Azurite is running.");
        }
    }

    public async Task<string> UploadImageAsync(string blobName, Stream content, string contentType)
    {
        var containerClient = GetContainerClient();
        await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

        var blobClient = containerClient.GetBlobClient(blobName);
        await blobClient.UploadAsync(content, new BlobHttpHeaders { ContentType = contentType });
        return blobClient.Uri.ToString();
    }

    public async Task<(Stream Content, string ContentType)?> GetImageAsync(string blobName)
    {
        try
        {
            var containerClient = GetContainerClient();
            var blobClient = containerClient.GetBlobClient(blobName);

            if (!await blobClient.ExistsAsync())
                return null;

            var download = await blobClient.DownloadStreamingAsync();
            return (download.Value.Content, download.Value.Details.ContentType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve blob {BlobName} from Azure Storage.", blobName);
            return null;
        }
    }
}
