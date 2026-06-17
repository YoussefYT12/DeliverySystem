using Delivery.Application.Abstractions.IServices;



//using Delivery.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Services.Pricing
{
    public class PricingService : IPricingService
    {

        
        //public (decimal total, decimal platformShare, decimal deliveryAgentShare)
        //    CalculatePrice(
        //    decimal fromPrice,
        //    decimal fromCommission,
        //    decimal toPrice,
        //    decimal toCommission,
        //    decimal platformPercentage)

        //{
        //    var total = fromPrice + toPrice;

        //    var platformShare =
        //        (fromPrice * (fromCommission / 100))
        //      + (toPrice * (toCommission / 100));

        //    var delegateShare = total - platformShare;

        //    return (total, platformShare, delegateShare);
        //}

        public (decimal total, decimal platformShare, decimal deliveryAgentShare) 
            CalculatePrice(
            decimal fromPrice,
            decimal fromCommission,
            decimal toPrice,
            decimal toCommission)
        {
            var total = fromPrice + toPrice;

            var platformShare =
                (fromPrice * (fromCommission / 100))
              + (toPrice * (toCommission / 100));

            var delegateShare = total - platformShare;

            return (total, platformShare, delegateShare);
        }
    }
}
