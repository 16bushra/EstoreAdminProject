using Catalog.Application.DTOs.TypeDTOs;
using Catalog.Core.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Queries
{
    public class GetAllTypeQuery : IRequest<List<TypeDTO>>
    {
    }
}
