using Catalog.Application.Commands;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Handlers
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly ProductRepository _productRepository;

        public UpdateProductCommandHandler(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            ProductModel productModel = this._productRepository.Products.Where(e => e.Id == request.Id).FirstOrDefault();

            if (productModel == null)
                throw new ArgumentException("Product not found");

            productModel.ProductName = request.ProductName;
            productModel.ProductDescription = request.ProductDescription;
            productModel.BrandId = request.BrandId;
            productModel.TypeId = request.TypeId;
            productModel.imageFilepath = request.imageFilepath;
            productModel.ProductCost = request.ProductCost;
            productModel.GST = request.GST;

            this._productRepository.Products.Update(productModel);
            await this._productRepository.SaveChangesAsync();
            return true;
        }
    }
}
