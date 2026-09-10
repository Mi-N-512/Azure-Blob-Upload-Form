using Azure.Storage.Blobs;
namespace WebToBlob.Services
{
    public class Azure_Blob_Service
    {
        private readonly BlobServiceClient _blobServiceClient;
        public Azure_Blob_Service(BlobServiceClient blobServiceClient)
        {
            _blobServiceClient = blobServiceClient;
        }

        public async Task<string> UploadFileAsync(IFormFile file, string containerName)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync();
            var blobClient = containerClient.GetBlobClient(file.FileName);

            await using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream,true);
            }

            return blobClient.Uri.ToString();

        }

    }
}
