using CatalogModel.Models.BrandModels;
using CatalogModel.Models.TypeModels;
using CatalogModel.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EStoreAdminSetup.Controllers
{
    [Authorize]
    public class TypeController : Controller
    {

        private readonly ITypeService _typeService;

        public TypeController(ITypeService typeService)
        {
            _typeService = typeService;
        }

        [Route("ListType")]
        public IActionResult ListType()
        {
            List<TypeModel> typeModels = _typeService.ListTypes();
            return View(typeModels);
        }

        [HttpGet]
        [Route("CreateType")]
        public IActionResult CreateType()
        {
            return View();
        }

        [HttpPost]
        [Route("CreateType")]
        public IActionResult CreateType(CreateTypeModel createTypeModel)
        {
            if (!ModelState.IsValid)
            {
                return View(createTypeModel);
            }

            this._typeService.CreateType(createTypeModel);

            return RedirectToAction("ListType");
        }

        [HttpGet]
        [Route("DeleteType/{id:Guid}")]
        public IActionResult DeleteType(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("ID cannot be empty");
            }
            this._typeService.DeleteType(id);

            // Implementation for deleting a type
            return RedirectToAction("ListType");
        }

        [HttpGet]
        [Route("EditType/{id:Guid}")]
        public IActionResult EditType(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("ID cannot be empty");
            }
            UpdateTypeModel typeModel = this._typeService.EditType(id);

            if (typeModel == null)
            {
                throw new ArgumentException("Type not found for the given Id");
            }
            // Implementation for editing a type    
            return View(typeModel);
        }
        [HttpPost]
        [Route("UpdateType")]
        public IActionResult UpdateType(UpdateTypeModel updateTypeModel)
        {
            if (!ModelState.IsValid)
            {
                return View("EditType", updateTypeModel);
            }
            if (updateTypeModel.Id == Guid.Empty)
            {
                throw new ArgumentException("ID cannot be empty");
            }

            // Call the service to update the type
            this._typeService.UpdateType(updateTypeModel);

            return RedirectToAction("ListType");
        }
    }
}
