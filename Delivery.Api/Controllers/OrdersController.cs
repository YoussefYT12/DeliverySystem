using Delivery.Application.Services.Orders.CreateOrder;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : Controller
    {
        private readonly CreateOrderHandler _handler;

        public OrdersController(CreateOrderHandler handler)
        {
            _handler = handler;
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderCommand command)
        {
            var result = await _handler.Handle(command);

            if (!result.IsSuccess)
                return BadRequest(result.Error);
            return Ok(new
            {

                OrderId = result.Value

            });

        }



    }
}
