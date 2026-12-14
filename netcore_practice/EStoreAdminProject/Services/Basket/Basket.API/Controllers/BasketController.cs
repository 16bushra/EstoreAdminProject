using Basket.Application.Commands;
using Basket.Application.DTOs;
using Basket.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Basket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BasketController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("GetBasket")]
        public async Task<IActionResult> GetBasket(string userName)
        {
            var query = new GetbasketQuery(userName);
            BasketCheckOutDTO basketCheckOutDTO = await this._mediator.Send(query);

            return Ok(basketCheckOutDTO);  
        }

        [HttpDelete]
        [Route("DeleteBasketByUserName")]
        public async Task<IActionResult> DeleteBasketByUserName(string userName)
        {
            var command = new DeleteBasketByUserNameCommand(userName);
            await this._mediator.Send(command);
            return Ok();
        }

        [HttpPost]
        [Route("CreateBasket")]
        public async Task<IActionResult> CreateBasket(CreateBasketCheckOutDTO createBasketCheckOutDTO)
        {
            var command = new CreateBasketCommand();
            command.BasketInfo = createBasketCheckOutDTO;
            await this._mediator.Send(command);
            return Ok();
        }
    }
}
