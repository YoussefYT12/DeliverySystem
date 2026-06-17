using Delivery.Application.Abstractions.IRopositories;
using Delivery.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Infrastructure.Payments
{
    public class GooglePayGateway : IPaymentGateway
    {
        public async Task<PaymentResult> CreatePaymentAsync(decimal amount, 
            string currency, Guid orderId)
        {
            return new PaymentResult
            {
                IsSuccess = true,
                TransactionId = Guid.NewGuid().ToString(),
                ClientSecret = "google-secret"
            };
        }

        public async Task<bool> RefundAsync(string transactionId)
        {
            return true;
        }
    }
}
