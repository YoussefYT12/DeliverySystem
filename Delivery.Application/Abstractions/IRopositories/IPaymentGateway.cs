using Delivery.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Abstractions.IRopositories
{
    public interface IPaymentGateway
    {
        Task<PaymentResult> CreatePaymentAsync(
        decimal amount,
        string currency,
        Guid orderId);

        Task<bool> RefundAsync(string transactionId);

    }
}
