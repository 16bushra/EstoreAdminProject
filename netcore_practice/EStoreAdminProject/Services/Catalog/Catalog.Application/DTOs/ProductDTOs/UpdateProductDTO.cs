using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.DTOs.ProductDTOs
{
    public record UpdateProductDTO
   (
        Guid Id,
        string ProductName,
        string ProductDescription,
        Guid BrandId,
        Guid TypeId,
        string imageFilepath,
        int ProductCost,
        int GST
    );
}
