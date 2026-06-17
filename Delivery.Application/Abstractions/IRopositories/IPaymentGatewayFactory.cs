using Delivery.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Abstractions.IRopositories
{
    public interface IPaymentGatewayFactory
    {
        IPaymentGateway GetGateway(PaymentProvider provider);
    }
}
