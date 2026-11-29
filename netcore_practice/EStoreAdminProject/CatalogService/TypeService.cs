using CatalogModel.Models.BrandModels;
using CatalogModel.Models.TypeModels;
using CatalogModel.ServiceContracts;
using CatalogRepository;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogService
{
    public class TypeService : ITypeService
    {
        private readonly TypeRepository _typeRepository;

        public TypeService(TypeRepository typeRepository)
        {
           _typeRepository = typeRepository;
        }

        public void CreateType(CreateTypeModel createTypeModel)
        {
            if (createTypeModel == null)
            {
                throw new ArgumentNullException(nameof(createTypeModel));
            }

            if (createTypeModel.Name == null)
            {
                throw new ArgumentException("Type name cannot be null.");
            }

            TypeModel typeModel = new TypeModel
            {
                Id = Guid.NewGuid(),
                Name = createTypeModel.Name
            };

            this._typeRepository.Add(typeModel);
            this._typeRepository.SaveChanges();


        }

        public void DeleteType(Guid id)
        {
            if(id == Guid.Empty)
            {
                throw new ArgumentException("ID cannot be empty");
            }

            TypeModel? typemodel =
                this._typeRepository.TypeModels.Where(t => t.Id == id).FirstOrDefault();

            if (typemodel == null)
            {
                throw new ArgumentException("Type not found");
            }

            this._typeRepository.TypeModels.Remove(typemodel);
            this._typeRepository.SaveChanges();
        }

        public UpdateTypeModel EditType(Guid id)
        {
            if(id == Guid.Empty)
            {
                throw new ArgumentException("ID cannot be empty");
            }

            TypeModel? typemodel =
                this._typeRepository.TypeModels
                .Where(t => t.Id == id)
                .FirstOrDefault();

            if (typemodel == null)
            {
                throw new ArgumentException("Type not found");
            }

            UpdateTypeModel updateTypeModel = new UpdateTypeModel
            {
                Id = typemodel.Id,
                Name = typemodel.Name
            };
            return updateTypeModel;
        }

        public string GetTypeNameByID(Guid id)
        {
            if(id == Guid.Empty)
            {
                throw new ArgumentException("ID cannot be empty");
            }

            TypeModel? typemodel =
                this._typeRepository.TypeModels.Where(t => t.Id == id).FirstOrDefault();

            if (typemodel == null)
            {
                throw new ArgumentException("Type not found");
            }

            return typemodel.Name;
        }

        public List<TypeModel> ListTypes()
        {
            List<TypeModel> typemodels = null;

            typemodels = _typeRepository.TypeModels.ToList();

            return typemodels;
        }

        public void UpdateType(UpdateTypeModel updateTypeModel)
        {
            if(updateTypeModel == null)
            {
                throw new ArgumentNullException("Update type model cannot be null");
            }
            TypeModel TypeModel = new TypeModel()
            {
                Id = updateTypeModel.Id,
                Name= updateTypeModel.Name
            };
            this._typeRepository.TypeModels.Update(TypeModel);
            this._typeRepository.SaveChanges();
        }
    }
}
