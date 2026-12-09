using CatalogModel.Models.BrandModels;
using CatalogModel.Models.ProductModels;
using CatalogModel.Models.TypeModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogRepository
{
    //Create a project level DB Context for creating database and table name 
    public class EstoreDBContext:DbContext
    {
        public EstoreDBContext(DbContextOptions<EstoreDBContext> options) : base(options)
        {
            
        }
        public DbSet<BrandModel> Brands { get; set; }
        public DbSet<TypeModel> Types { get; set; }
        public DbSet<ProductModel> Products { get; set; }

    }
}
