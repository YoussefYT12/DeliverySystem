using Delivery.Application.Services.Pricing.UpdateEmiratePricing;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.Api.Controllers
{


    [ApiController]
    [Route("api/admin/pricing")]
    public class AdminPricingController : Controller
    {

        private readonly UpdateEmiratePricingHandler _handler;


        public AdminPricingController(UpdateEmiratePricingHandler handler)
        {
            _handler = handler;
        }


        [HttpPut("emirate")]
        public async Task<IActionResult> Update(UpdateEmiratePricingCommand command)
        {
            var result = await _handler.Handle(command);

            if (!result.IsSuccess)
                return BadRequest(result.Error);

            return Ok("Delegate Assigned Successfully");
        }

    }
}
