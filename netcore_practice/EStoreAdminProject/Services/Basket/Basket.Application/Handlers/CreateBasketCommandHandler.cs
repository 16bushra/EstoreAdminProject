using Basket.Application.Commands;
using Basket.Application.Mappers;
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
    public class CreateBasketCommandHandler : IRequestHandler<CreateBasketCommand, bool>
    {
        private readonly IBasketRepository _basketRepository;

        public CreateBasketCommandHandler(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }
        public async Task<bool> Handle(CreateBasketCommand request, CancellationToken cancellationToken)
        {
            BasketCheckout basketCheckout = request.BasketInfo.ToDTOMapper();
             await this._basketRepository.UpdateBasketAsync(basketCheckout);
             return true;
        }
    }
}
