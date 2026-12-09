using Catalog.Application.Commands;
using Catalog.Application.DTOs.TypeDTOs;
using Catalog.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TypeController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        [HttpGet]
        [Route("GetAllTypes")]
        public async Task <IActionResult> GetAllTypes()
        {
            var query = new GetAllTypeQuery();

            var result= await this._mediator.Send(query);

            return Ok(result);
        }
        [HttpGet]
        [Route("GetTypeById/{Id:guid}")]
        public async Task<IActionResult> GetTypeById(Guid Id)
        {
            var query = new GetTypeByIdQuery(Id);

            var result = await this._mediator.Send(query);

            return Ok(result);
        }

        [HttpPost]
        [Route("CreateType")]
        public async Task<IActionResult> CreateType(String TypeName)
        {
            var command = new CreateTypeCommand();
            command.Name = TypeName;

            var result = await this._mediator.Send(command);

            return Ok(result);

        }
        [HttpDelete]
        [Route("DeleteType/{Id:guid}")]
        public async Task<IActionResult> DeleteType(Guid Id)
        {
            var command = new DeleteTypeByIdCommand(Id);
            var result = await this._mediator.Send(command);
            return Ok(result);
        }

        [HttpPut]
        [Route("UpdateType")]
        public async Task<IActionResult> UpdateType(UpdateTypeDTO updateTypeDTO)
        {
            var command = new UpdateTypeCommand
            {
                Id = updateTypeDTO.Id,
                Name = updateTypeDTO.Name
            };

            var result = await this._mediator.Send(command);
            return Ok(result);
        }
    }
}
