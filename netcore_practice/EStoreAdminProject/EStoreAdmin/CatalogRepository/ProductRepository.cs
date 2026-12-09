using CatalogModel.Models.ProductModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogRepository
{
    public class ProductRepository : DbContext
    {
        public ProductRepository(DbContextOptions<ProductRepository> options) : base(options)
        {
            
        }
        public DbSet<ProductModel> Products { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductModel>().ToTable("Products");

            modelBuilder.Entity<ProductModel>(entity =>
            {
                entity.HasKey(e => e.Id); // set Id as primary key
                entity.Property(e => e.ProductName).IsRequired(); // set ProductName as required
                entity.Property(e => e.ProductDescription).IsRequired(); // set ProductDescription as required
                entity.Property(e => e.BrandId).IsRequired(); // set BrandId as required
                entity.Property(e => e.TypeId).IsRequired(); // set TypeId as required
                entity.Property(e => e.ImageFilePath).IsRequired(); // set ImageFilePath as required
                entity.Property(e => e.ProductCost).IsRequired(); // set ProductCost as required
                entity.Property(e => e.GST).IsRequired(); // set GST as required
                entity.Property(e => e.ProductTotalCost).IsRequired(); // set ProductTotalCost as required
            });

            modelBuilder.Entity<ProductModel>().HasData(
                new ProductModel
                {
                    Id = Guid.NewGuid(),
                    ProductName = "iPhone 13",
                    ProductDescription = "Apple iPhone 13 with A15 Bionic chip",
                    BrandId = Guid.Parse("4393E17D-5DC5-4A19-8925-2E5BA0CA7904"), // Replace with actual BrandId
                    TypeId = Guid.Parse("DED89646-0643-4E20-AF67-6811E06FB484"), // Replace with actual TypeId
                    ImageFilePath = "images/Apple13.jpg",
                    ProductCost = 52000,
                    GST = 2000,
                    ProductTotalCost = 54000
                });
        }
    }
}
