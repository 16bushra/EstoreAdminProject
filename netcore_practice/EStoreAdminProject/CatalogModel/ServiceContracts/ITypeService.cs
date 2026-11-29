using CatalogModel.Models.BrandModels;
using CatalogModel.Models.TypeModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogModel.ServiceContracts
{
    public interface ITypeService
    {
        List<TypeModel> ListTypes();

        void CreateType(CreateTypeModel createTypeModel);

        void DeleteType(Guid id);

        UpdateTypeModel EditType(Guid id);

        void UpdateType(UpdateTypeModel updateTypeModel);

        string GetTypeNameByID(Guid id);
    }
}
