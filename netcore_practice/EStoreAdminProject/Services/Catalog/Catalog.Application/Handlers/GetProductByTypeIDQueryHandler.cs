using Catalog.Application.DTOs.ProductDTOs;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Handlers
{
    public class GetProductByTypeIDQueryHandler : IRequestHandler<GetProductByTypeIDQuery, List<ProductDTO>>
    {
        private readonly ProductRepository _productRepository;

        public GetProductByTypeIDQueryHandler(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<List<ProductDTO>> Handle(GetProductByTypeIDQuery request, CancellationToken cancellationToken)
        {
            List<ProductModel> products
                            = await this._productRepository.Products
                            .Where(p => p.TypeId == request.TypeId).ToListAsync();

            return products.ToProductListMappers();
        }
    }
}
