using Basket.Application.DTOs;
using Basket.Application.Mappers;
using Basket.Application.Queries;
using Basket.Core.Models;
using Basket.Core.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Application.Handlers
{
    public class GetbasketQueryHandler : IRequestHandler<GetbasketQuery, BasketCheckOutDTO>
    {
        private readonly IBasketRepository _basketRepositiory;

        public GetbasketQueryHandler(IBasketRepository basketRepository)
        {
          this._basketRepositiory =   basketRepository;
        }
        public async Task<BasketCheckOutDTO> Handle(GetbasketQuery request, CancellationToken cancellationToken)
        {
            BasketCheckout basketCheckout = await this._basketRepositiory.
                GetBasketAsync(request.userName);

            BasketCheckOutDTO basketCheckoutDTO = basketCheckout.ToMapper();

            return basketCheckoutDTO;
        }
    }
}
