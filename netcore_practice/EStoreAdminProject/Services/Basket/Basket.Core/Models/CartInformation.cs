using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Core.Models
{
    public class CartInformation
    {
        public Guid productId { get; init; }
        public string productName { get; init; } = string.Empty;
        public string productDescription { get; init; } = string.Empty;
        public string productImage { get; init; } = string.Empty;
        public decimal productPrice { get; init; } 
        public int productQuantity { get; init; }=1; 


    }
}
