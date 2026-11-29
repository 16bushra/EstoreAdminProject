using CatalogModel.Models.ProductModels;
using CatalogModel.ServiceContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace EStoreAdminSetup.Controllers
{

    [Authorize]
    public class ProductController : Controller
    {
        private readonly IproductService _productservice;
        private readonly IBrandService _brandservice;
        private readonly ITypeService _typeservice;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ProductController> _logger;
        //private readonly IAzureBlobService _azureBlobService;

        public ProductController(IproductService productservice, IBrandService brandservice, ITypeService typeservice, /*IAzureBlobService azureBlobService,*/
            IWebHostEnvironment webHostEnvironment, ILogger<ProductController> logger)
        {
            _productservice = productservice;
            _brandservice = brandservice;
            _typeservice = typeservice;
           // _azureBlobService = azureBlobService;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }
        [Route("ListProduct")]
        public IActionResult ListProducts()
        {
            _logger.LogInformation("User {UserId} accessed the product list", 101);

            _logger.LogError("An error occurred while accessing the product list");

            List<ProductListModel> productModels = this._productservice.GetProducts();

            return View(productModels);
        }

        [HttpGet]
        [Route("CreateProduct")]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateProduct()
        {
            CreateProductModel createProductModel = new CreateProductModel();

            var brandList = this._brandservice.GetBrands();
            ViewBag.Brands = brandList;

            var typeList = this._typeservice.ListTypes();
            ViewBag.Types = typeList;

            return View(createProductModel);
        }

        [HttpPost]
        [Route("CreateProduct")]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateProduct(CreateProductModel createproductmodel)
        {

            if (!ModelState.IsValid)
            {

                var brandList = this._brandservice.GetBrands();
                ViewBag.Brands = brandList;

                var typeList = this._typeservice.ListTypes();
                ViewBag.Types = typeList;

                return View(createproductmodel);
            }

            //Create a blob store account in azure and create a container and get the connection string
            //and container name and add it to the appsettings.json file.then use this code 
            //string filePath = string.Empty;
            //if (createproductmodel.ImageFilePath != null && createproductmodel.ImageFilePath.Length > 0)
            //{
            //    filePath= this._azureBlobService.UploadFile(createproductmodel.ImageFilePath);
            //}


            // without azure blob service not working for image use this commented code
            string imageFileName = this._webHostEnvironment.ContentRootPath;

            //imageFileName += "\\wwwroot\\Products\\";
            imageFileName = Path.Combine(imageFileName, "wwwroot", "Products") + Path.DirectorySeparatorChar;

            string fileName = Guid.NewGuid().ToString();

            imageFileName += fileName;

            imageFileName += Path.GetExtension(createproductmodel.ImageFilePath.FileName);

            using (var fileStream = new FileStream(imageFileName, FileMode.Create))
            {
                createproductmodel.ImageFilePath.CopyTo(fileStream);
            }
            string filePath = fileName + Path.GetExtension(createproductmodel.ImageFilePath.FileName);


            this._productservice.CreateProduct(createproductmodel, filePath);
            return RedirectToAction("ListProducts");

        }

        //[HttpGet]
        //[Route("EditProduct/{id:Guid}")]
        //public IActionResult EditProduct(Guid id)
        //{
        //    UpdateProductModel updateProductModel = this._productservice.EditType(id);

        //    return View(updateProductModel);
        //}

        //[HttpGet]
        //[Route("EditProduct/{id:Guid}")]
        //public IActionResult EditProduct(Guid id)
        //{
        //    UpdateProductModel updateProductModel = this._productservice.EditType(id);

        //    var brandList = this._brandservice.GetBrands();
        //    ViewBag.Brands = brandList;

        //    var typeList = this._typeservice.ListTypes();
        //    ViewBag.Types = typeList;

        //    return View(updateProductModel);
        //}

        [HttpGet]
        [Route("EditProduct/{id:Guid}")]
        public IActionResult EditProduct(Guid id)
        {
            UpdateProductModel updateProductModel = this._productservice.EditType(id);

            updateProductModel.Id = id;

            var brandList = this._brandservice.GetBrands();
            ViewBag.Brands = brandList;

            var typeList = this._typeservice.ListTypes();
            ViewBag.Types = typeList;

            return View(updateProductModel);
        }

        //[HttpPost]
        //[Route("EditProduct/{id:Guid}")]
        //public IActionResult UpdateProduct(UpdateProductModel updateProductModel)
        //{

        //    string imageFinalPath = this._webHostEnvironment.WebRootPath;

        //    string imageFileName = Guid.NewGuid().ToString() + Path.GetExtension(updateProductModel.ImageFilePath?.FileName);

        //    string fullpath = Path.Combine(imageFinalPath, "images", "Products", imageFileName);

        //    using (var fileStream = new FileStream(fullpath, FileMode.Create))
        //    {
        //        updateProductModel.ImageFilePath?.CopyTo(fileStream);
        //    }

        //    this._productservice.UpdateProduct(updateProductModel);

        //    if (!ModelState.IsValid)
        //    {
        //        var brandList = this._brandservice.GetBrands();
        //        ViewBag.Brands = brandList;

        //        var typeList = this._typeservice.ListTypes();
        //        ViewBag.Types = typeList;

        //        return View("EditProduct", updateProductModel);
        //    }

        //    this._productservice.UpdateProduct(updateProductModel);

        //    return RedirectToAction("ListProducts");

        //}

        [HttpPost]
        [Route("EditProduct/{id:Guid}")]
        public IActionResult UpdateProduct(UpdateProductModel updateProductModel)
        {

            if (!ModelState.IsValid)
            {
                var brandList = this._brandservice.GetBrands();
                ViewBag.Brands = brandList;

                var typeList = this._typeservice.ListTypes();
                ViewBag.Types = typeList;

                return View("EditProduct", updateProductModel);
            }
            string imageFileName = GenerateRootFilePath();
            string fileName = this._productservice.GetImagePath(updateProductModel.Id);
            string filePath = string.Empty;
            //String ImageUrl = this._productservice.GetImagePath(updateProductModel.Id);

            //string imageFileName = this._webHostEnvironment.ContentRootPath;

            //string filePath = string.Empty;

            //imageFileName += "\\wwwroot\\Products\\";

            if (updateProductModel.ImageFilePath != null)
            {
                string deletefilename = imageFileName + fileName;

                //if (System.IO.File.Exists(deletefilename))
                //{
                //    System.IO.File.Delete(deletefilename);
                //}

                DeleteFile(deletefilename);


                fileName = Guid.NewGuid().ToString();

                imageFileName += fileName;

                imageFileName += Path.GetExtension(updateProductModel.ImageFilePath.FileName);

                using (var fileStream = new FileStream(imageFileName, FileMode.Create))
                {
                    updateProductModel.ImageFilePath.CopyTo(fileStream);
                }

                filePath = fileName + Path.GetExtension(updateProductModel.ImageFilePath.FileName);
            }
            this._productservice.UpdateProduct(updateProductModel, filePath);


            return RedirectToAction("ListProducts");

        }

        private void DeleteFile(string ImageFilePath)
        {
            //string ImageFinalPath = this._webHostEnvironment.WebRootPath;
            //string fullPath = Path.Combine(ImageFinalPath, "Images", "Products", fileName);
            if (System.IO.File.Exists(ImageFilePath))
            {
                System.IO.File.Delete(ImageFilePath);
            }
        }

        [Route("DeleteProduct/{id:Guid}")]
        public IActionResult DeleteProduct(Guid id)
        {
            string fileName = this._productservice.GetImagePath(id);

            //string imageFileName = this._webHostEnvironment.ContentRootPath;

            //string FilePath = string.Empty;

            //imageFileName += "\\wwwroot\\Products\\";

            string imageFileName = GenerateRootFilePath();

            imageFileName += fileName.ToString();



            DeleteFile(imageFileName);

            //if (System.IO.File.Exists(imageFileName))
            //{
            //    System.IO.File.Delete(imageFileName);
            //}

            this._productservice.DeleteProduct(id);

            return RedirectToAction("ListProducts");
        }

        //public string GenerateRootFilePath()
        //{

        //    string imageFileName = this._webHostEnvironment.ContentRootPath;

        //    string FilePath = string.Empty;

        //    imageFileName += "\\wwwroot\\Products\\";

        //    //imageFileName += fileName;

        //    return imageFileName;
        //}

        public string GenerateRootFilePath()
        {

            string imageFileName = this._webHostEnvironment.ContentRootPath;

            string FilePath = string.Empty;

            //imageFileName += "\\wwwroot\\Products\\";
            imageFileName = Path.Combine(imageFileName, "wwwroot", "Products") + Path.DirectorySeparatorChar;

            //imageFileName += fileName;

            return imageFileName;
        }
    }
}
