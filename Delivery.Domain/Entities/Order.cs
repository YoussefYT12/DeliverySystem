using Delivery.Domain.Common;
using Delivery.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Domain.Entities
{
    public class Order : EntityBase
    {
        public Guid ClientId { get; private set; }
        public Guid EmirateId { get; private set; }
        public Guid CreatedByUserId { get; private set; } 
        public Guid? DeliveryAgentId { get; private set; }
        public OrderType Type { get; private set; } 
        public OrderStatus Status { get; private set; } 
        public decimal TotalPrice { get; private set; } 
        public bool IsPaid { get; private set; }
        public string? PaymentProvider {  get; private set; }
        public decimal PlatformCommission { get; private set; }
        public decimal DeliveryAgentCommission { get; private set; }

       
        public Guid FromEmirateId { get; private set; } 
        public Guid ToEmirateId { get; private set; } 


        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? PaymentAt { get; private set; }
        public DateTime? DeliveryStartedAt { get; private set; }
        public DateTime? DeliveredAt { get; private set; }


        public decimal TpotalAmount { get; private set; }
        public decimal PlatformShare { get; private set; }
        public decimal DeliveryAgentShare { get; private set; }




        public Order(Guid createdByUserId, OrderType type, Guid fromEmirateId,
            Guid toEmirateId, 
            decimal totalPrice,
            decimal platformCommission,
            decimal deliveryAgentCommission,
            Guid clientId)
        {
            ClientId = clientId;

            CreatedByUserId = createdByUserId;
            TotalPrice = totalPrice;
            Type = type;

            FromEmirateId = fromEmirateId;
            ToEmirateId = toEmirateId;
            Status = OrderStatus.PendingAdminApproval;

            CreatedAt = DateTime.UtcNow;
            PlatformCommission = platformCommission;
            DeliveryAgentCommission = deliveryAgentCommission;

        }

        public Order(Guid clientId, Guid fromEmirateId, Guid toEmirateId)
        {
            ClientId = clientId;
            FromEmirateId = fromEmirateId;
            ToEmirateId = toEmirateId;
        }

        public Order(Guid userId, OrderType orderType, Guid fromEmirateId, Guid toEmirateId, decimal total, decimal platformShare, decimal deliveryAgentShare)
        {
            FromEmirateId = fromEmirateId;
            ToEmirateId = toEmirateId;
            PlatformShare = platformShare;
            DeliveryAgentShare = deliveryAgentShare;
        }

        public void MarkAsPaid( string provider)
        {
            if (IsPaid)
                throw new Exception("الطلب تم دفعه بالفعل.");

            IsPaid = true;
            PaymentProvider = provider;
            PaymentAt = DateTime.UtcNow;
        }




        public void AssignDeliveryAgent(Guid deliveryAgentId)
        {
            if (!IsPaid)
                throw new Exception("لا يمكن تعيين مندوب لطلب لم يتم دفع قيمته بعد.");


            if (DeliveryAgentId.HasValue)
                throw new Exception("تم تعيين مندوب بالفعل.");

            DeliveryAgentId = deliveryAgentId;
            Status = OrderStatus.DeliveryAgentAssigned;
        }




        public void StartDelivery()
        {
            if (Status != OrderStatus.DeliveryAgentAssigned)
                throw new Exception("يجب تعيين مندوب أولاً.");

            Status = OrderStatus.InDelivery;
            DeliveryStartedAt = DateTime.UtcNow;
        }




        //public void MarkDelivered()
        //{
        //    if (Status != OrderStatus.InDelivery)
        //        throw new Exception("الطلب ليس في مرحلة التوصيل حالياً.");

        //    Status = OrderStatus.Delivered;
        //    DeliveredAt = DateTime.UtcNow;
        //}



        public void CancelByAdmin()
        {
            if (Status == OrderStatus.Delivered)
                throw new Exception("Delivered order cannot be cancelled.");

            Status = OrderStatus.Cancelled;
        }


        public void MarkAsDelivered()
        {

            if (Status != OrderStatus.InDelivery)
                throw new Exception("الطلب ليس في مرحلة التوصيل حالياً.");

            Status = OrderStatus.Delivered;
            DeliveredAt = DateTime.UtcNow;
            Status = OrderStatus.Delivered;
        }

        public void SetPricing(decimal total, decimal platformShare, decimal deliveryAgentShare)
        {
            TpotalAmount = total;
            PlatformShare = platformShare;
            DeliveryAgentShare = deliveryAgentShare;
        }

        public void MarkAsPaid()
        {
            IsPaid = true;
        }
    }
}
