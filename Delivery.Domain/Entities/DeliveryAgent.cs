using Delivery.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Domain.Entities
{
    public class DeliveryAgent : User
    {
        public bool IsApproved { get; private set; } 
        public bool IsAvailable { get; private set; }
        public Guid EmirateId { get; private set; }
        public int ActiveOrdersCount { get; private set; }
        public int MaxActiveOrders { get; private set; }
        public byte[] RowVersion { get; private set; }



        public DeliveryAgent(string fullName, string phone, string email, Guid emirateId, int maxActiveOrders = 2) :
            base(fullName, phone, email, UserRole.DeliveryAgent) 
        {
            IsApproved = false;
            IsAvailable = true;

            EmirateId = emirateId;
            MaxActiveOrders = maxActiveOrders;
            ActiveOrdersCount = 0;
        }

        public void Approved() => IsApproved = true;
        public void SetAvailability(bool available) => IsAvailable = available;



        public void MarkUnavailable()
        {
            IsAvailable = false;
        }


        public void MarkAvailable()
        {
            IsAvailable = true;
        }

        public bool CanTakeOrder()
        {
            return ActiveOrdersCount < MaxActiveOrders;
        }

        public void AssignOrder()
        {
            if (!CanTakeOrder())
                throw new Exception("Delegate reached max active orders");

            ActiveOrdersCount++;
        }

        public void CompleteOrder()
        {
            if (ActiveOrdersCount > 0)
                ActiveOrdersCount--;
        }




    }
}
