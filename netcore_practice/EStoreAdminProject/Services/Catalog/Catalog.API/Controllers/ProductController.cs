using Catalog.Application.Commands;
using Catalog.Application.DTOs.ProductDTOs;
using Catalog.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Catalog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ProductController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        [HttpGet]
        [Route("GetAllProducts")]
        public async Task<IActionResult> GetAllproducts()
        {
            var query = new GetAllProductQuery();

            var result = await this._mediator.Send(query);

            return Ok(result);
        }

        [HttpPost]
        [Route("CreateProduct")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateProduct(CreateProductDTO request)
        {
            
            {
                var command = new CreateProductCommand();
                command.ProductName = request.ProductName;
                command.ProductDescription = request.ProductDescription;
                command.BrandId = request.BrandId;
                command.TypeId = request.TypeId;
                command.imageFilepath = request.imageFilepath;
                command.ProductCost = request.ProductCost;
                command.GST = request.GST;

                var result = await this._mediator.Send(command);
                return Ok(result);
            };
            


            
        }
        [HttpDelete]
        [Route("DeleteProductById")]
        public async Task<IActionResult> DeleteProductById(Guid Id)
        {
            var command = new DeleteProductByIdCommand(Id);
            var result = await this._mediator.Send(command);
            return Ok(result);
        }

        [HttpPut]
        [Route("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct(UpdateProductDTO request, Guid Id)
        {
            
            {
                var command = new UpdateProductCommand();
                command.Id = Id;
                command.ProductName = request.ProductName;
                command.ProductDescription = request.ProductDescription;
                command.BrandId = request.BrandId;
                command.TypeId = request.TypeId;
                command.imageFilepath = request.imageFilepath;
                command.ProductCost = request.ProductCost;
                command.GST = request.GST;
                var result = await this._mediator.Send(command);
                return Ok(result);
            };
            
        }
        [HttpGet]
        [Route("GetProductByBrandId")]
        public async Task<IActionResult> GetProductByBrandId(Guid BrandId)
        {
            var query = new GetProductByBrandIDQuery(BrandId);
            var result = await this._mediator.Send(query);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetProductByTypeId")]
        public async Task<IActionResult> GetProductByTypeId(Guid TypeId)
        {
            var query = new GetProductByTypeIDQuery(TypeId);
            var result = await this._mediator.Send(query);
            return Ok(result);
        }
    }
}
