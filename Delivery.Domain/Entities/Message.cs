using Delivery.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Domain.Entities
{
    public class Message : EntityBase
    {
        public Guid OrderId { get; private set; }
        public Guid SenderId { get; private set; }
        public string Content { get; private set; }


        public Message(Guid orderId, Guid senderId, string content)
        {
            OrderId = orderId;
            SenderId = senderId;
            Content = content;
        }
    }
}
