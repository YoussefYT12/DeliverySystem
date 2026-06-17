using Delivery.Application.Abstractions.IRopositories;
using Delivery.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Infrastructure.Payments
{
    public class StripePaymentGateway : IPaymentGateway
    {
        public async Task<PaymentResult> CreatePaymentAsync(
        decimal amount,
        string currency,
        Guid orderId)
        {
            // هنا Stripe SDK

            return new PaymentResult
            {
                IsSuccess = true,
                TransactionId = Guid.NewGuid().ToString(),
                ClientSecret = "fake-client-secret"
            };
        }

        public async Task<bool> RefundAsync(string transactionId)
        {
            return true;
        }
    }
}
