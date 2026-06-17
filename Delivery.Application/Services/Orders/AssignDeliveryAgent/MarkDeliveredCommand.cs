using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Services.Orders.AssignDeliveryAgent
{
    public class MarkDeliveredCommand : IRequest<bool>
    {
        public Guid OrderId { get; set; }
    }
}
