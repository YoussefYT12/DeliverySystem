using System;
using System.Collections.Generic;
using System.Text;
using MediatR;


namespace Delivery.Application.Services.Orders.AssignDeliveryAgent
{
    public record AssignDeliveryAgentCommand
    (
         Guid OrderId,
         Guid DeliveryAgentId
    )    :IRequest<bool>;

        
        
     
         
      
    
}
