using Catalog.Application.DTOs.ProductDTOs;
using Catalog.Application.DTOs.TypeDTOs;
using Catalog.Core.Models;
using CatalogModel.Models.TypeModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Mappers
{
    public static class Productmapper
    {
        public static List<ProductDTO> ToProductListMappers(this List<ProductModel> productModels)
        {
            List<ProductDTO> productDTOs = null;

            if (productModels != null)
            {
                productDTOs = new List<ProductDTO>();

                foreach (var productModel in productModels)
                {
                    productDTOs.Add(ToProductMappers(productModel));
                }
            }
            return productDTOs;


        }

        public static ProductDTO ToProductMappers(this ProductModel product)
        {
            ProductDTO productDTO = null;
            if (product != null)
            {
                productDTO = new ProductDTO
                (
                    product.Id,
                    product.ProductName,
                    product.ProductDescription,
                    product.TypeId,
                    product.BrandId,
                    product.imageFilepath,
                    product.ProductCost,
                    product.GST,
                    product.ProductTotalCost
                );
            }
            return productDTO;
        }
    }

}
