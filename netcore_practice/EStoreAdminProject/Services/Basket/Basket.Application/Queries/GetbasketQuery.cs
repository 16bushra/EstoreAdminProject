using Basket.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Application.Queries
{
    public record GetbasketQuery(string userName) : IRequest<BasketCheckOutDTO>
    {
         
    }
}
