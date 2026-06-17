using Delivery.Application.Abstractions.IRopositories;
using Delivery.Application.Abstractions.Services;
using Delivery.Application.Common;
using Delivery.Application.Services.Pricing;
using Delivery.Domain.Entities;
using Delivery.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Services.Orders.CreateOrder
{
    public class CreateOrderHandler
    {
        private readonly IEmirateRepository _emirateRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUserService _currentUser;
        private readonly PricingService _pricingService;


        public CreateOrderHandler
            (
                 IEmirateRepository emirateRepository,
                 IOrderRepository orderRepository,
                 ICurrentUserService currentUser,
                 PricingService pricingService
            )
        {

            emirateRepository = emirateRepository;
            orderRepository = orderRepository;
            currentUser = currentUser;
        }


        public async Task<Result<Guid>> Handle(CreateOrderCommand command)
        {

            //Validation: Role
            if (_currentUser.Role != UserRole.Client &&
                _currentUser.Role != UserRole.Company)
            {
                return Result<Guid>.Failure("غير مسموح بإنشاء طلب");
            }


            // Validation: OrderType
            if (_currentUser.Role == UserRole.Client &&
                command.OrderType != OrderType.ClientOrder)
            {
                return Result<Guid>.Failure("نوع الطلب غير صحيح");
            }


            if (_currentUser.Role == UserRole.Company &&
                command.OrderType != OrderType.CompanyOrder)
            {
                return Result<Guid>.Failure("نوع الطلب غير صحيح");
            }



            // Get Emirates
            var fromEmirate = await _emirateRepository.GetByIdAsync(command.FromEmirateId);
            var toEmirate = await _emirateRepository.GetByIdAsync(command.ToEmirateId);

            if (fromEmirate is null || toEmirate is null)
                return Result<Guid>.Failure("إمارة غير موجودة");

            #region order
            // Pricing Rule 🔥
            //var totalPrice = fromEmirate.DeliveryPrice + toEmirate.DeliveryPrice;

            // Create Order
            ////var order = new Order(
            ////    currentUser.UserId,
            ////    command.OrderType,
            ////    command.FromEmirateId,
            ////    command.ToEmirateId,
            ////    totalPrice
            ////);

            ////await orderRepository.AddAsync(order);

            ////return Result<Guid>.Success(order.Id);
            #endregion


            var pricingResult = _pricingService.CalculatePrice(
             fromEmirate.BaseDeliveryPrice,
                fromEmirate.PlatformCommissionPercentage,
                toEmirate.BaseDeliveryPrice,
                toEmirate.PlatformCommissionPercentage
            );

            var order = new Order(
                _currentUser.UserId,
                command.OrderType,
                command.FromEmirateId,
                command.ToEmirateId,
                pricingResult.total,
                pricingResult.platformShare,
                pricingResult.deliveryAgentShare
            );

            await _orderRepository.AddAsync(order);

            return Result<Guid>.Success(order.Id);
        }



        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var fromEmirate = await _emirateRepository.GetByIdAsync(request.FromEmirateId);
            var toEmirate = await _emirateRepository.GetByIdAsync(request.ToEmirateId);

            if (fromEmirate is null || toEmirate is null)
                throw new Exception("Invalid emirate");

            var pricing = _pricingService.CalculatePrice(
                fromEmirate.BaseDeliveryPrice,
                fromEmirate.PlatformCommissionPercentage,
                toEmirate.BaseDeliveryPrice,
                toEmirate.PlatformCommissionPercentage
            );

            var order = new Order(
                request.ClientId,
                request.FromEmirateId,
                request.ToEmirateId
            );

            order.SetPricing(
                pricing.total,
                pricing.platformShare,
                pricing.deliveryAgentShare
            );

            await _orderRepository.AddAsync(order);

            return order.Id;




        }
    }     
}
