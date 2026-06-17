using Delivery.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Services.Orders.CreateOrder
{
    public record CreateOrderCommand
     (

       Guid ClientId,
       Guid FromEmirateId,
       Guid ToEmirateId
     ) : IRequest<Guid>




    {
        public OrderType OrderType { get; set; }
        public Guid FromEmirateId { get; set; }
        public Guid ToEmirateId { get;set; }
    }
        
}
