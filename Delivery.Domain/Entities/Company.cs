using Delivery.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Domain.Entities
{
    public class Company : User
    {
        public string CompanyName { get; private set; }
        public bool IsApproved { get; private set; }


        public Company(string fullName, string phone, string email, string companyName ) :
            base(fullName, phone, email, UserRole.Company)
        {
            CompanyName = companyName;
            IsApproved = false;
        }

        public void Approve() => IsApproved = true;

    }
}
