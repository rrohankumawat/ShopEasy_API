using Azure.Storage.Blobs;

namespace ShopEasy_API.Services
{
    public interface IBlobStorageService
    {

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
    }
}
