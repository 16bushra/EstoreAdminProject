using CatalogModel.Models.BrandModels;
using CatalogModel.ServiceContracts;
using CatalogRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogService
{
    public class BrandService : IBrandService
    {
        private readonly BrandRepository _brandRepository;

        public BrandService(BrandRepository brandRepository)
        {
            this._brandRepository = brandRepository;
        }

        public void CreateBrand(BrandModel brandModel)
        {
            throw new NotImplementedException();
        }

        public List<BrandModel> GetBrands()
        {
            List<BrandModel> brandModels =
                this._brandRepository.Brands.ToList();



            //brandModels.Add(new BrandModel
            //{
            //    Id = Guid.NewGuid(),
            //    Name = "Brand1"
            //});

            //brandModels.Add(new BrandModel
            //{
            //    Id = Guid.NewGuid(),
            //    Name = "Brand2"
            //});

            //brandModels.Add(new BrandModel
            //{
            //    Id = Guid.NewGuid(),
            //    Name = "Brand3"
            //});

            return brandModels;
        }

        //public string GetBrand()
        //{
        //    return "Brand1";
        //}

        public void CreateBrand(CreateBrandModel model)
        {

            if (model == null)
                throw new ArgumentException("CreateBrandModel cannot be null");
            if (String.IsNullOrWhiteSpace(model.Name))
                throw new ArgumentException("Brand name cannot be null or empty");

            // Create a new BrandModel instance(object) and populate it with data from the CreateBrandModel
            BrandModel brand = new BrandModel()
            {
                Id = Guid.NewGuid(),
                Name = model.Name
            };

            //Add the Brand Repository to the list of brands
            this._brandRepository.Brands.Add(brand);

            //save the changes to the database
            this._brandRepository.SaveChanges();

        }

        public void DeleteBrand(Guid id)
        {
            BrandModel? brand =
                this._brandRepository.Brands.Where(b => b.Id == id).FirstOrDefault();

            if (brand == null)
            {
                throw new ArgumentException("Brand not found");
            }

            this._brandRepository.Brands.Remove(brand);
            this._brandRepository.SaveChanges();
        }

        public UpdateBrandModel GetBrandByID(Guid id)
        {
            // check if the id is empty
            if (id==Guid.Empty)
            throw new ArgumentException("Id cannot be empty");

            //Get the brand from the repository based on the id
            BrandModel? brandModel = 
                this._brandRepository.Brands.Where(b=>b.Id == id).FirstOrDefault();

            // check if the brand is found
            if (brandModel == null)
            {
                throw new ArgumentException("Brand not found");
            }

            //Map the BrandModel to UpdateBrandModel and return it
            UpdateBrandModel updateBrandModel = new UpdateBrandModel
            {
                Id = brandModel.Id,
                Name = brandModel.Name
            };
            return updateBrandModel;
            
        }

        public void UpdateBrand(UpdateBrandModel model)
        {
            if (model == null)
                throw new ArgumentNullException("Update Brand Data cannot be null");
            BrandModel brandModel = new BrandModel()
            {
                Id = model.Id,
                Name = model.Name
            };
            
            this._brandRepository.Update(brandModel);
            this._brandRepository.SaveChanges();

        }

        public string GetBrandNameByID(Guid id)
        {
            if(id == Guid.Empty)
            {
                throw new ArgumentException("Id cannot be empty");
            }

            BrandModel? brandModel =
                this._brandRepository.Brands.Where(b => b.Id == id).FirstOrDefault();

            if(brandModel == null)
            {
                throw new ArgumentException("Brand not found");
            }

            return brandModel.Name;
        }
    }
}
