using Azure.Storage.Blobs;

namespace ShopEasy_API.Services
{
    public interface IBlobStorageService
    {
        Task<string> UploadImageFile(IFormFile file, CancellationToken ct = default);
    }
    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobContainerClient _blobContainerClient;
        public BlobStorageService(IConfiguration config)
        {
            var connectionstring = config["StorageClient:ConnectionString"];
            var containername = config["StorageClient:ContainerName"];

            var blobstorageclient = new BlobServiceClient(connectionstring);

            _blobContainerClient = blobstorageclient.GetBlobContainerClient(containername);

            _blobContainerClient.CreateIfNotExists(Azure.Storage.Blobs.Models.PublicAccessType.Blob);
        }


        public async Task<string> UploadImageFile(IFormFile file, CancellationToken ct = default)
        {
            var id = Guid.NewGuid();
            var extension = Path.GetExtension(file.FileName);

            var filename = $"{id}{extension}";

            await using var stream = file.OpenReadStream();

            var blobclient = _blobContainerClient.GetBlobClient(filename);

            await blobclient.UploadAsync(stream, ct);

            return filename;
        }
    }
}
