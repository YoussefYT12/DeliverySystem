using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Abstractions.IServices
{
    public interface IPricingService
    {
        (decimal total, decimal platformShare, decimal deliveryAgentShare)

            CalculatePrice(
            decimal fromPrice,
            decimal fromCommission,
            decimal toPrice,
            decimal toCommission
            );
    }
}
