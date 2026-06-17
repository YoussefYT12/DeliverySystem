using Delivery.Application.Abstractions.IRopositories;
//using Delivery.Application.Abstractions.Ropositories.IRopositories;
using Delivery.Domain.Entities;
using Delivery.Infrastructure.Persistence.MyDbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {

        private readonly DeliveryDbContext _dbcontext;

        public OrderRepository(DeliveryDbContext dbcontext)

        {
            _dbcontext = dbcontext;
        }


        public async Task AddAsync(Order order)
        {
            await _dbcontext.Orders.AddAsync(order);
            await _dbcontext.SaveChangesAsync();
        }

        public async Task<Order?> GetByIdAsync(Guid id)
        {
            return await _dbcontext.Orders.FindAsync(id);
        }

        public async Task UpdateAsync(Order order)
        {
            _dbcontext.Orders.Update(order);
            await _dbcontext.SaveChangesAsync();
        }
    }
}
