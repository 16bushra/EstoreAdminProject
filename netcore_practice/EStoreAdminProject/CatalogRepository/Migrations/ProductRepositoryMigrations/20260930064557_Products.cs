using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatalogRepository.Migrations.ProductRepositoryMigrations
{
    /// <inheritdoc />
    public partial class Products : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BrandId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    imageFilepath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductCost = table.Column<int>(type: "int", nullable: false),
                    GST = table.Column<int>(type: "int", nullable: false),
                    ProductTotalCost = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BrandId", "GST", "ProductCost", "ProductDescription", "ProductName", "ProductTotalCost", "TypeId", "imageFilepath" },
                values: new object[] { new Guid("3c04d0d6-0e1e-4c18-b003-582c64c96d52"), new Guid("5600eb41-2854-4837-58b7-08df172725f4"), 2000, 52000, "Apple iPhone 13 with A15 Bionic chip", "iPhone 13", 54000, new Guid("e74826cc-47e1-4166-8946-de6814a03056"), "images/Apple13.jpg" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
