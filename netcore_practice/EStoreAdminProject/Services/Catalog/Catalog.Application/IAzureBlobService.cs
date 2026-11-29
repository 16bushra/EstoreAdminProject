using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application
{
    public interface IAzureBlobService
    {
        Task<(string ImageUrl, string ImageName)> UploadFileAsync(IFormFile file);

        Task DeleteImageAsync(string ImageName);
    }
}
