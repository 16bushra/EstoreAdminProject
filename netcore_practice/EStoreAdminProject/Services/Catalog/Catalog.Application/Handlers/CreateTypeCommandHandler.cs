using Catalog.Application.Commands;
using Catalog.Application.DTOs;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Handlers
{
    public class CreateTypeCommandHandler : IRequestHandler<CreateTypeCommand, Guid>
    {
        private readonly TypeRepository _typeRepository;

        public CreateTypeCommandHandler(TypeRepository typeRepository)
        {
            _typeRepository = typeRepository;
        }
        public async Task<Guid> Handle(CreateTypeCommand request, CancellationToken cancellationToken)
        {
            TypeModel typeModel = new TypeModel()
            {
                Id=Guid.NewGuid(),
                TypeName = request.Name,
            };

            this._typeRepository.Add(typeModel);
            await this._typeRepository.SaveChangesAsync();

            return typeModel.Id; 
        }
    }
}
