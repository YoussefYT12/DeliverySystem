using Delivery.Application.Abstractions.Services;
using Delivery.Application.Common;
using Delivery.Domain.Enums;
using MediatR;
using Delivery.Domain.Entities;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Delivery.Application.Abstractions.IRopositories;

namespace Delivery.Application.Services.Orders.AssignDeliveryAgent
{
    public class AssignDeliveryAgentHandler : IRequestHandler<AssignDeliveryAgentCommand, bool>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IDeliveryAgentRepository _deliveryAgentRepository;
        private readonly ICurrentUserService _currentUser;
        

        public AssignDeliveryAgentHandler(
            IOrderRepository orderRepository,
            IDeliveryAgentRepository delegateRepository,
            ICurrentUserService currentUser)
        {
            _orderRepository = orderRepository;
            _deliveryAgentRepository = delegateRepository;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(AssignDeliveryAgentCommand command)
        {
            if (_currentUser.Role != UserRole.Admin)
                return Result.Failure("غير مسموح");

            var order = await _orderRepository.GetByIdAsync(command.OrderId);
            if (order is null)
                return Result.Failure("الطلب غير موجود");


            var agent = await _deliveryAgentRepository.GetByIdAsync(command.DeliveryAgentId);
            if (agent is null || !agent.IsApproved || !agent.IsAvailable)
                return Result.Failure("المندوب غير متاح");


            order.AssignDeliveryAgent(command.DeliveryAgentId);
            await _orderRepository.UpdateAsync(order);

            return Result.Success();
        }

        public async Task<bool> Handle(AssignDeliveryAgentCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(request.OrderId);

            if (order is null)
                throw new Exception("Order not found");

            var delegateEntity = await _deliveryAgentRepository.GetByIdAsync(request.DeliveryAgentId);
            if (delegateEntity is null)
                throw new Exception("Delegate not found");

            if (!delegateEntity.CanTakeOrder())
                throw new Exception("Delegate cannot take more orders");

            if (delegateEntity.EmirateId != order.EmirateId)
                throw new Exception("Delegate is not in the same emirate");

            order.AssignDeliveryAgent(delegateEntity.Id);

            delegateEntity.AssignOrder();

            await _orderRepository.UpdateAsync(order);
            await _deliveryAgentRepository.UpdateAsync(delegateEntity);


            try
            {
                delegateEntity.AssignOrder();
                order.AssignDeliveryAgent(delegateEntity.Id);

                await _orderRepository.UpdateAsync(order);
                await _deliveryAgentRepository.UpdateAsync(delegateEntity);
            }


            catch (DbUpdateConcurrencyException)
            {
                throw new Exception("Delegate was just assigned by another admin. Try again.");
            }


            return true;


        }


    }
}
