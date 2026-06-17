using Delivery.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Domain.Entities
{
    public class Client : User
    {
        public Client (string fullName, string Phone, string email) :
            base (fullName, Phone, email, UserRole.Client)
        {

        }
           
                 
    }
}
