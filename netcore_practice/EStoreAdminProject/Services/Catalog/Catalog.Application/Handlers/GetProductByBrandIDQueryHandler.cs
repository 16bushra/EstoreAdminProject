using Catalog.Application.DTOs.ProductDTOs;
using Catalog.Application.Queries;
using Microsoft.EntityFrameworkCore;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Catalog.Application.Mappers;

namespace Catalog.Application.Handlers
{
    public class GetProductByBrandIDQueryHandler : IRequestHandler<GetProductByBrandIDQuery, List<ProductDTO>>
    {
        private readonly ProductRepository _productRepository;

        public GetProductByBrandIDQueryHandler(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<List<ProductDTO>> Handle(GetProductByBrandIDQuery request, CancellationToken cancellationToken)
        {
            List<ProductModel> products 
                = await this._productRepository.Products
                .Where(p => p.BrandId == request.BrandId).ToListAsync();
           
            return products.ToProductListMappers();
        }
    }
}
