using Delivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security;
using System.Text;

namespace Delivery.Infrastructure.Persistence.MyDbContext
{
    public class DeliveryDbContext : DbContext
    {
        public DeliveryDbContext(DbContextOptions<DeliveryDbContext> options) : base(options)
        {

        }


        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Emirate> Emirates => Set<Emirate>();
        public DbSet<Company> Companies { get; set; }
        //public DbSet<ApplicationUser> Users { get; set; }
        //public DbSet<Permission> Permissions { get; set; }
        //public DbSet<RolePermission> RolePermissions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DeliveryDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
        
    }
}
