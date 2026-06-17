using Delivery.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; private set; }

        public Guid OrderId { get; private set; }

        public decimal Amount { get; private set; }

        public string PaymentProvider { get; private set; }

        public PaymentStatus Status { get; private set; }

        public string? TransactionId { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public Payment(Guid orderId, decimal amount, string provider)
        {
            Id = Guid.NewGuid();
            OrderId = orderId;
            Amount = amount;
            PaymentProvider = provider;
            Status = PaymentStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public void MarkSucceeded(string transactionId)
        {
            Status = PaymentStatus.Succeeded;
            TransactionId = transactionId;
        }

        public void MarkFailed()
        {
            Status = PaymentStatus.Failed;
        }

        public void Refund()
        {
            Status = PaymentStatus.Refunded;
        }
    }
}
