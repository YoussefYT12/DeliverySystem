using Delivery.Application.Abstractions.IRopositories;
using Delivery.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Services.Orders.AssignDeliveryAgent
{
    public class MarkDeliveredCommandHandler : IRequestHandler<MarkDeliveredCommand, bool>
    {

        private readonly IOrderRepository _orderRepository;
        private readonly IDeliveryAgentRepository _deliveryAgentRepository;



        public MarkDeliveredCommandHandler(
       IOrderRepository orderRepository,
       IDeliveryAgentRepository deliveryAgentRepository)
        {
           _orderRepository = orderRepository;
           _deliveryAgentRepository = deliveryAgentRepository;
        }



        public async Task<bool> Handle(MarkDeliveredCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(request.OrderId);

            if (order == null)
                throw new Exception("Order not found");

            if (order.Status != OrderStatus.Assigned)
                throw new Exception("Order is not assigned");

            var delegateEntity =
                await _deliveryAgentRepository.GetByIdAsync(order.DeliveryAgentId);

            if (delegateEntity == null)
                throw new Exception("Delegate not found");

            // ✅ نقلل عدد الطلبات عند المندوب
            delegateEntity.CompleteOrder();

            // ✅ نغير حالة الطلب
            order.MarkAsDelivered();

            await _orderRepository.UpdateAsync(order);
            await _deliveryAgentRepository.UpdateAsync(delegateEntity);

            delegateEntity.CompleteOrder();
            return true;
        }
    }
}
