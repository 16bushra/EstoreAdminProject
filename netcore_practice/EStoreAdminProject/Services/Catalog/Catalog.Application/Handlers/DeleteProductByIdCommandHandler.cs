using Catalog.Application.Commands;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Handlers
{
    public class DeleteProductByIdCommandHandler : IRequestHandler<DeleteProductByIdCommand, bool>
    {
        private readonly ProductRepository _productRepository;

        public DeleteProductByIdCommandHandler( ProductRepository productRepository)
        {
           _productRepository = productRepository;
        }
        public async Task<bool> Handle(DeleteProductByIdCommand request, CancellationToken cancellationToken)
        {
            ProductModel productModel = await this._productRepository.Products.Where(e => e.Id == request.Id).FirstOrDefaultAsync();

            if(productModel == null)
            {
                throw new Exception("Product Model is not available based on the Id");
            }
            this._productRepository.Products.Remove(productModel);
            await this._productRepository.SaveChangesAsync();
            return true;
        }
    }
}
