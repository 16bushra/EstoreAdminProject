using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Application.DTOs
{
    public record CartItemDTO
        (
        Guid productId,
        string productName ,
        string productDescription ,
        string productImage ,
        decimal productPrice ,
        int productQuantity
        );

    
}
