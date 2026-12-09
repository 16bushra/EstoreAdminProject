
using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;

namespace Catalog.Application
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
