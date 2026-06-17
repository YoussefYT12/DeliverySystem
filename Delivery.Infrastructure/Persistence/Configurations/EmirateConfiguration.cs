using Delivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Infrastructure.Persistence.Configurations
{
    public class EmirateConfiguration : IEntityTypeConfiguration<Emirate>
    {
        public void Configure(EntityTypeBuilder<Emirate> builder)
        {
            builder.HasKey(e =>  e.Id);


            builder.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);


            builder.Property(e => e.DeliveryPrice)
                .HasColumnType("decimal(18,2)");


            builder.Property(e => e.PlatformCommissionPercentage)
                .HasColumnType("decimal(5,2)");

            builder.Property(e => e.DeliveryAgentCommissionPercent)
                .HasColumnType("decimal(5,2)");

        }



    }
}
