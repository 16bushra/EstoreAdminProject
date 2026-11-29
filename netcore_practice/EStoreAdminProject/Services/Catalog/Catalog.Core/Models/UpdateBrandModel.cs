using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Core.Models
{
    public class UpdateBrandModel : BaseEntity
    {
        public string BrandName { get; set; } = string.Empty;
    }
}
