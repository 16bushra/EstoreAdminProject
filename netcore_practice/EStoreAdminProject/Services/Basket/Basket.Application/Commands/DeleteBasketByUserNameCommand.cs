using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Application.Commands
{
    public record DeleteBasketByUserNameCommand : IRequest<bool>
    {
        public string UserName { get; init; }
        public DeleteBasketByUserNameCommand(string userName)
        {
            UserName = userName;
        }

    }
}
