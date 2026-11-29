using CatalogModel.Models.BrandModels;
using CatalogModel.Models.TypeModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogRepository
{
    public class TypeRepository : DbContext
    {
        
        public TypeRepository(DbContextOptions<TypeRepository> options) : base(options)
        {

        }
        public DbSet<TypeModel> TypeModels { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TypeModel>().ToTable("Types");

            modelBuilder.Entity<TypeModel>(entity =>
            {
                entity.HasKey(e => e.Id); // set Id as primary key// Set the primary key for the BrandModel
                entity.Property(e => e.Name).IsRequired(); // set Name as required
            });

            modelBuilder.Entity<TypeModel>().HasData(
                new TypeModel
                {
                    Id = Guid.NewGuid(),
                    Name = "Mobile"
                });

            modelBuilder.Entity<TypeModel>().HasData(
            new TypeModel
            {
                Id = Guid.NewGuid(),
                Name = "Television"
            });

            modelBuilder.Entity<TypeModel>().HasData(
           new TypeModel
           {
               Id = Guid.NewGuid(),
               Name = "Radio"
           });

        }
    }
}
