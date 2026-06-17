using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Services.Orders.CalculatePrice
{
    public record CalculateOrderPriceCommand
    (
        Guid OrderId
    ) : IRequest<bool>;
    
}
