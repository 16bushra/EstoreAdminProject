using Catalog.Core.Models;
using Catalog.Core.ServiceContracts;
using Catalog.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Update.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application
{
    public class BrandService : IBrandService
    {
        private readonly BrandRepository _brandRepository;

        public BrandService(BrandRepository brandRepository)
        {
            this._brandRepository = brandRepository;
        }

        public async Task CreateBrand(CreateBrandModel createBrandModel)
        {
            BrandModel brandmodel = new BrandModel
            {
                Id = Guid.NewGuid(),
                Name = createBrandModel.BrandName
            };

            this._brandRepository.Brands.Add(brandmodel);
            await this._brandRepository.SaveChangesAsync();

           
        }

        public async Task UpdateBrand(UpdateBrandModel updateBrandModel)
        {
            BrandModel brandModel = new BrandModel()
            {
                Id = updateBrandModel.Id,
                Name = updateBrandModel.BrandName
            };

            this._brandRepository.Brands.Update(brandModel);
            await this._brandRepository.SaveChangesAsync();
        }

        public async Task<BrandModel> GetBrandById(Guid Id)
        {
            if(Id == Guid.Empty)
            {
                throw new ArgumentNullException("Brand Id cannot be empty");
            }

            BrandModel? model = await this._brandRepository.Brands.Where(e => e.Id == Id).FirstOrDefaultAsync();

           if(model == null)
            {
                throw new Exception("Brand Model is Empty");
            }
            
           return model;
        }

        public async Task <List<BrandModel>> GetBrands()
        {
            List<BrandModel> brandmodels = null;

            brandmodels = await this._brandRepository.Brands.ToListAsync();

            return brandmodels;
        }

        public async Task DeleteBrand(Guid Id)
        {
            BrandModel? BrandModel = await this._brandRepository.Brands.FirstOrDefaultAsync(x => x.Id == Id);

            if (BrandModel == null)
            {
                throw new Exception("Brand Model is Empty");
            }
            this._brandRepository.Brands.Remove(BrandModel);

            await this._brandRepository.SaveChangesAsync();

        }
    }
}
