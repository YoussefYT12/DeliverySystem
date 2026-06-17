using Delivery.Application.Services.Orders.CreateOrder;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.Api.Controllers
{
    public class ClientOrdersController : Controller
    {
        private readonly IMediator _mediator;

        public ClientOrdersController(IMediator mediator)
        {
           _mediator = mediator;
        }


       [HttpPost]
       public async Task<IActionResult> CreateOrder(CreateOrderCommand command)
       {
           var orderId = await _mediator.Send(command);
           return Ok(orderId);
       }
    }
}
