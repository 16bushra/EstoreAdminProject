using CatalogModel.Models.ProductModels;
using CatalogModel.Models.TypeModels;
using CatalogModel.ServiceContracts;
using CatalogRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogService
{
    public class ProductService : IproductService
    {
        private readonly ProductRepository _productRepository;
        private readonly IBrandService _brandService;
        private readonly ITypeService _typeService;

        public ProductService(ProductRepository productRepository, IBrandService brandService, ITypeService typeService)
        {
            _productRepository = productRepository;
            _brandService = brandService;
            _typeService = typeService;
        }

        public void CreateProduct(CreateProductModel createproductmodel, string filePath)
        {
            if (createproductmodel == null)
            {
                throw new ArgumentException("Product model is null");
            }

            string imagePath = string.Empty;

            if (createproductmodel.ImageFilePath != null && createproductmodel.ImageFilePath.Length > 0)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(createproductmodel.ImageFilePath.FileName);
                string fullPath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    createproductmodel.ImageFilePath.CopyTo(stream);
                }

                imagePath = "/images/products/" + uniqueFileName;
            }

            ProductModel productModel = new ProductModel()
            {
                Id=Guid.NewGuid(),
                ProductName = createproductmodel.ProductName,
                ProductDescription = createproductmodel.ProductDescription,
                BrandId = createproductmodel.BrandId,
                TypeId = createproductmodel.TypeId,
                ImageFilePath = filePath,
                GST=18,
                ProductCost = createproductmodel.ProductCost,
                ProductTotalCost = CreateTotalCost(createproductmodel.ProductCost),

            };

            this._productRepository.Add(productModel);
            this._productRepository.SaveChanges();
        }

        private int CreateTotalCost(int productCost)
        {
            int _totalcost = (productCost * 18) / 100;
            _totalcost = _totalcost + productCost;
            return _totalcost;
        }

        //public void CreateProduct(CreateProductModel createproductmodel, string filePath)
        //{
        //    if(createproductmodel == null)
        //    {
        //        throw new ArgumentException("Product model is null");
        //    }

        //    if(string.IsNullOrEmpty(imageFileName))
        //    {
        //        throw new ArgumentException("Image file name is null or empty");
        //    }

        //    ProductModel productModel = new ProductModel()
        //    {
        //        ProductName = createproductmodel.ProductName,
        //        ProductDescription = createproductmodel.ProductDescription,
        //        BrandId = createproductmodel.BrandId,
        //        TypeId = createproductmodel.TypeId,
        //        ImageFilePath = filePath,
        //        ProductCost = createproductmodel.ProductCost,
        //    };

        //    this._productRepository.Add(productModel);
        //    this._productRepository.SaveChanges();
        //}

        public void DeleteProduct(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Id is not Valid");
            }

            ProductModel? productModel = this._productRepository.Products.Where(e => e.Id == id).FirstOrDefault();
            if (productModel == null)
            {
                throw new ArgumentException("Product not found");
            }

            this._productRepository.Remove(productModel);
            this._productRepository.SaveChanges();
        }

        public UpdateProductModel EditType(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Id is not Valid");
            }

            ProductModel? productModel = this._productRepository.Products.Where(e => e.Id == id).FirstOrDefault();

            if (productModel == null)
            {
                throw new ArgumentException("Product not found");
            }
            UpdateProductModel updateproductmodel = new UpdateProductModel()
            {
               
                ProductName = productModel.ProductName,
                ProductDescription = productModel.ProductDescription,
                BrandId = productModel.BrandId,
                TypeId = productModel.TypeId,
                //ImageFilePath = productModel.ImageUrl,
                ImageUrl = productModel.ImageFilePath,
                ProductCost = productModel.ProductCost,
               
            };
            return updateproductmodel;
        }

       
        public List<ProductListModel> GetProducts()
        {
            List<ProductListModel> productListModels = null;

            List<ProductModel> productModels = this._productRepository.Products.ToList();

            if (productModels != null)
            {
                productListModels = new List<ProductListModel>();

                foreach (ProductModel productModel in productModels)
                {
                    productListModels.Add(new ProductListModel()
                    {
                        Id = productModel.Id,
                        ProductName = productModel.ProductName,
                        ProductDescription = productModel.ProductDescription,
                        BrandName = this._brandService.GetBrandNameByID(productModel.BrandId),
                        TypeName = this._typeService.GetTypeNameByID(productModel.TypeId),
                        ImageFilePath = productModel.ImageFilePath,
                        ProductCost = productModel.ProductCost,
                        ProductTotalCost = CreateTotalCost(productModel.ProductTotalCost),
                        GST = productModel.GST
                    });
                }
            }

            return productListModels;
        }

        //public void UpdateProduct(UpdateProductModel updateproductmodel)
        //{
        //    if(updateproductmodel == null)
        //    {
        //        throw new ArgumentException("Product model is null");
        //    }
        //    ProductModel productModel = new ProductModel()
        //    {

        //        ProductName = updateproductmodel.ProductName,
        //        ProductDescription = updateproductmodel.ProductDescription,
        //        BrandId = updateproductmodel.BrandId,
        //        TypeId = updateproductmodel.TypeId,
        //        //ImageFilePath = updateproductmodel.ImageFilePath,
        //        ProductCost = updateproductmodel.ProductCost,

        //    };
        //    this._productRepository.Products.Update(productModel);
        //    this._productRepository.SaveChanges();

        //}

        public void UpdateProduct(UpdateProductModel updateproductmodel, string filePath)
        {
            if (updateproductmodel == null)
            {
                throw new ArgumentException("Product model is null");
            }
            ProductModel productModel = new ProductModel()
            {
                Id = updateproductmodel.Id,
                ProductName = updateproductmodel.ProductName,
                ProductDescription = updateproductmodel.ProductDescription,
                BrandId = updateproductmodel.BrandId,
                TypeId = updateproductmodel.TypeId,
                ImageFilePath = filePath,
                ProductCost = updateproductmodel.ProductCost,
                GST=18,
                ProductTotalCost = CreateTotalCost(updateproductmodel.ProductCost),
            };
            

            this._productRepository.Products.Update(productModel);
            this._productRepository.SaveChanges();
        }

        public string GetImagePath(Guid Id)
        {
            ProductModel? productModel= this._productRepository.Products.Where(e => e.Id == Id).FirstOrDefault();
            
            if(productModel == null)
            {
                throw new Exception("Product Item is not Null");
            }

            if(productModel!= null)
            {
                this._productRepository.Entry(productModel).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
            }
            return productModel.ImageFilePath;
        }
    }
}
