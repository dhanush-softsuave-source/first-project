namespace MonoToMicro.Catalog.Application.Interfaces;

public interface IBlobStorageService
{
    Task EnsureContainerExistsAsync();
    Task<string> UploadImageAsync(string blobName, Stream content, string contentType);
    Task<(Stream Content, string ContentType)?> GetImageAsync(string blobName);
}
