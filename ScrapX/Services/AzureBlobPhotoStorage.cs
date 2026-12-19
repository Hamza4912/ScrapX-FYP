using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.Extensions.Options;

namespace ScrapX.Services;

public class AzureBlobStorageOptions
{
    public string ConnectionString { get; set; } = "";
    public string ContainerName { get; set; } = "business-photos";
}

public interface IPhotoStorage
{
    Task<string> UploadBusinessPhotoAsync(int businessId, IFormFile file, CancellationToken cancellationToken);
}

public class AzureBlobPhotoStorage(
    IOptions<AzureBlobStorageOptions> options,
    ILogger<AzureBlobPhotoStorage> logger) : IPhotoStorage
{
    private readonly AzureBlobStorageOptions _options = options.Value;

    public async Task<string> UploadBusinessPhotoAsync(
        int businessId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ConnectionString))
            throw new InvalidOperationException("Azure Blob Storage is not configured.");

        var container = new BlobContainerClient(_options.ConnectionString, _options.ContainerName);
        await container.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var blobName = $"businesses/{businessId}/{Guid.NewGuid():N}{extension}";
        var blob = container.GetBlobClient(blobName);

        await using var stream = file.OpenReadStream();
        await blob.UploadAsync(stream, new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders { ContentType = file.ContentType }
        }, cancellationToken);

        logger.LogInformation("Uploaded business photo for business {BusinessId} as {BlobName}", businessId, blobName);
        return blob.CanGenerateSasUri
            ? blob.GenerateSasUri(BlobSasPermissions.Read, DateTimeOffset.UtcNow.AddDays(1)).ToString()
            : blob.Uri.ToString();
    }
}
