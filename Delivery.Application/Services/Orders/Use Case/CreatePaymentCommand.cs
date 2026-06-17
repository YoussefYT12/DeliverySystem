using Delivery.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Payments
{
    public record CreatePaymentCommand (

         Guid OrderId,
         PaymentProvider Provider
    ) : IRequest<string>;








}
