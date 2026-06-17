using Delivery.Application.Abstractions.IRopositories;
using Delivery.Domain.Entities;
using Delivery.Infrastructure.Persistence.MyDbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Infrastructure.Repositories
{
    public class EmirateRepository : IEmirateRepository
    {
        private readonly DeliveryDbContext _dbcontext;

        public EmirateRepository(DeliveryDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }


        public async Task<Emirate?> GetByIdAsync(Guid id)
        {
            return await _dbcontext.Emirates.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task UpdateAsync(Emirate emirate)
        {
            _dbcontext.Emirates.Update(emirate);
            await _dbcontext.SaveChangesAsync();
        }
    }
}
