using CatalogModel.Models.BrandModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogRepository
{
    public class BrandRepository : DbContext
    {

        public BrandRepository(DbContextOptions<BrandRepository> options) : base(options)
        {
            
        }

        public DbSet<BrandModel> Brands { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Map the BrandModel to the "Brands" table in the database
            // Set the table name for the BrandModel entity
            //modelBuilder.Entity<BrandModel>().ToTable("Brands"); 

            //// Configure the BrandModel entity
            //modelBuilder.Entity<BrandModel>(entity =>
            //{
            //    entity.HasKey(e => e.Id); // set Id as primary key// Set the primary key for the BrandModel
            //    entity.Property(e => e.Name).IsRequired(); // set Name as required
            //});
            // Seed initial data for the BrandModel entity
            //modelBuilder.Entity<BrandModel>().HasData(
            //    new BrandModel
            //    {
            //        Id = Guid.NewGuid(),
            //        Name = "Brand1"
            //    },
            //    new BrandModel 
            //    { Id = Guid.NewGuid(), 
            //        Name = "Brand2" 
            //    },
            //    new BrandModel 
            //    { Id = Guid.NewGuid(),
            //        Name = "Brand3" 
            //    }
            //);
        }
    }
}
