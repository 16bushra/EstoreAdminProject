using Basket.Core.Models;
using Basket.Core.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Basket.Infrastructure
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDistributedCache _distributedCache;

        public BasketRepository(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }
        public async Task DeleteBasketAsync(string userName)
        {
            await this._distributedCache.RemoveAsync(userName);
        }

        public async Task<BasketCheckout> GetBasketAsync(string userName)
        {
            var basket = await this._distributedCache.GetStringAsync(userName);

            if(string.IsNullOrEmpty(basket))
            {
                return null;
            }
            var basketCheckout = JsonConvert.DeserializeObject<BasketCheckout>(basket);
            return basketCheckout;
        }
        public async Task<BasketCheckout> UpdateBasketAsync(BasketCheckout basketcheckout)
        {
            await this._distributedCache.SetStringAsync(basketcheckout.UserName, 
                JsonConvert.SerializeObject(basketcheckout));

            //It will return the basketcheckout object after updating it in the cache.
            return await GetBasketAsync(basketcheckout.UserName);

        }
    }
}
