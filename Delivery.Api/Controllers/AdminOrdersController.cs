using Delivery.Application.Services.Orders.AssignDeliveryAgent;
using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.Api.Controllers
{

    [ApiController]
    [Route("api/admin/orders")]
    public class AdminOrdersController : ControllerBase
    {
 
        private readonly IMediator _mediator;

        public AdminOrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost("assing-deliveryagent")]
        public async Task<IActionResult> Assign(AssignDeliveryAgentCommand command)
        {
           var result = await _mediator.Send(command);

            if (!result)
            { 
                return BadRequest("Error");
            }
            
            return Ok("Delegate Assigned Successfully");
        }
    }
}
