using Delivery.Domain.Common;
using Delivery.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Domain.Entities
{
    public abstract class User : EntityBase
    {
        public string FullName { get; protected set;  }
        public string Phone { get; protected set; }
        public string Email { get; protected set; }
        public UserRole Role { get; protected set; }
        public bool IsActive { get; protected set; }
        

        protected User(string fullName, string phone, string email, UserRole role)
        {
            FullName = fullName;
            Phone = phone;
            Email = email;
            Role = role;
            IsActive = true;
        }


        public void Deactivate() => IsActive = false;
    }
}
