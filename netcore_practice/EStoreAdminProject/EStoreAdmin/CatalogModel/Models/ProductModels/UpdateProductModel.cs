using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogModel.Models.ProductModels
{
    public  class UpdateProductModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Product Name is required.")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product Description is required.")]
        public string ProductDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Brand is required.")]
        public Guid BrandId { get; set; } = Guid.Empty;

        [Required(ErrorMessage = "Type is required.")]
        public Guid TypeId { get; set; } = Guid.Empty;
        public IFormFile ImageFilePath { get; set; }

        //use this for azure storage account to store image data
        /// <summary>
        /// Gets or sets the image data for use of azure storage account.
        /// </summary>
        public BlobImage? ImageData { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product Cost is required.")]
        public int ProductCost { get; set; }

      

    }
}
