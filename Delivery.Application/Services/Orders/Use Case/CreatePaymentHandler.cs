using Delivery.Application.Abstractions.IRopositories;
using Delivery.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Payments
{
    public class CreatePaymentHandler : IRequestHandler<CreatePaymentCommand, string>
    {

        private readonly IPaymentGatewayFactory _factory;
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentRepository _paymentRepository;
        //private readonly IPaymentGateway _paymentGateway;

        public CreatePaymentHandler(
        IOrderRepository orderRepository,
        IPaymentRepository paymentRepository,
        /*IPaymentGateway paymentGateway*/
        IPaymentGatewayFactory factory)
        {
            _orderRepository = orderRepository;
            _paymentRepository = paymentRepository;
            _factory = factory;
        }

        public async Task<string> Handle(
            CreatePaymentCommand request,
            CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(request.OrderId);

            if (order is null)
                throw new Exception("Order not found");

            var gateway = _factory.GetGateway(request.Provider);


            var result = await gateway.CreatePaymentAsync(
                order.TotalPrice,
                "AED",
                order.Id);

            if (!result.IsSuccess)
                throw new Exception(result.ErrorMessage);

            var payment = new Payment(
                order.Id,
                order.TotalPrice,
                 request.Provider.ToString()
                //"Stripe" // dynamic later
            );

            payment.MarkSucceeded(result.TransactionId!);

            await _paymentRepository.AddAsync(payment);

            order.MarkAsPaid();

            await _orderRepository.UpdateAsync(order);

            return result.ClientSecret!;
        }



    }
}
