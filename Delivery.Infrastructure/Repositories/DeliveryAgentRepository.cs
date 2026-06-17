using Delivery.Application.Abstractions.IRopositories;
using Delivery.Domain.Entities;
//using Delivery.Domain.Interfaces;
using Delivery.Infrastructure.Persistence.MyDbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Infrastructure.Repositories
{
    public class DeliveryAgentRepository : IDeliveryAgentRepository
    {
        private readonly DeliveryDbContext _dbContext;
        
       public DeliveryAgentRepository(DeliveryDbContext dbContext)
       {
            _dbContext = dbContext;
       }




        public async Task<DeliveryAgent?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<DeliveryAgent>().FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<DeliveryAgent> GetByIdAsync(Guid? deliveryAgentId)
        {
            if (deliveryAgentId == null)
                return null;

            return await _dbContext
                .Set<DeliveryAgent>()
                .FirstOrDefaultAsync(d => d.Id == deliveryAgentId);
        }

        public async Task UpdateAsync(DeliveryAgent delegateEntity)
        {
            _dbContext.Set<DeliveryAgent>().Update(delegateEntity);
            await _dbContext.SaveChangesAsync();
        }
    }
}
