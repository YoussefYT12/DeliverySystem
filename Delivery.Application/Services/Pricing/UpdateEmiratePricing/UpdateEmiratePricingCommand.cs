using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Services.Pricing.UpdateEmiratePricing
{
    public class UpdateEmiratePricingCommand
    {
        public Guid EmirateId { get; set; }
        public decimal DeliveryPrice { get; set; }
        public decimal PlatformCommissionPercent { get; set; }
        public decimal DelegateCommissionPercent { get; set; }
    }
}
