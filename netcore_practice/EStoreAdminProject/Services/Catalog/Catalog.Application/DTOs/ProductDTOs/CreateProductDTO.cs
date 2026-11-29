using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.DTOs.ProductDTOs
{
    public record CreateProductDTO
    (
        string ProductName,
        string ProductDescription,
        Guid BrandId,
        Guid TypeId,
        string imageFilepath,
        int ProductCost,
        int GST
        
    );
}
