using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Abstractions.IRopositories
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<Order?> GetByIdAsync(Guid Id);
        Task UpdateAsync(Order order);
    }
}
