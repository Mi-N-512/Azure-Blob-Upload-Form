using Azure.Storage.Blobs;
namespace WebToBlob.Services;
public class Azure_Blob_Service
{
    private readonly IConfiguration configuration;
    public Azure_Blob_Service(IConfiguration configuration) { this.configuration = configuration; }
    public async Task<string> UploadFileAsync(IFormFile file)
    {
        var client = new BlobServiceClient(StorageSettings.Require(configuration, "ConnectionString"));
        var container = client.GetBlobContainerClient(StorageSettings.Require(configuration, "BlobContainerName"));
        await container.CreateIfNotExistsAsync(Azure.Storage.Blobs.Models.PublicAccessType.None);
        var blob = container.GetBlobClient(Path.GetFileName(file.FileName));
        await using var stream = file.OpenReadStream();
        await blob.UploadAsync(stream, overwrite: true);
        return blob.Uri.ToString();
    }
}
