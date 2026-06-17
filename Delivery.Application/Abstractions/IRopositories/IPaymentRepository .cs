using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Abstractions.IRopositories
{
    public interface IPaymentRepository
    {
        Task AddAsync(Payment payment);
    }
}
