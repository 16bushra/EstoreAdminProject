using Catalog.Application.DTOs.TypeDTOs;
using Catalog.Application.Queries;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using Catalog.Application.Mappers;
using Microsoft.EntityFrameworkCore;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Handlers
{
    public class GetTypeByIdQueryHandler : IRequestHandler<GetTypeByIdQuery, TypeDTO>
    {
        private readonly TypeRepository _typeRepository;

        public GetTypeByIdQueryHandler(TypeRepository typeRepository)
        {
            _typeRepository = typeRepository;
        }
        public async Task<TypeDTO> Handle(GetTypeByIdQuery request, CancellationToken cancellationToken)
        {
            //Guid Id = request.Id;
            TypeModel? typeModel = await this._typeRepository.Types.Where(t => t.Id == request.Id).FirstOrDefaultAsync();

            return typeModel.ToTypeMappers();
        }
    }
}
