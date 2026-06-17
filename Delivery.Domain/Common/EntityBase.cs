using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Domain.Common
{
    public abstract class EntityBase
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; protected set; } = DateTime.Now;
    }
}
