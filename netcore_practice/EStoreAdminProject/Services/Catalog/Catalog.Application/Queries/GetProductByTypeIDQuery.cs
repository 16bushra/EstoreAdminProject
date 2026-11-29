using Catalog.Application.DTOs.ProductDTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Queries
{
    public record GetProductByTypeIDQuery(Guid TypeId) : IRequest<List<ProductDTO>>
    {

    }
}
