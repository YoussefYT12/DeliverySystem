using Delivery.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Abstractions.Services
{
    public interface ICurrentUserService
    {
        Guid UserId { get; }
        UserRole Role { get; }
    }
}
