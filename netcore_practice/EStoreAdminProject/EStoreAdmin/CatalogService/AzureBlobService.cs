using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using CatalogModel.Models.ProductModels;
using CatalogModel.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogService
{
    public class AzureBlobService : IAzureBlobService
    {
        private readonly BlobContainerClient _containerClient;

        public AzureBlobService(IConfiguration configuration)
        {
            var connectionString = configuration["AzureBlobStorage:ConnectionString"];
            var containerName = configuration["AzureBlobStorage:ContainerName"];

            _containerClient = new BlobContainerClient(connectionString, containerName);
            _containerClient.CreateIfNotExists(PublicAccessType.Blob);
        }

        public string UploadFile(IFormFile file)
        {
            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

            BlobClient blobClient = _containerClient.GetBlobClient(fileName);

            using var stream = file.OpenReadStream();

            blobClient.UploadAsync(stream, new BlobHttpHeaders
            {
                ContentType = file.ContentType
            });

            return blobClient.Uri.ToString();
        }

        public BlobImage GetImage(string fileName)
        {
            BlobClient blobClient = this._containerClient.GetBlobClient(fileName);

            BlobImage image = new BlobImage()

            {
                FileName = blobClient.Name,
                ImageUrl = blobClient.Uri.ToString(),
                
            };
            
            return image;
        }

       
        public async Task<BlobImage> GetImageAsync(string fileName)
        {
            BlobClient blobClient = this._containerClient.GetBlobClient(fileName);
            BlobImage image = new BlobImage()
            {
                FileName = blobClient.Name,
                ImageUrl = blobClient.Uri.ToString(),
            };
            return image;
        }

        public async Task DeleteImageAsync(string ImageName)
        {
            BlobClient blobClient = _containerClient.GetBlobClient(ImageName);
            await blobClient.DeleteIfExistsAsync();
        }

        public async Task<(string ImageUrl, string ImageName)> UploadFileAsync(IFormFile file)
        {
            string extension = Path.GetExtension(file.FileName);
            string ImageName = $"{Guid.NewGuid()}{extension}";

            BlobClient blobClient = _containerClient.GetBlobClient(ImageName);
            var blobHttpHeader = new BlobHttpHeaders 
            { 
                ContentType = file.ContentType 
            };
            using var stream = file.OpenReadStream();

            await blobClient.UploadAsync(stream, blobHttpHeader);
            return (blobClient.Uri.ToString(), ImageName);
        }
    }
}
