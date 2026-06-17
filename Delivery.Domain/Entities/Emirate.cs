using Delivery.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Domain.Entities
{
    public class Emirate : EntityBase
    {
        public string Name { get; private set; }
        public decimal DeliveryPrice { get; private set; }
        public decimal PlatformCommissionPercentage { get; private set; }
        public decimal BaseDeliveryPrice { get; private set; }
        public decimal DeliveryAgentCommissionPercent { get; private set; }



        public Emirate(string name, decimal baseDeliveryPrice, decimal platformCommissionPercentage)
        {
            Id = Guid.NewGuid();
            Name = name;
            BaseDeliveryPrice = baseDeliveryPrice;
            PlatformCommissionPercentage = platformCommissionPercentage;

        }

        public void UpdatePrice(decimal newPrice, decimal newCommission)
        {
            if (newPrice <= 0)
                throw new Exception("Price must be greater than zero");

            if (newCommission < 0 || newCommission > 100)
                throw new Exception("Commission must be between 0 and 100");

            BaseDeliveryPrice = newPrice;
            PlatformCommissionPercentage = newCommission;
        }


        public void UpdatePricing(
            decimal price,
            decimal platformCommissionPercentage,
            decimal deliveryAgentCommissionPercent)
        {
            DeliveryPrice = price;
            PlatformCommissionPercentage = platformCommissionPercentage;
            DeliveryAgentCommissionPercent = deliveryAgentCommissionPercent;
        }
    }
}
