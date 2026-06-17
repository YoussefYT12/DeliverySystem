using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Domain.Enums
{
    public enum OrderStatus
    {
        PendingAdminApproval = 1,
        DeliveryAgentAssigned = 2,
        InDelivery = 3,
        Delivered = 4,
        Cancelled = 5,
        Assigned = 6
    }
}
