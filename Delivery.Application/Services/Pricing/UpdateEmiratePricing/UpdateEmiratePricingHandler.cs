using Delivery.Application.Abstractions.IRopositories;
using Delivery.Application.Abstractions.Services;
using Delivery.Application.Common;
using Delivery.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Services.Pricing.UpdateEmiratePricing
{
    public class UpdateEmiratePricingHandler
    {
        private readonly IEmirateRepository _emirateRepository;
        private readonly ICurrentUserService _currentUser;

        public UpdateEmiratePricingHandler(
            IEmirateRepository emirateRepository,
            ICurrentUserService currentUser)
        {
            _emirateRepository = emirateRepository;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(UpdateEmiratePricingCommand command)
        {
            if (_currentUser.Role != UserRole.Admin)
                return Result.Failure("غير مسموح");

            var emirate = await _emirateRepository.GetByIdAsync(command.EmirateId);
            if (emirate is null)
                return Result.Failure("الإمارة غير موجودة");

            emirate.UpdatePricing(
                command.DeliveryPrice,
                command.PlatformCommissionPercent,
                command.DelegateCommissionPercent);

            await _emirateRepository.UpdateAsync(emirate);

            return Result.Success();
        }
    }
}
