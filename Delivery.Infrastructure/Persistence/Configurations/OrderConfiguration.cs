using Delivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Infrastructure.Persistence.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
       
        public void Configure(EntityTypeBuilder<Order> builder)
        {

            builder.HasKey(o => o.Id);


            builder.Property(o => o.TotalPrice)
               .HasColumnType("decimal(18,2)");


            builder.Property(o => o.Status)
           .HasConversion<string>();


            builder.Property(o => o.Type)
                .HasConversion<string>();


        }


    }
}
