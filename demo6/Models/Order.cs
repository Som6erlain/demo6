using System;
using System.Collections.Generic;

namespace demo6.Models
{
    public partial class Order
    {
        public Order()
        {
            OrdersProducts = new HashSet<OrdersProduct>();
        }

        public Order(DateOnly orderDate, DateOnly deliveryDate, int pickupPointId, int userId, string code, int statusId)
        {
            OrderDate = orderDate;
            DeliveryDate = deliveryDate;
            PickupPointId = pickupPointId;
            UserId = userId;
            Code = code;
            StatusId = statusId;
        }

        public int Id { get; set; }
        public DateOnly OrderDate { get; set; }
        public DateOnly DeliveryDate { get; set; }
        public int PickupPointId { get; set; }
        public int UserId { get; set; }
        public string Code { get; set; } = null!;
        public int StatusId { get; set; }

        public virtual PickupPoint PickupPoint { get; set; } = null!;
        public virtual Status Status { get; set; } = null!;
        public virtual ICollection<OrdersProduct> OrdersProducts { get; set; }
    }
}
