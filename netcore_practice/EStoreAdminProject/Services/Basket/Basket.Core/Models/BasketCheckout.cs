using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Core.Models
{
    public class BasketCheckout
    {
        public string UserName { get; set; } = string.Empty;

        public List<CartInformation> CartItems { get; set; } = new List<CartInformation>();

        public BasketCheckout()
        {
            
        }
        public BasketCheckout(string userName)
        {
            UserName = userName;
         
        }
    }
}
