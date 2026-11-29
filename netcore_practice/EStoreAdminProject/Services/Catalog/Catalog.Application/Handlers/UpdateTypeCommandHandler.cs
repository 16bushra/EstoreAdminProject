using Catalog.Application.Commands;
using Microsoft.EntityFrameworkCore;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Handlers
{
    public class UpdateTypeCommandHandler : IRequestHandler<UpdateTypeCommand, bool>
    {
        private readonly TypeRepository _typeRepository;

        public UpdateTypeCommandHandler(TypeRepository typeRepository)
        {
            _typeRepository = typeRepository;
        }
        public async Task<bool> Handle(UpdateTypeCommand request, CancellationToken cancellationToken)
        {
            TypeModel typemodel = await this._typeRepository.Types.Where(e => e.Id == request.Id).FirstOrDefaultAsync();

            //TypeModel typeModel = new TypeModel()
            //{
            //    Id = request.Id,
            //    TypeName = request.Name,
            //};
            typemodel.TypeName = request.Name;
            this._typeRepository.Types.Update(typemodel);
            await this._typeRepository.SaveChangesAsync();

            return true;

        }
    }
    
}
