namespace MonoToMicro.Product.Application.Interfaces;

public interface IImageStorageService
{
    Task EnsureContainerExistsAsync(CancellationToken ct = default);
    Task<string> UploadImageAsync(string blobName, Stream content, string contentType, CancellationToken ct = default);
    Task<(Stream Content, string ContentType)?> GetImageAsync(string blobName, CancellationToken ct = default);
    Task DeleteImageAsync(string blobName, CancellationToken ct = default);
}
