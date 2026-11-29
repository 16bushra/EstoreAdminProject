using CatalogModel.Models.ProductModels;
using CatalogModel.Models.TypeModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogModel.ServiceContracts
{
    public interface IproductService
    {
        List<ProductListModel> GetProducts();

        void DeleteProduct(Guid id);

        //use this for azure blob storage image
        //Task DeleteProduct(Guid id);

        void CreateProduct(CreateProductModel createproductmodel, string filePath);

        UpdateProductModel EditType(Guid id);

        void UpdateProduct(UpdateProductModel updateproductmodel,string filePath);

        String GetImagePath(Guid Id);
    }
}
