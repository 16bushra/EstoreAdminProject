using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogModel.Models.ProductModels
{
    public class ProductListModel
    {
        public Guid Id { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductDescription { get; set; } = string.Empty;

        public string BrandName { get; set; } = string.Empty;

        public string TypeName { get; set; } = string.Empty;

        public string ImageFilePath { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the image data for use of azure storage account.
        /// </summary>
        public BlobImage ImageData { get; set; } = null;

        public int ProductCost { get; set; }

        public int GST { get; set; }

        public int ProductTotalCost { get; set; }

    }
}
