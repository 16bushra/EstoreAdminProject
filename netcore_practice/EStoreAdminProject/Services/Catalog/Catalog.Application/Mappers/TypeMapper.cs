using Catalog.Application.DTOs.TypeDTOs;
using Catalog.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Mappers
{
    public static class TypeMapper
    {
        public static List<TypeDTO> ToTypeListMappers(this List<TypeModel> typemodels)
        {
            List<TypeDTO> typeDTOs = null;

            if (typemodels != null)
            {

                typeDTOs = new List<TypeDTO>();

                foreach (var type in typemodels)
                {
                    typeDTOs.Add(ToTypeMappers(type));
                }
            }
            return typeDTOs;
        }

        public static TypeDTO ToTypeMappers(this TypeModel typemodels)
        {
            TypeDTO typeDTO = null;

            if (typemodels != null)
            {
                typeDTO = new TypeDTO
               (
                  typemodels.Id,
                  typemodels.TypeName
               );
            }

            return typeDTO;
        }
    }
}