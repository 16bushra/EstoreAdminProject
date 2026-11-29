using CatalogModel.Models.BrandModels;
using CatalogModel.ServiceContracts;
using CatalogService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EStoreAdminSetup.Controllers
{
    [Authorize]
    public class BrandController : Controller
    {
        private readonly IBrandService _brandService;

        //Constructor injection of the IbrandService dependency 
        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }


        [Route("ListBrand")]
        public IActionResult ListBrand()
        {
            List<BrandModel> brandModels = null;


            brandModels = _brandService.GetBrands();

            //View Model
            return View(brandModels);
        }
        [HttpGet]
        [Route("CreateBrand")]
        public ActionResult CreateBrand()
        {
            return View();
        }

        [HttpPost]
        [Route("CreateBrand")]
        public IActionResult CreateBrand(CreateBrandModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            // Create a new BrandModel instance from the CreateBrandModel
            this._brandService.CreateBrand(model);

            // Add the brand to the database using the service
            return RedirectToAction("ListBrand");
        }

        [HttpGet]
        [Route("Delete/{id:Guid}")]
        public IActionResult Delete(Guid id)
        {

            if (id == Guid.Empty)
            {
                throw new ArgumentException("ID cannot be empty");
            }
            this._brandService.DeleteBrand(id);

            // Implementation for deleting a brand
            return RedirectToAction("ListBrand");
        }
        [HttpGet]
        [Route("Edit/{id:Guid}")]
        public IActionResult Edit(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("ID cannot be empty");
            }
            UpdateBrandModel brandModel = this._brandService.GetBrandByID(id);

            if (brandModel == null)
            {
                throw new ArgumentException("Brand not found for the given Id");
            }
            // Implementation for editing a brand
            return View(brandModel);
        }

        [HttpPost]
        [Route("Update")]
        public IActionResult Update(UpdateBrandModel model)
        {
            this._brandService.UpdateBrand(model);
            return RedirectToAction("ListBrand");
        }
    }
}
