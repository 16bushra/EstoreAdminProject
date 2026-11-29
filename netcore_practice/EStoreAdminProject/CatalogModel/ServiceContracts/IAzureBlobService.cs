using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogModel.ServiceContracts
{
    public interface IAzureBlobService
    {
       Task<(string ImageUrl, string ImageName)> UploadFileAsync(IFormFile file);

        Task DeleteImageAsync(string ImageName);
    }
}
