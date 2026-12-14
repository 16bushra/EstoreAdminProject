using Basket.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Core.Repositories
{
    public interface IBasketRepository
    {
        Task<BasketCheckout> GetBasketAsync(string userName);
        Task<BasketCheckout> UpdateBasketAsync(BasketCheckout basketcheckout);
        Task DeleteBasketAsync(string userName);
    }
}
