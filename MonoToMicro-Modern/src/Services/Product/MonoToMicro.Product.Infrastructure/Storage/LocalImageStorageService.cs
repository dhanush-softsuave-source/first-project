using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MonoToMicro.Product.Application.Interfaces;

namespace MonoToMicro.Product.Infrastructure.Storage;

public class LocalImageStorageService : IImageStorageService
{
    private static readonly Dictionary<string, string> ContentTypesByExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".webp"] = "image/webp",
        [".gif"] = "image/gif"
    };

    private readonly string _storageRoot;
    private readonly ILogger<LocalImageStorageService> _logger;

    public LocalImageStorageService(
        IConfiguration configuration,
        IHostEnvironment environment,
        ILogger<LocalImageStorageService> logger)
    {
        _logger = logger;
        var configuredPath = configuration["Storage:LocalPath"] ?? Path.Combine("uploads", "product-images");
        _storageRoot = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(environment.ContentRootPath, configuredPath);
    }

    public Task EnsureContainerExistsAsync(CancellationToken ct = default)
    {
        Directory.CreateDirectory(_storageRoot);
        return Task.CompletedTask;
    }

    public async Task<string> UploadImageAsync(string blobName, Stream content, string contentType, CancellationToken ct = default)
    {
        Directory.CreateDirectory(_storageRoot);

        var filePath = GetSafeFilePath(blobName);
        await using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(fileStream, ct);

        return filePath;
    }

    public Task<(Stream Content, string ContentType)?> GetImageAsync(string blobName, CancellationToken ct = default)
    {
        var filePath = GetSafeFilePath(blobName);
        if (!File.Exists(filePath))
            return Task.FromResult<(Stream Content, string ContentType)?>(null);

        var extension = Path.GetExtension(filePath);
        var contentType = ContentTypesByExtension.GetValueOrDefault(extension, "application/octet-stream");
        Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

        return Task.FromResult<(Stream Content, string ContentType)?>((stream, contentType));
    }

    public Task DeleteImageAsync(string blobName, CancellationToken ct = default)
    {
        try
        {
            var filePath = GetSafeFilePath(blobName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to delete local image file {BlobName}.", blobName);
        }

        return Task.CompletedTask;
    }

    private string GetSafeFilePath(string blobName) =>
        Path.Combine(_storageRoot, Path.GetFileName(blobName));
}
