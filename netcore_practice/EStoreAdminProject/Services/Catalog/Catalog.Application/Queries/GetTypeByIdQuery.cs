using Catalog.Application.DTOs.TypeDTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Queries
{
    public record GetTypeByIdQuery(Guid Id) : IRequest<TypeDTO>
    {

    }
}
