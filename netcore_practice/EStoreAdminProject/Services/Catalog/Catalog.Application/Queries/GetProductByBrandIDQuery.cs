using Catalog.Application.DTOs.ProductDTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Queries
{
    public record GetProductByBrandIDQuery(Guid BrandId) : IRequest<List<ProductDTO>>
    {
    }
}
