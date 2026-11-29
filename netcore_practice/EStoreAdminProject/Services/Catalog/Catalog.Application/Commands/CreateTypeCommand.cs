using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Commands
{
    public record CreateTypeCommand :IRequest<Guid>
    {
        public string Name { get; set; } = string.Empty;
    }
}
