using CatalogModel.Models.BrandModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogModel.ServiceContracts
{
    public interface IBrandService
    {
        List<BrandModel> GetBrands();
        void CreateBrand(CreateBrandModel model);

        void DeleteBrand(Guid id);

        UpdateBrandModel GetBrandByID(Guid id);

        void UpdateBrand(UpdateBrandModel model);

        string GetBrandNameByID(Guid id);
    }
}
