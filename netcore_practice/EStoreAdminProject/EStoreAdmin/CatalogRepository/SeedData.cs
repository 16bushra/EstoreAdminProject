using CatalogModel.Models.BrandModels;
using CatalogModel.Models.TypeModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogRepository
{
    public class SeedData
    {
        public static void Initialize(EstoreDBContext context)
        {
            if (!context.Brands.Any())
            {
                context.Brands.AddRange(
                    new BrandModel()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Airtel"
                    },
                    new BrandModel()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Jio"
                    },
                    new BrandModel()
                    {
                        Id = Guid.NewGuid(),
                        Name = "BSNL"
                    }
                );

                context.SaveChanges();
            }
            if (!context.Types.Any())
            {
                context.Types.AddRange(
                    new TypeModel()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Mobile"
                    },
                    new TypeModel()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Television"
                    },
                    new TypeModel()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Laptop"
                    }
                );

                context.SaveChanges();
            }


        }
    }
}
