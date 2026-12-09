using Catalog.Core.Models;
using Microsoft.EntityFrameworkCore;
using Catalog.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Catalog.Core.ServiceContracts;

namespace Catalog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private readonly IBrandService _brandservice;

        public BrandController(IBrandService brandservice)
        {
            this._brandservice = brandservice;
        }

        [HttpGet]
        [Route("ListBrands")]
        public async Task<IActionResult> ListBrands()
        {
            //CQRS --> Command Query Responsibility Segregation --->MediateR


            List<BrandModel> brands = await this._brandservice.GetBrands();

            return Ok(brands);
        }

        [HttpGet]
        [Route("GetBrandById/{Id:guid}")]
        public async Task<IActionResult> GetBrandById(Guid Id)
        {
            if(Id == Guid.Empty)
            {
                throw new Exception("Brand Id cannot be empty");
            }

            BrandModel brand = await this._brandservice.GetBrandById(Id);
            return Ok(brand);
        }

        [HttpPost]
        [Route("CreateBrand")]
        public async Task<IActionResult> CreateBrand(CreateBrandModel createBrandModel)
        {
            if (createBrandModel == null)
            {
                throw new Exception("Create Brand Model is Empty");
            }
            if(createBrandModel.BrandName == string.Empty )
            {
                throw new Exception("Brand Name is null or empty");
            }
            await this._brandservice.CreateBrand(createBrandModel);
            return Ok();
        }

        [HttpPut]
        [Route("UpdateBrand")]
        public async Task<IActionResult> UpdateBrand(UpdateBrandModel updateBrandModel)
        {
            if (updateBrandModel == null)
            {
                throw new Exception("Update Brand Model is Empty");
            }
            if (updateBrandModel.BrandName == string.Empty)
            {
                throw new Exception("Brand Name is null or empty");
            }
            await this._brandservice.UpdateBrand(updateBrandModel);
            return Ok();
        }

        [HttpDelete]
        [Route("DeleteBrand")]
        public async Task<IActionResult> DeleteBrand(Guid Id)
        {
            if(Id == Guid.Empty)
            {
                throw new Exception("Brand Id cannot be empty");
            }
            await this._brandservice.DeleteBrand(Id);

            return Ok();
        }
    }
}
