using Delivery.Application.Abstractions.IRopositories;
using Delivery.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace Delivery.Infrastructure.Payments
{
    public class PaymentGatewayFactory : IPaymentGatewayFactory
    {

        private readonly IServiceProvider _serviceProvider;

        public PaymentGatewayFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }


        public IPaymentGateway GetGateway(PaymentProvider provider)
        {
            return provider switch
            {
                PaymentProvider.Stripe =>
                    _serviceProvider.GetRequiredService<StripePaymentGateway>(),

                PaymentProvider.ApplePay =>
                    _serviceProvider.GetRequiredService<ApplePayGateway>(),

                PaymentProvider.GooglePay =>
                    _serviceProvider.GetRequiredService<GooglePayGateway>(),

                _ => throw new Exception("Invalid provider")
            };
        }
    }
}
