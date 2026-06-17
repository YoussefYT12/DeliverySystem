using Delivery.Application.Abstractions.Services;
using Delivery.Domain.Enums;

namespace Delivery.Api.services
{
    public class CurrentUserService : ICurrentUserService
    {
        public Guid UserId => Guid.Parse ("11111111-1111-1111-1111-111111111111");

        public UserRole Role => UserRole.Client; // غيّرها Company للتجربة

    }
}
