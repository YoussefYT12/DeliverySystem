using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Dtos
{
    public class PaymentResult
    {
        public bool IsSuccess { get; set; }

        public string? TransactionId { get; set; }

        public string? ClientSecret { get; set; }

        public string? ErrorMessage { get; set; }
    }
}
