using Catalog.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Core.ServiceContracts
{
    public interface IBrandService
    {
        Task<List<BrandModel>> GetBrands();

        Task<BrandModel> GetBrandById(Guid Id);

        Task CreateBrand(CreateBrandModel createBrandModel);

        Task UpdateBrand(UpdateBrandModel updateBrandModel);

        Task DeleteBrand(Guid Id);
    }
}