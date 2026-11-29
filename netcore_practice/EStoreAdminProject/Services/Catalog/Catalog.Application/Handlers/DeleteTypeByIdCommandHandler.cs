using MediatR;
using Catalog.Application.Commands;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Catalog.Infrastructure;
using Catalog.Core.Models;

namespace Catalog.Application.Handlers
{
    public class DeleteTypeByIdCommandHandler : IRequestHandler<DeleteTypeByIdCommand, bool>
    {
        private readonly TypeRepository _typeRepository;

        public DeleteTypeByIdCommandHandler(TypeRepository typeRepository)
        {
            _typeRepository = typeRepository;
        }

        public async Task<bool> Handle(DeleteTypeByIdCommand request, CancellationToken cancellationToken)
        {
            TypeModel typemodel = await this._typeRepository.Types.Where(e => e.Id == request.id).FirstOrDefaultAsync();

            if(typemodel == null)
            {
                throw new Exception("Expected type not found");
            }
            this._typeRepository.Types.Remove(typemodel);
            await this._typeRepository.SaveChangesAsync();
            return true;
        }
    }
}
