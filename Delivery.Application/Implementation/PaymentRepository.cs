using Delivery.Application.Abstractions.IRopositories;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Implementation
{
    public class PaymentRepository : IPaymentRepository
    {

        private readonly List<Payment>
            _payments= new ();


        public Task AddAsync(Payment payment)
        {
            _payments.Add(payment);     // Temporary storage
            return Task.CompletedTask;
        }
    }
}
