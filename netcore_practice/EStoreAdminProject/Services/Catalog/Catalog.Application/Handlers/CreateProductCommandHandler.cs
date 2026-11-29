using Catalog.Application.Commands;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Handlers
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly ProductRepository _productRepository;

        public CreateProductCommandHandler(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            ProductModel productModel = new ProductModel()
            {
                Id = Guid.NewGuid(),
                ProductName = request.ProductName,
                ProductDescription = request.ProductDescription,
                BrandId = request.BrandId,
                TypeId = request.TypeId,
                imageFilepath = request.imageFilepath,
                ProductCost = request.ProductCost,
                GST = request.GST,
                ProductTotalCost = CreateTotalCost(request.GST,request.ProductCost)

            };
            this._productRepository.Products.Add(productModel);
            await this._productRepository.SaveChangesAsync(cancellationToken);
            return productModel.Id;
        }

        /// <summary>
        /// This Method is used to Create a GST for the product
        /// </summary>
        /// <param name="gST"></param>
        /// <param name="productCost"></param>
        /// <returns></returns>
        private int CreateTotalCost(int gST, int productCost)
        {
            return productCost + ((productCost * gST) / 100);
        }
    }
}
