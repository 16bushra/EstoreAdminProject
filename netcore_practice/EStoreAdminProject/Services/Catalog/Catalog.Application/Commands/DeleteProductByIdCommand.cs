using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Commands
{
    public record DeleteProductByIdCommand(Guid Id) : IRequest<bool>
    {

    };
}
