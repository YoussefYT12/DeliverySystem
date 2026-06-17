using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Abstractions.IRopositories
{
    public interface IDeliveryAgentRepository
    {
        Task<DeliveryAgent?> GetByIdAsync(Guid id);
        Task<DeliveryAgent> GetByIdAsync(Guid? deliveryAgentId);
        Task UpdateAsync(DeliveryAgent delegateEntity);
    }
}
