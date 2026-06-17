using Delivery.Application.Abstractions.IRopositories;
using Delivery.Infrastructure.Persistence;
using Delivery.Infrastructure.Persistence.MyDbContext;
using Delivery.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            services.AddDbContext<DeliveryDbContext>(options =>
           options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IEmirateRepository, EmirateRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IDeliveryAgentRepository, DeliveryAgentRepository>();

            return services;

        }
    }
}
