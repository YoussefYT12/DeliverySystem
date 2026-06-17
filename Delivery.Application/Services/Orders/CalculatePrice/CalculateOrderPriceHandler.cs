using Delivery.Application.Abstractions.IRopositories;
using Delivery.Application.Services.Pricing;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using IPricingService = Delivery.Application.Abstractions.IServices.IPricingService;

namespace Delivery.Application.Services.Orders.CalculatePrice
{
    public class CalculateOrderPriceHandler : IRequestHandler<CalculateOrderPriceCommand, bool>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IEmirateRepository _emirateRepository;
        private readonly IPricingService _pricingService;

        private const decimal PlatformPercentage = 20;

        public CalculateOrderPriceHandler(
            IOrderRepository orderRepository,
            IEmirateRepository emirateRepository,
            PricingService pricingService)
        {
            _orderRepository = orderRepository;
            _emirateRepository = emirateRepository;
            _pricingService = pricingService;
        }

        public async Task<bool> Handle(CalculateOrderPriceCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(request.OrderId);
            if (order is null)
                throw new Exception("Order not found");

            var fromEmirate = await _emirateRepository.GetByIdAsync(order.FromEmirateId);
            var toEmirate = await _emirateRepository.GetByIdAsync(order.ToEmirateId);

            if (fromEmirate is null || toEmirate is null)
                throw new Exception("Invalid emirate");

            var result = _pricingService.CalculatePrice(
            fromEmirate.BaseDeliveryPrice,
            fromEmirate.PlatformCommissionPercentage,
            toEmirate.BaseDeliveryPrice,
            toEmirate.PlatformCommissionPercentage
            );

            order.SetPricing(result.total, result.platformShare, result.deliveryAgentShare);

            await _orderRepository.UpdateAsync(order);

            return true;
        }
    }
}
